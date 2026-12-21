namespace SocialNetwork.Application.Abstractions;

public sealed record SecureToken(string Value, string Hash);

public interface ISecureTokenGenerator
{
    SecureToken Generate();
    string Hash(string token);
}
