namespace Common.Messaging;

public sealed record MessageEnvelope<T>(T Payload, string MessageType, DateTimeOffset OccurredAtUtc);
