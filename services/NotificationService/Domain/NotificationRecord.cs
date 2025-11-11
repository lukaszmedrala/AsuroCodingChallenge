namespace NotificationService.Domain;

public sealed record NotificationRecord(Guid SubmissionId, string Email, DateTimeOffset CompletedAtUtc, string StatusLink);
