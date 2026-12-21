namespace SocialNetwork.Application.Abstractions;

public sealed record EmailMessage(string To, string Subject, string HtmlBody, string TextBody);

public interface IEmailSender
{
    ValueTask SendAsync(EmailMessage message, CancellationToken cancellationToken);
}
