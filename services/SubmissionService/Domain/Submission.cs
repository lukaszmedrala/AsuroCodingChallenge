namespace SubmissionService.Domain;

public sealed class Submission
{
    public Guid Id { get; }
    public string CustomerEmail { get; }
    private readonly HashSet<string> requiredTypes;
    private readonly HashSet<string> receivedTypes = new(StringComparer.OrdinalIgnoreCase);

    public bool IsCompleted => !requiredTypes.Except(receivedTypes).Any();

    public Submission(Guid id, string customerEmail, IEnumerable<string> requiredDocumentTypes)
    {
        Id = id;
        CustomerEmail = customerEmail;
        requiredTypes = new HashSet<string>(requiredDocumentTypes.Select(Normalize), StringComparer.OrdinalIgnoreCase);
    }

    public void AddDocument(string documentType)
    {
        receivedTypes.Add(Normalize(documentType));
    }

    public IReadOnlyCollection<string> RequiredTypes => requiredTypes;
    public IReadOnlyCollection<string> ReceivedTypes => receivedTypes;

    private static string Normalize(string value) => value.Trim();
}
