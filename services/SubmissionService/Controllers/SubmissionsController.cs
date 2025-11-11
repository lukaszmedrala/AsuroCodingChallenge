using Microsoft.AspNetCore.Mvc;
using SubmissionService.Api;
using SubmissionService.Domain;
using SubmissionService.Infrastructure;

namespace SubmissionService.Controllers;

[ApiController]
[Route("submissions")]
public class SubmissionsController : ControllerBase
{
    private readonly ISubmissionRepository repository;
    private readonly CompletionPublisher completionPublisher;

    public SubmissionsController(ISubmissionRepository repository, CompletionPublisher completionPublisher)
    {
        this.repository = repository;
        this.completionPublisher = completionPublisher;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSubmissionRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerEmail) || request.RequiredDocumentTypes is null || request.RequiredDocumentTypes.Count == 0)
            return BadRequest("CustomerEmail and at least one required document type are needed.");

        var submission = await repository.CreateAsync(request.CustomerEmail, request.RequiredDocumentTypes, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = submission.Id }, new
        {
            submission.Id,
            submission.CustomerEmail,
            Required = submission.RequiredTypes,
            Received = submission.ReceivedTypes,
            submission.IsCompleted
        });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var submission = await repository.GetAsync(id, cancellationToken);
        if (submission is null) return NotFound();
        return Ok(new { submission.Id, submission.CustomerEmail, Required = submission.RequiredTypes, Received = submission.ReceivedTypes, submission.IsCompleted });
    }

    [HttpPost("{id:guid}/documents")]
    public async Task<IActionResult> AddDocument([FromRoute] Guid id, [FromBody] AddDocumentRequest request, CancellationToken cancellationToken)
    {
        var submission = await repository.GetAsync(id, cancellationToken);
        if (submission is null) return NotFound();

        submission.AddDocument(request.DocumentType);
        await repository.SaveAsync(submission, cancellationToken);

        if (submission.IsCompleted)
        {
            await completionPublisher.PublishAsync(submission, cancellationToken);
        }

        return Ok(new { submission.Id, submission.IsCompleted, Received = submission.ReceivedTypes });
    }
}
