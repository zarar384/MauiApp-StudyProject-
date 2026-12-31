using MauiApp_StudyProject_.Models;

namespace MauiApp_StudyProject_.Services
{
    public class BeerServiceSelector : IBeerSelectorService
    {
        private readonly IBeerService _dbService;
        private readonly IBeerApiService _apiService;
        private readonly BeerDataSourceState _dataSource;

        public BeerServiceSelector(
            IBeerService dbService,
            IBeerApiService apiService,
            BeerDataSourceState dataSource)
        {
            _dbService = dbService;
            _apiService = apiService;
            _dataSource = dataSource;
        }

        public async Task<List<Beer>> GetBeersAsync()
        {
            return UseApi
                ? await _apiService.GetBeersAsync()
                : await _dbService.GetBeersAsync();
        }

        public async Task<Beer?> GetBeerByIdAsync(int beerId)
        {
            return UseApi
                ? await _apiService.GetBeerByIdAsync(beerId)
                : await _dbService.GetBeerByIdAsync(beerId);
        }

        public async Task<Beer> AddBeerAsync(Beer beer)
        {
            return UseApi
                ? await _apiService.AddBeerAsync(beer)
                : await _dbService.AddBeerAsync(beer);
        }

        public async Task UpdateBeerAsync(Beer beer)
        {
            if (UseApi)
                await _apiService.UpdateBeerAsync(beer.Id, beer);
            else
                await _dbService.UpdateBeerAsync(beer);
        }

        public async Task DeleteBeerAsync(Beer beer)
        {
            if (UseApi)
                await _apiService.DeleteBeerAsync(beer.Id);
            else
                await _dbService.DeleteBeerAsync(beer);
        }

        private bool UseApi => _dataSource.Current switch
        {
            BeerDataSource.Remote => true,
            BeerDataSource.Local => false,
            _ => throw new InvalidOperationException("Beer data source has not been selected.")
        };
    }
}
