using MauiApp_StudyProject_.ViewModels;

namespace MauiApp_StudyProject_.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage(LoginViewModel viewModel, IServiceProvider services)
	{
		InitializeComponent();

		BindingContext = viewModel;

        // Handle successful authentication.
        viewModel.SignedIn += (_, _) =>
		{
            // Replace the root page to prevent navigation
            // back to the login page.
            if (Window is { } window && window.Page == this)
			{
				window.Page = services.GetRequiredService<AppShell>();
			}
		};
    }
}