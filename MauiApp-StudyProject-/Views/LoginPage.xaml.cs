using MauiApp_StudyProject_.ViewModels;

namespace MauiApp_StudyProject_.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
		BindingContext = new LoginViewModel();
    }
}