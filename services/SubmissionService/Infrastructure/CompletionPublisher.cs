using Common.Messaging;
using Common.Messaging.Events;
using SubmissionService.Domain;

namespace SubmissionService.Infrastructure;

public sealed class CompletionPublisher
{
    private readonly IMessageBus messageBus;
    public CompletionPublisher(IMessageBus messageBus) => this.messageBus = messageBus;

    public Task PublishAsync(Submission submission, CancellationToken cancellationToken) =>
        messageBus.PublishAsync(new SubmissionCompleted(submission.Id, submission.CustomerEmail, DateTimeOffset.UtcNow), cancellationToken);
}
