namespace SubmissionService.Api;

public sealed record CreateSubmissionRequest(string CustomerEmail, List<string> RequiredDocumentTypes);
public sealed record AddDocumentRequest(string DocumentType);
