using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BlueLineTransit_FinalProject.Services;
using BlueLineTransit_FinalProject.Models;

namespace BlueLineTransit_FinalProject.ViewModels
{
    public partial class ManageUsersViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;

        [ObservableProperty]
        private string fullName = string.Empty;

        [ObservableProperty]
        private string email = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        private string confirmPassword = string.Empty;

        [ObservableProperty]
        private string selectedRole = "Staff";

        [ObservableProperty]
        private string fullNameError = string.Empty;

        [ObservableProperty]
        private string emailError = string.Empty;

        [ObservableProperty]
        private string passwordError = string.Empty;

        [ObservableProperty]
        private string confirmPasswordError = string.Empty;

        [ObservableProperty]
        private string successMessage = string.Empty;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private bool isLoading = false;

        [ObservableProperty]
        private List<User> users = new();

        [ObservableProperty]
        private bool isEditModalVisible = false;

        [ObservableProperty]
        private bool isArchiveConfirmModalVisible = false;

        [ObservableProperty]
        private bool isSuccessModalVisible = false;

        [ObservableProperty]
        private string successModalMessage = string.Empty;

        [ObservableProperty]
        private User? selectedUserForEdit;

        [ObservableProperty]
        private User? userToArchive;

        [ObservableProperty]
        private string archiveConfirmMessageText = string.Empty;

        [ObservableProperty]
        private string editFullName = string.Empty;

        [ObservableProperty]
        private string editEmail = string.Empty;

        [ObservableProperty]
        private string editPassword = string.Empty;

        [ObservableProperty]
        private string editConfirmPassword = string.Empty;

        [ObservableProperty]
        private string editSelectedRole = "Staff";

        [ObservableProperty]
        private string editSelectedStatus = "Active";

        [ObservableProperty]
        private string editFullNameError = string.Empty;

        [ObservableProperty]
        private string editEmailError = string.Empty;

        [ObservableProperty]
        private string editPasswordError = string.Empty;

        [ObservableProperty]
        private string editConfirmPasswordError = string.Empty;

        public List<string> Roles { get; } = new() { "Staff", "Dispatcher" };

        public List<string> Statuses { get; } = new() { "Active", "Archived" };

        public ManageUsersViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            Task.Run(async () => await LoadUsers()); // Load users asynchronously
        }

        [RelayCommand]
        private async Task CreateUserAsync()
        {
            // Clear previous errors
            FullNameError = string.Empty;
            EmailError = string.Empty;
            PasswordError = string.Empty;
            ConfirmPasswordError = string.Empty;
            SuccessMessage = string.Empty;
            ErrorMessage = string.Empty;

            // Validate fields
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(FullName))
            {
                FullNameError = "Full name is required";
                isValid = false;
            }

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
            else if (Password.Length < 12)
            {
                PasswordError = "Password must be at least 12 characters";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                ConfirmPasswordError = "Please confirm your password";
                isValid = false;
            }
            else if (Password != ConfirmPassword)
            {
                ConfirmPasswordError = "Passwords do not match";
                isValid = false;
            }

            if (!isValid)
                return;

            try
            {
                IsLoading = true;

                var success = await _databaseService.CreateUserAsync(Email, Password, FullName, SelectedRole);

                if (success)
                {
                    // Clear form
                    FullName = string.Empty;
                    Email = string.Empty;
                    Password = string.Empty;
                    ConfirmPassword = string.Empty;
                    SelectedRole = "Staff";

                    // Reload users list
                    await LoadUsers();

                    // Show success modal
                    SuccessModalMessage = $"{SelectedRole} account created successfully!";
                    IsSuccessModalVisible = true;

                    // Auto-hide success modal after 3 seconds
                    await Task.Delay(3000);
                    IsSuccessModalVisible = false;
                    SuccessModalMessage = string.Empty;
                }
                else
                {
                    ErrorMessage = "Failed to create account. Email may already exist.";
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
        public void EditUserCommand(User user)
        {
            if (user == null) return;

            // Prevent editing admin accounts
            if (user.Role == "Admin")
            {
                ErrorMessage = "Cannot edit admin accounts";
                return;
            }

            SelectedUserForEdit = user;
            EditFullName = user.FullName;
            EditEmail = user.Email;
            EditPassword = string.Empty;
            EditConfirmPassword = string.Empty;
            EditSelectedRole = user.Role;
            EditSelectedStatus = user.Status;

            // Clear errors
            EditFullNameError = string.Empty;
            EditEmailError = string.Empty;
            EditPasswordError = string.Empty;
            EditConfirmPasswordError = string.Empty;
            ErrorMessage = string.Empty;

            // Ensure we're on the main thread
            MainThread.BeginInvokeOnMainThread(() =>
            {
                IsEditModalVisible = true;
            });
        }

        [RelayCommand]
        private void CloseEditModal()
        {
            IsEditModalVisible = false;
            SelectedUserForEdit = null;
            EditFullName = string.Empty;
            EditEmail = string.Empty;
            EditPassword = string.Empty;
            EditConfirmPassword = string.Empty;
            EditSelectedRole = "Staff";
            EditFullNameError = string.Empty;
            EditEmailError = string.Empty;
            EditPasswordError = string.Empty;
            EditConfirmPasswordError = string.Empty;
        }

        [RelayCommand]
        private async Task SaveEditUserAsync()
        {
            if (SelectedUserForEdit == null) return;

            // Clear previous errors
            EditFullNameError = string.Empty;
            EditEmailError = string.Empty;
            EditPasswordError = string.Empty;
            EditConfirmPasswordError = string.Empty;
            SuccessMessage = string.Empty;
            ErrorMessage = string.Empty;

            // Validate fields
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(EditFullName))
            {
                EditFullNameError = "Full name is required";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(EditEmail))
            {
                EditEmailError = "Email is required";
                isValid = false;
            }
            else if (!IsValidEmail(EditEmail))
            {
                EditEmailError = "Please enter a valid email address";
                isValid = false;
            }

            // Check if email is being changed and if it already exists
            if (EditEmail != SelectedUserForEdit.Email)
            {
                var existingUser = Users.FirstOrDefault(u => u.Email == EditEmail && u.Id != SelectedUserForEdit.Id);
                if (existingUser != null)
                {
                    EditEmailError = "This email is already in use";
                    isValid = false;
                }
            }

            // Password is optional when editing, but if provided, must be valid
            if (!string.IsNullOrWhiteSpace(EditPassword))
            {
                if (EditPassword.Length < 6)
                {
                    EditPasswordError = "Password must be at least 6 characters";
                    isValid = false;
                }
                else if (EditPassword != EditConfirmPassword)
                {
                    EditConfirmPasswordError = "Passwords do not match";
                    isValid = false;
                }
            }

            if (!isValid)
                return;

            try
            {
                IsLoading = true;

                // Update user properties
                SelectedUserForEdit.FullName = EditFullName;
                SelectedUserForEdit.Email = EditEmail;
                SelectedUserForEdit.Role = EditSelectedRole;
                SelectedUserForEdit.Status = EditSelectedStatus;

                // Update password if provided
                if (!string.IsNullOrWhiteSpace(EditPassword))
                {
                    SelectedUserForEdit.Password = HashPassword(EditPassword);
                }

                var success = await _databaseService.UpdateUserAsync(SelectedUserForEdit);

                if (success)
                {
                    await LoadUsers();
                    CloseEditModal();

                    // Show success modal
                    SuccessModalMessage = "User updated successfully!";
                    IsSuccessModalVisible = true;

                    // Auto-hide success modal after 3 seconds
                    await Task.Delay(3000);
                    IsSuccessModalVisible = false;
                    SuccessModalMessage = string.Empty;
                }
                else
                {
                    ErrorMessage = "Failed to update user";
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

        private string HashPassword(string password)
        {
            // Simple hash for demo purposes - in production, use proper hashing like BCrypt or Argon2
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        }

        [RelayCommand]
        public void ShowArchiveConfirmModalCommand(User user)
        {
            if (user == null) return;

            // Prevent archiving admin accounts
            if (user.Role == "Admin")
            {
                ErrorMessage = "Cannot archive admin accounts";
                return;
            }

            UserToArchive = user;
            var action = user.Status == "Active" ? "archive" : "activate";
            ArchiveConfirmMessageText = $"Are you sure you want to {action} this user?";
            
            // Ensure we're on the main thread
            MainThread.BeginInvokeOnMainThread(() =>
            {
                IsArchiveConfirmModalVisible = true;
            });
        }

        [RelayCommand]
        public async Task ConfirmArchiveAsync()
        {
            if (UserToArchive == null) return;

            try
            {
                var newStatus = UserToArchive.Status == "Active" ? "Archived" : "Active";
                var success = await _databaseService.UpdateUserStatusAsync(UserToArchive.Id, newStatus);
                if (success)
                {
                    IsArchiveConfirmModalVisible = false;
                    UserToArchive = null;
                    
                    // Show success modal
                    SuccessModalMessage = $"User {(newStatus == "Archived" ? "archived" : "activated")} successfully";
                    IsSuccessModalVisible = true;
                    
                    await LoadUsers();
                    
                    // Auto-hide success modal after 3 seconds
                    await Task.Delay(3000);
                    IsSuccessModalVisible = false;
                    SuccessModalMessage = string.Empty;
                }
                else
                {
                    ErrorMessage = "Failed to update user status";
                    IsArchiveConfirmModalVisible = false;
                    UserToArchive = null;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An error occurred: {ex.Message}";
                IsArchiveConfirmModalVisible = false;
                UserToArchive = null;
            }
        }

        [RelayCommand]
        public void CancelArchive()
        {
            IsArchiveConfirmModalVisible = false;
            UserToArchive = null;
        }

        private async Task LoadUsers()
        {
            try
            {
                var allUsers = await _databaseService.GetAllUsersAsync();
                
                // Ensure all users have UserId
                foreach (var user in allUsers)
                {
                    if (string.IsNullOrEmpty(user.UserId))
                    {
                        // Generate User ID based on Id
                        user.UserId = $"USR-{user.Id:D3}";
                        // Update in database
                        await _databaseService.UpdateUserAsync(user);
                    }
                }
                
                // Update on main thread to ensure UI updates properly
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Users = allUsers;
                });
            }
            catch
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Users = new List<User>();
                });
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

