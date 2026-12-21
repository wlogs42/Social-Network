namespace SocialNetwork.Application.Users;

public static class UsernameRules
{
    public const int MinLength = 3;
    public const string Pattern = "^[A-Za-z0-9](?:[A-Za-z0-9._]*[A-Za-z0-9])?$";
    public const string Message = "Username may contain letters, digits, dots and underscores, and must start and end with a letter or digit.";
}
