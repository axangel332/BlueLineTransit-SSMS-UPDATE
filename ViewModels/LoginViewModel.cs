using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BlueLineTransit_FinalProject.Services;
using BlueLineTransit_FinalProject.Models;

namespace BlueLineTransit_FinalProject.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;

        [ObservableProperty]
        private string email = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        private string emailError = string.Empty;

        [ObservableProperty]
        private string passwordError = string.Empty;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private bool isLoading = false;

        public LoginViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        [RelayCommand]
        private async Task LoginAsync()
        {
            // Clear previous errors
            EmailError = string.Empty;
            PasswordError = string.Empty;
            ErrorMessage = string.Empty;

            // Validate fields
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(Email))
            {
                EmailError = "Email is required";
                isValid = false;
            }
            else if (!IsValidEmail(Email))
            {
                EmailError = "Please enter a valid email address";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                PasswordError = "Password is required";
                isValid = false;
            }

            if (!isValid)
                return;

            try
            {
                IsLoading = true;

                    var user = await _databaseService.ValidateUserAsync(Email, Password);

                    if (user != null)
                    {
                        // Store current user in session
                        UserSessionService.SetCurrentUser(user);
                        
                        // Navigate based on user role
                        if (user.Role == "Dispatcher")
                        {
                            await Shell.Current.GoToAsync("//DispatcherLayoutPage");
                        }
                        else
                        {
                            // Admin, Staff, etc. go to admin panel
                            await Shell.Current.GoToAsync("//MainLayoutPage");
                        }
                    }
                else
                {
                    ErrorMessage = "Invalid email or password";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An error occurred: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task ForgotPasswordAsync()
        {
            // TODO: Implement forgot password functionality
            if (Application.Current?.Windows.Count > 0)
            {
                var page = Application.Current.Windows[0].Page;
                if (page != null)
                {
                    await page.DisplayAlert(
                        "Forgot Password", 
                        "Please contact your administrator to reset your password.", 
                        "OK");
                }
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}

