using System.Collections.Concurrent;
using SubmissionService.Domain;

namespace SubmissionService.Infrastructure;

public interface ISubmissionRepository
{
    Task<Submission> CreateAsync(string email, IEnumerable<string> requiredTypes, CancellationToken cancellationToken);
    Task<Submission?> GetAsync(Guid id, CancellationToken cancellationToken);
    Task SaveAsync(Submission submission, CancellationToken cancellationToken);
}

public sealed class InMemorySubmissionRepository : ISubmissionRepository
{
    private readonly ConcurrentDictionary<Guid, Submission> store = new();

    public Task<Submission> CreateAsync(string email, IEnumerable<string> requiredTypes, CancellationToken cancellationToken)
    {
        var submission = new Submission(Guid.NewGuid(), email, requiredTypes);
        store[submission.Id] = submission;
        return Task.FromResult(submission);
    }

    public Task<Submission?> GetAsync(Guid id, CancellationToken cancellationToken)
        => Task.FromResult(store.TryGetValue(id, out var submission) ? submission : null);

    public Task SaveAsync(Submission submission, CancellationToken cancellationToken)
    {
        store[submission.Id] = submission;
        return Task.CompletedTask;
    }
}
