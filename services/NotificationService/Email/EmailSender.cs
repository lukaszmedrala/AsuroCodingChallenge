namespace NotificationService.Email;

public interface IEmailSender
{
    Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default);
}

public sealed class ConsoleEmailSender : IEmailSender
{
    public Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"[EMAIL] To: {to}\nSubject: {subject}\n{body}");
        return Task.CompletedTask;
    }
}
