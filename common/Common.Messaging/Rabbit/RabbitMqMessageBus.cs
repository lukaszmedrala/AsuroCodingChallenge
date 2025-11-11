using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Client.Exceptions;

namespace Common.Messaging.Rabbit;

public sealed class RabbitMqMessageBus : IMessageBus, IDisposable
{
    private readonly RabbitOptions options;
    private readonly IConnection connection;
    private readonly IModel channel;

    public RabbitMqMessageBus(RabbitOptions options)
    {
        this.options = options;

        var factory = new ConnectionFactory
        {
            HostName = options.HostName,
            UserName = options.UserName,
            Password = options.Password,
            DispatchConsumersAsync = true
        };

        const int maxRetries = 10;
        var delay = TimeSpan.FromSeconds(3);

        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                connection = factory.CreateConnection();
                channel = connection.CreateModel();
                channel.ExchangeDeclare(options.Exchange, ExchangeType.Topic, durable: false, autoDelete: false);
                Console.WriteLine($"[Rabbit] Connected on attempt {attempt}");
                return;
            }
            catch (BrokerUnreachableException) when (attempt < maxRetries)
            {
                Console.WriteLine($"[Rabbit] Broker unreachable, retrying in {delay.TotalSeconds}s (attempt {attempt}/{maxRetries})...");
                Thread.Sleep(delay);
            }
        }

        // Final attempt throws if still unreachable
        connection = factory.CreateConnection();
        channel = connection.CreateModel();
        channel.ExchangeDeclare(options.Exchange, ExchangeType.Topic, durable: false, autoDelete: false);
    }

    public Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : class
    {
        string routingKey = typeof(T).FullName!.Replace('.', '-');
        var envelope = new MessageEnvelope<T>(message, typeof(T).FullName!, DateTimeOffset.UtcNow);
        ReadOnlyMemory<byte> body = JsonSerializer.SerializeToUtf8Bytes(envelope);
        channel.BasicPublish(options.Exchange, routingKey, basicProperties: null, body: body);
        return Task.CompletedTask;
    }

    public Task SubscribeAsync<T>(Func<T, Task> handler, CancellationToken cancellationToken = default) where T : class
    {
        string routingKey = typeof(T).FullName!.Replace('.', '-');
        string queueName = $"q.{routingKey}";
        channel.QueueDeclare(queue: queueName, durable: false, exclusive: false, autoDelete: false);
        channel.QueueBind(queueName, options.Exchange, routingKey);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.Received += async (_, ea) =>
        {
            try
            {
                var envelope = JsonSerializer.Deserialize<MessageEnvelope<T>>(ea.Body.Span)!;
                await handler(envelope.Payload);
                channel.BasicAck(ea.DeliveryTag, multiple: false);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Rabbit] Error handling message: {ex}");
                channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: false);
            }
        };

        channel.BasicConsume(queue: queueName, autoAck: false, consumer);
        Console.WriteLine($"[Rabbit] Subscribed to {typeof(T).FullName} ({routingKey}) on queue {queueName}.");
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        channel?.Dispose();
        connection?.Dispose();
    }
}
