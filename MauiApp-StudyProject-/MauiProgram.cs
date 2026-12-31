using MauiApp_StudyProject_.Configuration;
using MauiApp_StudyProject_.Data;
using MauiApp_StudyProject_.Services;
using MauiApp_StudyProject_.ViewModels;
using MauiApp_StudyProject_.Views;
using Microsoft.Extensions.Logging;

namespace MauiApp_StudyProject_;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Register SQLite connection and local services.
        builder.Services.AddSingleton<AppDatabase>();
        builder.Services.AddSingleton<IBeerService, BeerService>();

        // Share the selected data source across the application
        builder.Services.AddSingleton<BeerDataSourceState>();

        // Share the session store across the application.
        builder.Services.AddSingleton<AuthSessionStore>();

        // Authentication requests do not require a Bearer token.
        builder.Services.AddHttpClient<AuthService>(client =>
        {
            client.BaseAddress = new Uri(ApiConfig.BaseUrl);
        });

        // Register the authorization handler.
        builder.Services.AddTransient<BearerTokenHandler>();

        // Attach the authorization handler to the beer API client.
        builder.Services.AddHttpClient<IBeerApiService, BeerApiService>(
            client =>
            {
                client.BaseAddress = new Uri(ApiConfig.BaseUrl);
            })
            .AddHttpMessageHandler<BearerTokenHandler>();

        // Select between the remote API and local database.
        builder.Services.AddTransient<IBeerSelectorService, BeerServiceSelector>();

        // Register view models.
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<BeerViewModel>();
        builder.Services.AddTransient<BeerDetailViewModel>();

        // Register pages.
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<AppShell>();
        builder.Services.AddTransient<ContentPages.BeerList>();
        builder.Services.AddTransient<BeerDetailPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}