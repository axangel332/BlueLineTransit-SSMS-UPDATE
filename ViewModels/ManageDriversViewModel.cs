using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BlueLineTransit_FinalProject.Services;
using BlueLineTransit_FinalProject.Models;
using Microsoft.Maui.ApplicationModel;

namespace BlueLineTransit_FinalProject.ViewModels
{
    public partial class ManageDriversViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;

        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private string licenseNumber = string.Empty;

        [ObservableProperty]
        private string phone = string.Empty;

        [ObservableProperty]
        private DateTime hiredDate = DateTime.Now;

        [ObservableProperty]
        private string nameError = string.Empty;

        [ObservableProperty]
        private string licenseNumberError = string.Empty;

        [ObservableProperty]
        private string phoneError = string.Empty;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private bool isLoading = false;

        [ObservableProperty]
        private List<Driver> drivers = new();

        [ObservableProperty]
        private string searchText = string.Empty;

        [ObservableProperty]
        private bool isAddDriverModalVisible = false;

        [ObservableProperty]
        private bool isEditModalVisible = false;

        [ObservableProperty]
        private bool isArchiveConfirmModalVisible = false;

        [ObservableProperty]
        private bool isSuccessModalVisible = false;

        [ObservableProperty]
        private string successModalMessage = string.Empty;

        [ObservableProperty]
        private Driver? selectedDriverForEdit;

        [ObservableProperty]
        private Driver? driverToArchive;

        [ObservableProperty]
        private string archiveConfirmMessageText = string.Empty;

        [ObservableProperty]
        private string editName = string.Empty;

        [ObservableProperty]
        private string editLicenseNumber = string.Empty;

        [ObservableProperty]
        private string editPhone = string.Empty;

        [ObservableProperty]
        private DateTime editHiredDate = DateTime.Now;

        [ObservableProperty]
        private string editSelectedStatus = "Active";

        [ObservableProperty]
        private string editNameError = string.Empty;

        [ObservableProperty]
        private string editLicenseNumberError = string.Empty;

        [ObservableProperty]
        private string editPhoneError = string.Empty;

        public List<string> Statuses { get; } = new() { "Active", "On Leave", "Archived" };

        public List<Driver> FilteredDrivers
        {
            get
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                    return Drivers;

                return Drivers.Where(d =>
                    d.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    d.DriverId.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    d.LicenseNumber.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    d.Phone.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }
        }

        public ManageDriversViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            Task.Run(async () => await LoadDrivers()); // Load drivers asynchronously
        }

        partial void OnSearchTextChanged(string value)
        {
            OnPropertyChanged(nameof(FilteredDrivers));
        }

        partial void OnDriversChanged(List<Driver> value)
        {
            OnPropertyChanged(nameof(FilteredDrivers));
        }

        [RelayCommand]
        private async Task CreateDriverAsync()
        {
            // Clear previous errors
            NameError = string.Empty;
            LicenseNumberError = string.Empty;
            PhoneError = string.Empty;
            ErrorMessage = string.Empty;

            // Validate fields
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(Name))
            {
                NameError = "Name is required";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(LicenseNumber))
            {
                LicenseNumberError = "License number is required";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(Phone))
            {
                PhoneError = "Phone number is required";
                isValid = false;
            }
            else if (!IsValidPhone(Phone))
            {
                PhoneError = "Please enter a valid phone number";
                isValid = false;
            }

            if (!isValid)
                return;

            try
            {
                IsLoading = true;

                var success = await _databaseService.CreateDriverAsync(Name, LicenseNumber, Phone, HiredDate);

                if (success)
                {
                    // Clear form
                    Name = string.Empty;
                    LicenseNumber = string.Empty;
                    Phone = string.Empty;
                    HiredDate = DateTime.Now;

                    // Reload drivers list
                    await LoadDrivers();

                    // Show success modal
                    SuccessModalMessage = "Driver added successfully!";
                    IsSuccessModalVisible = true;

                    // Auto-hide success modal after 3 seconds
                    await Task.Delay(3000);
                    IsSuccessModalVisible = false;
                    SuccessModalMessage = string.Empty;
                }
                else
                {
                    ErrorMessage = "Failed to create driver. License number may already exist.";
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
        public void EditDriverCommand(Driver driver)
        {
            if (driver == null) return;

            SelectedDriverForEdit = driver;
            EditName = driver.Name;
            EditLicenseNumber = driver.LicenseNumber;
            EditPhone = driver.Phone;
            EditHiredDate = driver.HiredDate;
            EditSelectedStatus = driver.Status;

            // Clear errors
            EditNameError = string.Empty;
            EditLicenseNumberError = string.Empty;
            EditPhoneError = string.Empty;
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
            SelectedDriverForEdit = null;
            EditName = string.Empty;
            EditLicenseNumber = string.Empty;
            EditPhone = string.Empty;
            EditHiredDate = DateTime.Now;
            EditSelectedStatus = "Active";
            EditNameError = string.Empty;
            EditLicenseNumberError = string.Empty;
            EditPhoneError = string.Empty;
        }

        [RelayCommand]
        private async Task SaveEditDriverAsync()
        {
            if (SelectedDriverForEdit == null) return;

            // Clear previous errors
            EditNameError = string.Empty;
            EditLicenseNumberError = string.Empty;
            EditPhoneError = string.Empty;
            ErrorMessage = string.Empty;

            // Validate fields
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(EditName))
            {
                EditNameError = "Name is required";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(EditLicenseNumber))
            {
                EditLicenseNumberError = "License number is required";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(EditPhone))
            {
                EditPhoneError = "Phone number is required";
                isValid = false;
            }
            else if (!IsValidPhone(EditPhone))
            {
                EditPhoneError = "Please enter a valid phone number";
                isValid = false;
            }

            // Check if license number is being changed and if it already exists
            if (EditLicenseNumber != SelectedDriverForEdit.LicenseNumber)
            {
                var existingDriver = Drivers.FirstOrDefault(d => d.LicenseNumber == EditLicenseNumber && d.Id != SelectedDriverForEdit.Id);
                if (existingDriver != null)
                {
                    EditLicenseNumberError = "This license number is already in use";
                    isValid = false;
                }
            }

            if (!isValid)
                return;

            try
            {
                IsLoading = true;

                // Update driver properties
                SelectedDriverForEdit.Name = EditName;
                SelectedDriverForEdit.LicenseNumber = EditLicenseNumber;
                SelectedDriverForEdit.Phone = EditPhone;
                SelectedDriverForEdit.HiredDate = EditHiredDate;
                SelectedDriverForEdit.Status = EditSelectedStatus;

                var success = await _databaseService.UpdateDriverAsync(SelectedDriverForEdit);

                if (success)
                {
                    await LoadDrivers();
                    CloseEditModal();

                    // Show success modal
                    SuccessModalMessage = "Driver updated successfully!";
                    IsSuccessModalVisible = true;

                    // Auto-hide success modal after 3 seconds
                    await Task.Delay(3000);
                    IsSuccessModalVisible = false;
                    SuccessModalMessage = string.Empty;
                }
                else
                {
                    ErrorMessage = "Failed to update driver";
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
        public void ShowArchiveConfirmModalCommand(Driver driver)
        {
            if (driver == null) return;

            DriverToArchive = driver;
            var action = driver.Status == "Active" ? "archive" : driver.Status == "On Leave" ? "archive" : "activate";
            ArchiveConfirmMessageText = $"Are you sure you want to {action} this driver?";
            
            // Ensure we're on the main thread
            MainThread.BeginInvokeOnMainThread(() =>
            {
                IsArchiveConfirmModalVisible = true;
            });
        }

        [RelayCommand]
        public async Task ConfirmArchiveAsync()
        {
            if (DriverToArchive == null) return;

            try
            {
                var newStatus = DriverToArchive.Status == "Active" || DriverToArchive.Status == "On Leave" ? "Archived" : "Active";
                var success = await _databaseService.UpdateDriverStatusAsync(DriverToArchive.Id, newStatus);
                if (success)
                {
                    IsArchiveConfirmModalVisible = false;
                    DriverToArchive = null;
                    
                    // Show success modal
                    SuccessModalMessage = $"Driver {(newStatus == "Archived" ? "archived" : "activated")} successfully";
                    IsSuccessModalVisible = true;
                    
                    await LoadDrivers();
                    
                    // Auto-hide success modal after 3 seconds
                    await Task.Delay(3000);
                    IsSuccessModalVisible = false;
                    SuccessModalMessage = string.Empty;
                }
                else
                {
                    ErrorMessage = "Failed to update driver status";
                    IsArchiveConfirmModalVisible = false;
                    DriverToArchive = null;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An error occurred: {ex.Message}";
                IsArchiveConfirmModalVisible = false;
                DriverToArchive = null;
            }
        }

        [RelayCommand]
        public void CancelArchive()
        {
            IsArchiveConfirmModalVisible = false;
            DriverToArchive = null;
        }

        private async Task LoadDrivers()
        {
            try
            {
                var allDrivers = await _databaseService.GetAllDriversAsync();
                
                // Ensure all drivers have DriverId
                foreach (var driver in allDrivers)
                {
                    if (string.IsNullOrEmpty(driver.DriverId))
                    {
                        // Generate Driver ID based on Id
                        driver.DriverId = $"DRV-{driver.Id:D3}";
                        // Update in database
                        await _databaseService.UpdateDriverAsync(driver);
                    }
                }
                
                // Update on main thread to ensure UI updates properly
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Drivers = allDrivers;
                });
            }
            catch
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Drivers = new List<Driver>();
                });
            }
        }

        private bool IsValidPhone(string phone)
        {
            // Simple phone validation - can be enhanced
            return !string.IsNullOrWhiteSpace(phone) && phone.Length >= 10;
        }

        [RelayCommand]
        public void ShowAddDriverModal()
        {
            // Clear form
            Name = string.Empty;
            LicenseNumber = string.Empty;
            Phone = string.Empty;
            HiredDate = DateTime.Now;
            NameError = string.Empty;
            LicenseNumberError = string.Empty;
            PhoneError = string.Empty;
            ErrorMessage = string.Empty;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                IsAddDriverModalVisible = true;
            });
        }

        [RelayCommand]
        public void CloseAddDriverModal()
        {
            IsAddDriverModalVisible = false;
            Name = string.Empty;
            LicenseNumber = string.Empty;
            Phone = string.Empty;
            HiredDate = DateTime.Now;
            NameError = string.Empty;
            LicenseNumberError = string.Empty;
            PhoneError = string.Empty;
        }
    }
}

