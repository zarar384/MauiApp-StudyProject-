namespace MauiApp_StudyProject_.Models
{
    public sealed record AuthSession(
        string AccessToken,
        DateTime ExpiresAtUtc
    );
}
