using MauiApp_StudyProject_.Models;

namespace MauiApp_StudyProject_.Services
{
    public sealed class BeerDataSourceState
    {
        private readonly IBeerApiService _apiService;
        private readonly AuthSessionStore _sessions;

        public BeerDataSource? Current { get; private set; }

        public BeerDataSourceState(
            IBeerApiService apiService,
            AuthSessionStore sessions)
        {
            _apiService = apiService;
            _sessions = sessions;
        }

        public async Task<BeerDataSource?> SelectAsync()
        {
            Current = null;

            // Use SQLite when the API is unavailable
            if (!await _apiService.IsAvailableAsync())
            {
                Current = BeerDataSource.Local;

                return Current;
            }

            // Require a valid session when the API is available
            var session = await _sessions.GetValidSessionAsync();

            // Service is available, but need to authenticate first
            if (session is null)
                return null;

            Current = BeerDataSource.Remote;
            return Current;
        }
    }
}