using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace SocialNetwork.Infrastructure.Email;

internal sealed class EmailDispatcher(
    EmailQueue queue,
    IEmailTransport transport,
    ILogger<EmailDispatcher> logger) : BackgroundService
{
    private static readonly TimeSpan[] RetryDelays = [TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(30)];

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var message in queue.Reader.ReadAllAsync(stoppingToken))
        {
            for (var attempt = 0; ; attempt++)
            {
                try
                {
                    await transport.SendAsync(message, stoppingToken);
                    break;
                }
                catch (Exception exception) when (exception is not OperationCanceledException)
                {
                    if (attempt == RetryDelays.Length)
                    {
                        logger.LogError(exception, "Failed to send email \"{Subject}\"", message.Subject);
                        break;
                    }

                    logger.LogWarning(exception, "Sending email \"{Subject}\" failed, retrying", message.Subject);
                    await Task.Delay(RetryDelays[attempt], stoppingToken);
                }
            }
        }
    }
}
