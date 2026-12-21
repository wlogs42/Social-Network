using System.ComponentModel.DataAnnotations;
using System.Text;
using SocialNetwork.Application.Users;

namespace SocialNetwork.Application.Common.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class StrongPasswordAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string password)
            return ValidationResult.Success;

        var members = validationContext.MemberName is { } name ? new[] { name } : null;

        if (password.Length is < PasswordRules.MinLength or > PasswordRules.MaxLength)
            return new ValidationResult(
                $"Password must be between {PasswordRules.MinLength} and {PasswordRules.MaxLength} characters.",
                members);

        if (Encoding.UTF8.GetByteCount(password) > PasswordRules.MaxBytes)
            return new ValidationResult("Password is too long.", members);

        if (!password.Any(char.IsLower) || !password.Any(char.IsUpper) || !password.Any(char.IsDigit))
            return new ValidationResult(
                "Password must contain an uppercase letter, a lowercase letter and a digit.",
                members);

        if (password.Trim().Length != password.Length)
            return new ValidationResult("Password cannot start or end with whitespace.", members);

        return ValidationResult.Success;
    }
}
