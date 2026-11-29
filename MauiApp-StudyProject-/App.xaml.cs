using MauiApp_StudyProject_.Configuration;
using MauiApp_StudyProject_.Data;
using MauiApp_StudyProject_.Models;
using MauiApp_StudyProject_.Views;
using System.Diagnostics;
using System.Text.Json;

namespace MauiApp_StudyProject_;

public partial class App : Application
{
	private readonly AppDatabase _db;

	public App(AppDatabase db)
	{
		InitializeComponent();

		_db = db;
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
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

        // subscribe to the Loaded event of the loading page
        loadingPage.Loaded += OnLoadingPageLoaded;
        return window;

		async void OnLoadingPageLoaded(object? sender, EventArgs e)
		{
			// unsubscribe from the Loaded event to avoid multiple calls
			loadingPage.Loaded -= OnLoadingPageLoaded;

			try
			{
				// Initialize the database
				await _db.InitializeAsync();

				if(await HasSavedSessionAsync())
                {
                    // Navigate to the main page if a valid session exists
                    window.Page = new MainPage();
                }
                else
                {
                    // Navigate to the login page if no valid session exists
                    window.Page = new LoginPage();
                }

                // Navigate to the main page after initialization
                window.Page = new MainPage();

			}
			catch (Exception ex)
			{
				Debug.WriteLine($"Error during app initialization: {ex.Message}");

                loadingPage.Content = new Label
                {
                    Text = "An error occurred during app initialization.",
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center
                };
            }
		}
	}

	private static async Task<bool> HasSavedSessionAsync() 
	{
		string? json = await SecureStorage.Default.GetAsync(SecureStorageKeys.AuthSession);

		if(string.IsNullOrWhiteSpace(json))
			return false;

		try
		{
            // check if the session data is valid and not expired
            var session = JsonSerializer.Deserialize<AuthSession>(json);

			if(session is not null &&
                !string.IsNullOrWhiteSpace(session.AccessToken) &&
				session.ExpiresAtUtc > DateTime.UtcNow)
			{
                return true;
            }

        }
		catch(JsonException ex)
		{
			Debug.WriteLine($"Failed to deserialize session data: {ex.Message}");
        }

        // remove unvalid or expired session data 
        SecureStorage.Default.Remove(SecureStorageKeys.AuthSession);
        return false;
	}
}