namespace Common.Messaging;

public interface IMessageConsumer<T> where T : class
{
    Task HandleAsync(T message, CancellationToken cancellationToken = default);
}
