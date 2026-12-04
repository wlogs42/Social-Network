using SocialNetwork.Application.Abstractions;

namespace SocialNetwork.Infrastructure.Security;

internal sealed class BCryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

}
