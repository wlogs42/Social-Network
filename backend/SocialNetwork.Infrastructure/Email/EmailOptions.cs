using System.ComponentModel.DataAnnotations;

namespace SocialNetwork.Infrastructure.Email;

public sealed class EmailOptions
{
    public const string SectionName = "Email";

    [Required, EmailAddress]
    public string FromAddress { get; init; } = string.Empty;

    [Required]
    public string FromName { get; init; } = string.Empty;

    public SmtpOptions Smtp { get; init; } = new();

    public sealed class SmtpOptions
    {
        public string? Host { get; init; }

        [Range(1, 65535)]
        public int Port { get; init; } = 587;

        public string? Username { get; init; }

        public string? Password { get; init; }

        public SmtpSecurity Security { get; init; } = SmtpSecurity.StartTls;
    }
}

public enum SmtpSecurity
{
    StartTls,
    SslOnConnect,
    None
}
