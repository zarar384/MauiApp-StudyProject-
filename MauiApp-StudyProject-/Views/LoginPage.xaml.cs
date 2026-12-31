using MauiApp_StudyProject_.ViewModels;
using Microsoft.Extensions.Logging;

namespace MauiApp_StudyProject_.Views;

public partial class LoginPage : ContentPage
{
    private readonly ILogger<LoginPage> _logger;

    public LoginPage(
        LoginViewModel viewModel,
        ILogger<LoginPage> logger)
    {
        _logger = logger;

        BindingContext = viewModel;

        InitializeComponent();

        // Handle successful authentication.
        viewModel.SignedIn += OnSignedIn;
    }

    private async void OnSignedIn(object? sender, EventArgs e)
    {
        try
        {
            var shell = Shell.Current;

            // Ignore authentication completed after leaving the page.
            if (shell?.CurrentPage != this)
                return;

            // Remove the login page from the navigation stack.
            await shell.GoToAsync("..", false);

            // Navigate to the protected section.
            await shell.GoToAsync(AppShell.BeersRoute);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,"Failed to navigate after authentication.");

            await Shell.Current.DisplayAlertAsync(
                "Navigation error",
                "Unable to open the beer list.",
                "OK");
        }
    }
}