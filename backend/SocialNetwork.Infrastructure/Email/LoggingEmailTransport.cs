using Microsoft.Extensions.Logging;
using SocialNetwork.Application.Abstractions;

namespace SocialNetwork.Infrastructure.Email;

internal sealed class LoggingEmailTransport(ILogger<LoggingEmailTransport> logger) : IEmailTransport
{
    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Email to {To}\nSubject: {Subject}\n\n{Body}",
            message.To,
            message.Subject,
            message.TextBody);

        return Task.CompletedTask;
    }
}
