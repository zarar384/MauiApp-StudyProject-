using MauiApp_StudyProject_.Models;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace MauiApp_StudyProject_.Services
{
    public sealed class AuthService
    {
        private readonly HttpClient _http;
        private readonly AuthSessionStore _sessions;

        public AuthService(HttpClient http, AuthSessionStore sessions)
        {
            _http = http;
            _sessions = sessions;
        }

        public async Task<bool> LoginAsync(string username, string password)
        {
            // Create the authentication request.
            var request = new LoginRequest(username, password);

            // Serialize the request and send it to the API.
            using var response = await _http.PostAsJsonAsync("api/login", request);

            // Invalid credentials or an unavailable account.
            if (response.StatusCode == HttpStatusCode.Unauthorized)
                return false;

            // Throw an exception for other unsuccessful HTTP responses.
            response.EnsureSuccessStatusCode();

            // Deserialize the authentication response.
            var result = await response.Content.ReadFromJsonAsync<LoginResponse>()
                ?? throw new JsonException("The login response is empty.");

            // Validate the response before saving the session.
            if (!string.Equals(result.TokenType, "Bearer", StringComparison.OrdinalIgnoreCase) ||
                 string.IsNullOrWhiteSpace(result.AccessToken) ||
                 result.ExpiresAtUtc <= DateTime.UtcNow)
            {
                throw new JsonException("The login response contains an invalid session.");
            }

            // Map the API response to the local session model.
            var session = new AuthSession(result.AccessToken, result.ExpiresAtUtc);

            await _sessions.SaveAsync(session);

            return true;
        }
    }
}