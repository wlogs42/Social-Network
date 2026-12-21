using SocialNetwork.Application.Auth;

namespace SocialNetwork.API.Security;

public sealed class RefreshTokenCookie(IHostEnvironment environment)
{
    private const string Name = "refresh_token";
    private const string Path = "/api/auth";

    public string? Read(HttpRequest request) => request.Cookies[Name];

    public void Write(HttpResponse response, AuthSession session) =>
        response.Cookies.Append(Name, session.RefreshToken, Options(response.HttpContext, session.RefreshTokenExpiresAt));

    public void Clear(HttpResponse response) =>
        response.Cookies.Delete(Name, Options(response.HttpContext, null));

    private CookieOptions Options(HttpContext context, DateTime? expiresAt) => new()
    {
        HttpOnly = true,
        Secure = context.Request.IsHttps || !environment.IsDevelopment(),
        SameSite = SameSiteMode.Strict,
        Path = Path,
        Expires = expiresAt,
        IsEssential = true
    };
}
