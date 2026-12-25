using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp_StudyProject_.Services;
using Microsoft.Extensions.Logging;
using System.Net;

namespace MauiApp_StudyProject_.ViewModels
{
    public partial class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        private readonly ILogger<LoginViewModel> _logger;

        // Notify the view when authentication succeeds.
        public event EventHandler? SignedIn;

        public LoginViewModel(
            AuthService authService,
            ILogger<LoginViewModel> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [ObservableProperty]
        private string username = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasMessage))]
        private string message = string.Empty;

        public bool HasMessage => !string.IsNullOrEmpty(Message);

        [RelayCommand]
        private async Task LoginAsync()
        {
            if (IsLoading)
                return;

            // Validate user input before calling the API.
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

            try
            {
                IsLoading = true;
                Message = string.Empty;

                // Preserve whitespace in the password.
                var success = await _authService.LoginAsync(Username.Trim(), Password);

                if (!success)
                {
                    Message = "Invalid credentials or account unavailable.";
                    return;
                }

                Password = string.Empty;

                // Notify the page to perform navigation.
                SignedIn?.Invoke(this, EventArgs.Empty);
            }
            catch (HttpRequestException ex)
                when (ex.StatusCode == HttpStatusCode.TooManyRequests)
            {
                Message = "Too many login attempts. Please try again later.";
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning(ex, "Login request failed.");

                Message = ex.StatusCode is null
                    ? "Unable to connect to the server."
                    : "The server could not complete sign-in.";
            }
            catch (TaskCanceledException)
            {
                Message = "The login request timed out.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to complete sign-in.");

                Message = "Unable to sign in. Please try again.";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}