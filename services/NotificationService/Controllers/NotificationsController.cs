using Microsoft.AspNetCore.Mvc;
using NotificationService.Infrastructure;

namespace NotificationService.Controllers;

[ApiController]
[Route("notifications")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationRepository repository;
    public NotificationsController(INotificationRepository repository) => this.repository = repository;

    [HttpGet]
    public IActionResult GetAll() => Ok(repository.GetAll());

    [HttpGet("{submissionId:guid}")]
    public IActionResult Get([FromRoute] Guid submissionId)
    {
        var item = repository.Get(submissionId);
        return item is null ? NotFound() : Ok(item);
    }
}
