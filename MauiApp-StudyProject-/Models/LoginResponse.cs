namespace MauiApp_StudyProject_.Models
{
    // Represents the authentication response returned by the API.
    public sealed record LoginResponse(
        string AccessToken,
        string TokenType,
        DateTime ExpiresAtUtc
    );
}