using System.Collections.Concurrent;
using NotificationService.Domain;

namespace NotificationService.Infrastructure;

public interface INotificationRepository
{
    void Add(NotificationRecord record);
    IReadOnlyCollection<NotificationRecord> GetAll();
    NotificationRecord? Get(Guid submissionId);
}

public sealed class InMemoryNotificationRepository : INotificationRepository
{
    private readonly ConcurrentDictionary<Guid, NotificationRecord> store = new();
    public void Add(NotificationRecord record) => store[record.SubmissionId] = record;
    public IReadOnlyCollection<NotificationRecord> GetAll() => store.Values.OrderBy(x => x.CompletedAtUtc).ToArray();
    public NotificationRecord? Get(Guid submissionId) => store.TryGetValue(submissionId, out var record) ? record : null;
}
