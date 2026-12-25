using MauiApp_StudyProject_.Data;
using MauiApp_StudyProject_.Services;
using MauiApp_StudyProject_.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace MauiApp_StudyProject_;

public partial class App : Application
{
    private readonly AppDatabase _db;
    private readonly AuthSessionStore _sessions;
    private readonly IServiceProvider _services;
    private readonly ILogger<App> _logger;

    public App(
        AppDatabase db,
        AuthSessionStore sessions,
        IServiceProvider services,
        ILogger<App> logger)
    {
        InitializeComponent();

        _db = db;
        _sessions = sessions;
        _services = services;
        _logger = logger;
    }

    protected override Window CreateWindow(
        IActivationState? activationState)
    {
        // Display a loading indicator during initialization.
        var loadingPage = new ContentPage
        {
            Content = new ActivityIndicator
            {
                IsRunning = true,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center
            }
        };

        var window = new Window(loadingPage);

        loadingPage.Loaded += OnLoadingPageLoaded;

        return window;

        async void OnLoadingPageLoaded(object? sender, EventArgs e)
        {
            // Prevent multiple initialization calls.
            loadingPage.Loaded -= OnLoadingPageLoaded;

            try
            {
                // Initialize the local SQLite database.
                await _db.InitializeAsync();

                // Restore the previously saved session.
                var session = await _sessions.GetValidSessionAsync();

                // Resolve the appropriate root page using DI.
                window.Page = session is not null
                    ? _services.GetRequiredService<AppShell>()
                    : _services.GetRequiredService<LoginPage>();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to initialize the application.");

                loadingPage.Content = new Label
                {
                    Text = "An error occurred during app initialization.",
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center
                };
            }
        }
    }
}