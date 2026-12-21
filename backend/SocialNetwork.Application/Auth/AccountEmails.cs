using System.Net;
using Microsoft.Extensions.Options;
using SocialNetwork.Application.Abstractions;
using SocialNetwork.Domain.Auth;
using SocialNetwork.Domain.Users;

namespace SocialNetwork.Application.Auth;

internal sealed class AccountEmails(
    IOneTimeTokenRepository oneTimeTokens,
    ISecureTokenGenerator tokenGenerator,
    IOptions<AuthOptions> options)
{
    private readonly AuthOptions _options = options.Value;

    public async Task<EmailMessage> PrepareEmailConfirmationAsync(User user, DateTime now, CancellationToken cancellationToken)
    {
        var token = await IssueAsync(user, OneTimeTokenPurpose.EmailConfirmation, _options.EmailConfirmationTokenLifetime, now, cancellationToken);
        var link = BuildLink("auth/confirm-email", token);

        return Compose(
            user,
            "Confirm your email",
            "Thanks for signing up. Please confirm your email address to activate your account.",
            "Confirm email",
            link,
            $"The link expires in {Describe(_options.EmailConfirmationTokenLifetime)}.");
    }

    public async Task<EmailMessage> PreparePasswordResetAsync(User user, DateTime now, CancellationToken cancellationToken)
    {
        var token = await IssueAsync(user, OneTimeTokenPurpose.PasswordReset, _options.PasswordResetTokenLifetime, now, cancellationToken);
        var link = BuildLink("auth/reset-password", token);

        return Compose(
            user,
            "Reset your password",
            "We received a request to reset your password. If it was you, use the button below to choose a new one.",
            "Reset password",
            link,
            $"The link expires in {Describe(_options.PasswordResetTokenLifetime)}. If you did not request a reset, you can safely ignore this email.");
    }

    public EmailMessage PasswordChanged(User user) => Compose(
        user,
        "Your password was changed",
        "The password for your account was just changed and all other sessions were signed out.",
        "Sign in",
        BuildLink("auth/login"),
        "If this was not you, reset your password immediately.");

    public EmailMessage RegistrationAttempt(User user) => Compose(
        user,
        "Sign-up attempt with your email",
        "Someone tried to create a new account using this email address, but you already have one.",
        "Reset password",
        BuildLink("auth/forgot-password"),
        "If this was you and you forgot your password, you can reset it. Otherwise no action is needed.");

    private async Task<string> IssueAsync(
        User user,
        OneTimeTokenPurpose purpose,
        TimeSpan lifetime,
        DateTime now,
        CancellationToken cancellationToken)
    {
        foreach (var previous in await oneTimeTokens.GetUnconsumedAsync(user.Id, purpose, cancellationToken))
            previous.Consume(now);

        var token = tokenGenerator.Generate();
        oneTimeTokens.Add(OneTimeToken.Issue(user.Id, purpose, token.Hash, now, lifetime));

        return token.Value;
    }

    private string BuildLink(string path, string? token = null)
    {
        var url = $"{_options.ClientBaseUrl.TrimEnd('/')}/{path}";
        return token is null ? url : $"{url}?token={Uri.EscapeDataString(token)}";
    }

    private static string Describe(TimeSpan lifetime) =>
        lifetime.TotalHours >= 1 ? $"{lifetime.TotalHours:0.#} hour(s)" : $"{lifetime.TotalMinutes:0} minutes";

    private static EmailMessage Compose(User user, string subject, string intro, string action, string link, string footer)
    {
        var name = WebUtility.HtmlEncode(user.AccountName);
        var href = WebUtility.HtmlEncode(link);

        var html = $"""
            <!doctype html>
            <html>
            <body style="margin:0;padding:24px;background:#f6f7f9;font-family:system-ui,-apple-system,'Segoe UI',Roboto,sans-serif;color:#1c2026">
              <div style="max-width:480px;margin:0 auto;padding:32px;background:#fff;border:1px solid #e3e6eb;border-radius:10px">
                <h2 style="margin:0 0 16px">{WebUtility.HtmlEncode(subject)}</h2>
                <p>Hi {name},</p>
                <p>{WebUtility.HtmlEncode(intro)}</p>
                <p style="margin:28px 0">
                  <a href="{href}" style="display:inline-block;padding:10px 20px;background:#3b5bdb;color:#fff;border-radius:8px;text-decoration:none">{WebUtility.HtmlEncode(action)}</a>
                </p>
                <p style="color:#6b7380;font-size:13px">{WebUtility.HtmlEncode(footer)}</p>
                <p style="color:#6b7380;font-size:13px;word-break:break-all">{href}</p>
              </div>
            </body>
            </html>
            """;

        var text = $"""
            Hi {user.AccountName},

            {intro}

            {action}: {link}

            {footer}
            """;

        return new EmailMessage(user.Email, subject, html, text);
    }
}
