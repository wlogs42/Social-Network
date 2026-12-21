using SocialNetwork.Application.Abstractions;

namespace SocialNetwork.Infrastructure.Email;

internal interface IEmailTransport
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken);
}
