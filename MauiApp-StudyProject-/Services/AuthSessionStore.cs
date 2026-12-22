using MauiApp_StudyProject_.Configuration;
using MauiApp_StudyProject_.Models;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace MauiApp_StudyProject_.Services
{
    public sealed class AuthSessionStore
    {
        private readonly ILogger<AuthSessionStore> _logger;

        // Prevent concurrent reads and writes to the stored session.
        private readonly SemaphoreSlim _gate = new(1, 1);

        public AuthSessionStore(ILogger<AuthSessionStore> logger)
        {
            _logger = logger;
        }

        public async Task<AuthSession?> GetValidSessionAsync()
        {
            await _gate.WaitAsync();

            try
            {
                // Retrieve the serialized session from secure storage.
                var json = await SecureStorage.Default.GetAsync(SecureStorageKeys.AuthSession);

                if (string.IsNullOrWhiteSpace(json))
                    return null;

                AuthSession? session;

                try
                {
                    session = JsonSerializer.Deserialize<AuthSession>(json);
                }
                catch (JsonException)
                {
                    _logger.LogWarning("Invalid session format.");
                    session = null;
                }

                // Check whether the stored access token has expired.
                if (session is not null &&
                    !string.IsNullOrWhiteSpace(session.AccessToken) &&
                    session.ExpiresAtUtc > DateTime.UtcNow)
                {
                    return session;
                }

                // Remove expired or corrupted session data.
                SecureStorage.Default.Remove(SecureStorageKeys.AuthSession);

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to read the saved session.");

                return null;
            }
            finally
            {
                _gate.Release();
            }
        }

        public async Task SaveAsync(AuthSession session)
        {
            await _gate.WaitAsync();

            try
            {
                // Serialize the session before storing it.
                var json = JsonSerializer.Serialize(session);

                // Store the session using platform-specific secure storage.
                await SecureStorage.Default.SetAsync(SecureStorageKeys.AuthSession, json);
            }
            finally
            {
                _gate.Release();
            }
        }
    }
}