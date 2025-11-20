using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BlueLineTransit_FinalProject.Services;
using BlueLineTransit_FinalProject.Models;
using Microsoft.Maui.ApplicationModel;

namespace BlueLineTransit_FinalProject.ViewModels
{
    public partial class ManageClientsViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;

        [ObservableProperty]
        private string fullName = string.Empty;

        [ObservableProperty]
        private string email = string.Empty;

        [ObservableProperty]
        private string contactNumber = string.Empty;

        [ObservableProperty]
        private string address = string.Empty;

        [ObservableProperty]
        private string fullNameError = string.Empty;

        [ObservableProperty]
        private string emailError = string.Empty;

        [ObservableProperty]
        private string contactNumberError = string.Empty;

        [ObservableProperty]
        private string addressError = string.Empty;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private bool isLoading = false;

        [ObservableProperty]
        private List<Client> clients = new();

        [ObservableProperty]
        private string searchText = string.Empty;

        [ObservableProperty]
        private bool isAddClientModalVisible = false;

        [ObservableProperty]
        private bool isEditModalVisible = false;

        [ObservableProperty]
        private bool isDeleteConfirmModalVisible = false;

        [ObservableProperty]
        private bool isSuccessModalVisible = false;

        [ObservableProperty]
        private string successModalMessage = string.Empty;

        [ObservableProperty]
        private Client? selectedClientForEdit;

        [ObservableProperty]
        private Client? clientToDelete;

        [ObservableProperty]
        private string deleteConfirmMessageText = string.Empty;

        [ObservableProperty]
        private string editFullName = string.Empty;

        [ObservableProperty]
        private string editEmail = string.Empty;

        [ObservableProperty]
        private string editContactNumber = string.Empty;

        [ObservableProperty]
        private string editAddress = string.Empty;

        [ObservableProperty]
        private string editFullNameError = string.Empty;

        [ObservableProperty]
        private string editEmailError = string.Empty;

        [ObservableProperty]
        private string editContactNumberError = string.Empty;

        [ObservableProperty]
        private string editAddressError = string.Empty;

        public List<Client> FilteredClients
        {
            get
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                    return Clients;

                return Clients.Where(c =>
                    c.FullName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    c.Email.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    c.ContactNumber.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    c.Address.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }
        }

        public ManageClientsViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            Task.Run(async () => await LoadClients()); // Load clients asynchronously
        }

        partial void OnSearchTextChanged(string value)
        {
            OnPropertyChanged(nameof(FilteredClients));
        }

        partial void OnClientsChanged(List<Client> value)
        {
            OnPropertyChanged(nameof(FilteredClients));
        }

        [RelayCommand]
        private async Task CreateClientAsync()
        {
            // Clear previous errors
            FullNameError = string.Empty;
            EmailError = string.Empty;
            ContactNumberError = string.Empty;
            AddressError = string.Empty;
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

            if (string.IsNullOrWhiteSpace(ContactNumber))
            {
                ContactNumberError = "Contact number is required";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(Address))
            {
                AddressError = "Address is required";
                isValid = false;
            }

            if (!isValid)
                return;

            try
            {
                IsLoading = true;

                var success = await _databaseService.CreateClientAsync(FullName, Email, ContactNumber, Address);

                if (success)
                {
                    // Clear form
                    FullName = string.Empty;
                    Email = string.Empty;
                    ContactNumber = string.Empty;
                    Address = string.Empty;

                    // Reload clients list
                    await LoadClients();

                    // Show success modal
                    SuccessModalMessage = "Client added successfully!";
                    IsSuccessModalVisible = true;

                    // Auto-hide success modal after 3 seconds
                    await Task.Delay(3000);
                    IsSuccessModalVisible = false;
                    SuccessModalMessage = string.Empty;
                }
                else
                {
                    ErrorMessage = "Failed to create client. Email may already exist.";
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
        public void EditClientCommand(Client client)
        {
            if (client == null) return;

            SelectedClientForEdit = client;
            EditFullName = client.FullName;
            EditEmail = client.Email;
            EditContactNumber = client.ContactNumber;
            EditAddress = client.Address;

            // Clear errors
            EditFullNameError = string.Empty;
            EditEmailError = string.Empty;
            EditContactNumberError = string.Empty;
            EditAddressError = string.Empty;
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
            SelectedClientForEdit = null;
            EditFullName = string.Empty;
            EditEmail = string.Empty;
            EditContactNumber = string.Empty;
            EditAddress = string.Empty;
            EditFullNameError = string.Empty;
            EditEmailError = string.Empty;
            EditContactNumberError = string.Empty;
            EditAddressError = string.Empty;
        }

        [RelayCommand]
        private async Task SaveEditClientAsync()
        {
            if (SelectedClientForEdit == null) return;

            // Clear previous errors
            EditFullNameError = string.Empty;
            EditEmailError = string.Empty;
            EditContactNumberError = string.Empty;
            EditAddressError = string.Empty;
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

            if (string.IsNullOrWhiteSpace(EditContactNumber))
            {
                EditContactNumberError = "Contact number is required";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(EditAddress))
            {
                EditAddressError = "Address is required";
                isValid = false;
            }

            // Check if email is being changed and if it already exists
            if (EditEmail != SelectedClientForEdit.Email)
            {
                var existingClient = Clients.FirstOrDefault(c => c.Email == EditEmail && c.Id != SelectedClientForEdit.Id);
                if (existingClient != null)
                {
                    EditEmailError = "This email is already in use";
                    isValid = false;
                }
            }

            if (!isValid)
                return;

            try
            {
                IsLoading = true;

                // Update client properties
                SelectedClientForEdit.FullName = EditFullName;
                SelectedClientForEdit.Email = EditEmail;
                SelectedClientForEdit.ContactNumber = EditContactNumber;
                SelectedClientForEdit.Address = EditAddress;

                var success = await _databaseService.UpdateClientAsync(SelectedClientForEdit);

                if (success)
                {
                    await LoadClients();
                    CloseEditModal();

                    // Show success modal
                    SuccessModalMessage = "Client updated successfully!";
                    IsSuccessModalVisible = true;

                    // Auto-hide success modal after 3 seconds
                    await Task.Delay(3000);
                    IsSuccessModalVisible = false;
                    SuccessModalMessage = string.Empty;
                }
                else
                {
                    ErrorMessage = "Failed to update client";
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
        public void ShowDeleteConfirmModalCommand(Client client)
        {
            if (client == null) return;

            ClientToDelete = client;
            DeleteConfirmMessageText = $"Are you sure you want to delete client {client.FullName}? This action cannot be undone.";
            
            // Ensure we're on the main thread
            MainThread.BeginInvokeOnMainThread(() =>
            {
                IsDeleteConfirmModalVisible = true;
            });
        }

        [RelayCommand]
        public async Task ConfirmDeleteAsync()
        {
            if (ClientToDelete == null) return;

            try
            {
                var success = await _databaseService.DeleteClientAsync(ClientToDelete.Id);
                if (success)
                {
                    IsDeleteConfirmModalVisible = false;
                    ClientToDelete = null;
                    
                    // Show success modal
                    SuccessModalMessage = "Client deleted successfully";
                    IsSuccessModalVisible = true;
                    
                    await LoadClients();
                    
                    // Auto-hide success modal after 3 seconds
                    await Task.Delay(3000);
                    IsSuccessModalVisible = false;
                    SuccessModalMessage = string.Empty;
                }
                else
                {
                    ErrorMessage = "Failed to delete client";
                    IsDeleteConfirmModalVisible = false;
                    ClientToDelete = null;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An error occurred: {ex.Message}";
                IsDeleteConfirmModalVisible = false;
                ClientToDelete = null;
            }
        }

        [RelayCommand]
        public void CancelDelete()
        {
            IsDeleteConfirmModalVisible = false;
            ClientToDelete = null;
        }

        [RelayCommand]
        public void ShowAddClientModal()
        {
            // Clear form
            FullName = string.Empty;
            Email = string.Empty;
            ContactNumber = string.Empty;
            Address = string.Empty;
            FullNameError = string.Empty;
            EmailError = string.Empty;
            ContactNumberError = string.Empty;
            AddressError = string.Empty;
            ErrorMessage = string.Empty;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                IsAddClientModalVisible = true;
            });
        }

        [RelayCommand]
        public void CloseAddClientModal()
        {
            IsAddClientModalVisible = false;
            FullName = string.Empty;
            Email = string.Empty;
            ContactNumber = string.Empty;
            Address = string.Empty;
            FullNameError = string.Empty;
            EmailError = string.Empty;
            ContactNumberError = string.Empty;
            AddressError = string.Empty;
        }

        private async Task LoadClients()
        {
            try
            {
                var allClients = await _databaseService.GetAllClientsAsync();
                
                // Update on main thread to ensure UI updates properly
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Clients = allClients;
                });
            }
            catch
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Clients = new List<Client>();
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

