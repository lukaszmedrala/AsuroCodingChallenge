using Common.Messaging;
using Common.Messaging.Events;
using NotificationService.Domain;
using NotificationService.Email;

namespace NotificationService.Infrastructure;

public sealed class SubmissionCompletedConsumer : IMessageConsumer<SubmissionCompleted>
{
    private readonly INotificationRepository notificationStore;
    private readonly IEmailSender emailSender;
    private readonly string publicBaseUrl;

    public SubmissionCompletedConsumer(INotificationRepository notificationStore, IEmailSender emailSender, IConfiguration configuration)
    {
        this.notificationStore = notificationStore;
        this.emailSender = emailSender;
        publicBaseUrl = configuration["PublicBaseUrl"] ?? "http://localhost:8090";
    }

    public async Task HandleAsync(SubmissionCompleted message, CancellationToken cancellationToken = default)
    {
        string link = $"{publicBaseUrl}/notifications/{message.SubmissionId}";
        var record = new NotificationRecord(message.SubmissionId, message.CustomerEmail, message.CompletedAtUtc, link);
        notificationStore.Add(record);
        await emailSender.SendAsync(message.CustomerEmail, "Your submission is complete", $"Check status: {link}", cancellationToken);
    }
}

public static class BusConsumerExtensions
{
    public static async Task SubscribeConsumers(this WebApplication app)
    {
        var messageBus = app.Services.GetRequiredService<IMessageBus>();
        var consumer = app.Services.GetRequiredService<SubmissionCompletedConsumer>();
        await messageBus.SubscribeAsync<SubmissionCompleted>(m => consumer.HandleAsync(m));
    }
}
