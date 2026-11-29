using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MauiApp_StudyProject_.ViewModels
{
    public partial class LoginViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string username = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasMessage))]
        private string message = string.Empty;

        public bool HasMessage => !string.IsNullOrEmpty(Message);

        [RelayCommand]
        private void Login()
        {
            if (string.IsNullOrWhiteSpace(Username))
            {
                Message = "Enter your username.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                Message = "Enter your password.";
                return;
            }

            Message = "Sign-in is not connected to the API yet.";
            // TODO
        }
    }
}
