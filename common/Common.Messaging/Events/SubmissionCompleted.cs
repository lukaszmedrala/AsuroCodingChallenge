namespace Common.Messaging.Events;

public sealed record SubmissionCompleted(Guid SubmissionId, string CustomerEmail, DateTimeOffset CompletedAtUtc);
