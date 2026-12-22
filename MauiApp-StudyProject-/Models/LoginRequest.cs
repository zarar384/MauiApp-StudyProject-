namespace MauiApp_StudyProject_.Models
{
    // Represents the request body sent to POST /api/login.
    public sealed record LoginRequest(
        string Username,
        string Password
    );
}