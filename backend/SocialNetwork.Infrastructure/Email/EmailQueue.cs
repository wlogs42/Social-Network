using System.Threading.Channels;
using SocialNetwork.Application.Abstractions;

namespace SocialNetwork.Infrastructure.Email;

internal sealed class EmailQueue : IEmailSender
{
    private readonly Channel<EmailMessage> _channel = Channel.CreateBounded<EmailMessage>(
        new BoundedChannelOptions(1_000)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true
        });

    public ChannelReader<EmailMessage> Reader => _channel.Reader;

    public ValueTask SendAsync(EmailMessage message, CancellationToken cancellationToken) =>
        _channel.Writer.WriteAsync(message, cancellationToken);
}
