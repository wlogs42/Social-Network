using System.ComponentModel.DataAnnotations;

namespace SocialNetwork.Application.Auth;

public sealed class AuthOptions
{
    public const string SectionName = "Auth";

    [Required, Url]
    public string ClientBaseUrl { get; init; } = string.Empty;

    [Range(typeof(TimeSpan), "01:00:00", "90.00:00:00")]
    public TimeSpan RefreshTokenLifetime { get; init; } = TimeSpan.FromDays(14);

    [Range(typeof(TimeSpan), "00:10:00", "7.00:00:00")]
    public TimeSpan EmailConfirmationTokenLifetime { get; init; } = TimeSpan.FromHours(24);

    [Range(typeof(TimeSpan), "00:05:00", "1.00:00:00")]
    public TimeSpan PasswordResetTokenLifetime { get; init; } = TimeSpan.FromHours(1);

    [Range(3, 20)]
    public int MaxFailedLoginAttempts { get; init; } = 5;

    [Range(typeof(TimeSpan), "00:01:00", "1.00:00:00")]
    public TimeSpan LockoutDuration { get; init; } = TimeSpan.FromMinutes(15);
}
