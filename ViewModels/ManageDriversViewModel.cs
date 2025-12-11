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
        private string editSelectedStatus = "available";

        [ObservableProperty]
        private string editNameError = string.Empty;

        [ObservableProperty]
        private string editLicenseNumberError = string.Empty;

        [ObservableProperty]
        private string editPhoneError = string.Empty;

        public List<string> Statuses { get; } = new() { "available", "on leave", "archived" };

        public List<Driver> FilteredDrivers
        {
            get
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                    return Drivers;

                return Drivers.Where(d =>
                    d.FullName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    d.LicenseNumber.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    d.ContactNumber.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    d.Address.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }
        }

        public ManageDriversViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            Console.WriteLine("ManageDriversViewModel constructor called");

            // Load drivers asynchronously
            Task.Run(async () =>
            {
                try
                {
                    Console.WriteLine("Starting to load drivers...");
                    await LoadDrivers();
                    Console.WriteLine($"Drivers loaded: {Drivers?.Count ?? 0}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading drivers: {ex.Message}");
                }
            });
        }

        partial void OnSearchTextChanged(string value)
        {
            Console.WriteLine($"Search text changed to: {value}");
            OnPropertyChanged(nameof(FilteredDrivers));
        }

        partial void OnDriversChanged(List<Driver> value)
        {
            Console.WriteLine($"Drivers list updated with {value?.Count ?? 0} items");
            OnPropertyChanged(nameof(FilteredDrivers));
        }

        [RelayCommand]
        private async Task CreateDriverAsync()
        {
            Console.WriteLine("CreateDriverAsync called");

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
                Console.WriteLine($"Creating driver: {Name}, {LicenseNumber}, {Phone}, {HiredDate}");

                var success = await _databaseService.CreateDriverAsync(Name, LicenseNumber, Phone, HiredDate);

                if (success)
                {
                    Console.WriteLine("Driver created successfully");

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

                    // Close the modal
                    CloseAddDriverModal();
                }
                else
                {
                    ErrorMessage = "Failed to create driver. License number may already exist.";
                    Console.WriteLine("Failed to create driver");
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An error occurred: {ex.Message}";
                Console.WriteLine($"CreateDriverAsync error: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        public void EditDriverCommand(Driver driver)
        {
            Console.WriteLine($"EditDriverCommand called for driver: {driver?.FullName}");

            if (driver == null) return;

            SelectedDriverForEdit = driver;
            EditName = driver.FullName;
            EditLicenseNumber = driver.LicenseNumber;
            EditPhone = driver.ContactNumber;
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
            Console.WriteLine("CloseEditModal called");
            IsEditModalVisible = false;
            SelectedDriverForEdit = null;
            EditName = string.Empty;
            EditLicenseNumber = string.Empty;
            EditPhone = string.Empty;
            EditHiredDate = DateTime.Now;
            EditSelectedStatus = "available";
            EditNameError = string.Empty;
            EditLicenseNumberError = string.Empty;
            EditPhoneError = string.Empty;
        }

        [RelayCommand]
        private async Task SaveEditDriverAsync()
        {
            Console.WriteLine("SaveEditDriverAsync called");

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
                var existingDriver = Drivers.FirstOrDefault(d => d.LicenseNumber == EditLicenseNumber && d.DriverId != SelectedDriverForEdit.DriverId);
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
                SelectedDriverForEdit.FullName = EditName;
                SelectedDriverForEdit.LicenseNumber = EditLicenseNumber;
                SelectedDriverForEdit.ContactNumber = EditPhone;
                SelectedDriverForEdit.HiredDate = EditHiredDate;
                SelectedDriverForEdit.Status = EditSelectedStatus;

                var success = await _databaseService.UpdateDriverAsync(SelectedDriverForEdit);

                if (success)
                {
                    Console.WriteLine("Driver updated successfully");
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
                    Console.WriteLine("Failed to update driver");
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An error occurred: {ex.Message}";
                Console.WriteLine($"SaveEditDriverAsync error: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        public void ShowArchiveConfirmModalCommand(Driver driver)
        {
            Console.WriteLine($"ShowArchiveConfirmModalCommand called for driver: {driver?.FullName}");

            if (driver == null) return;

            DriverToArchive = driver;
            var action = driver.Status == "available" ? "archive" : driver.Status == "on leave" ? "archive" : "activate";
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
            Console.WriteLine($"ConfirmArchiveAsync called for driver: {DriverToArchive?.FullName}");

            if (DriverToArchive == null) return;

            try
            {
                var newStatus = DriverToArchive.Status == "available" || DriverToArchive.Status == "on leave" ? "archived" : "available";
                Console.WriteLine($"Updating driver status to: {newStatus}");

                var success = await _databaseService.UpdateDriverStatusAsync(DriverToArchive.DriverId, newStatus);
                if (success)
                {
                    Console.WriteLine("Driver status updated successfully");
                    IsArchiveConfirmModalVisible = false;
                    DriverToArchive = null;

                    // Show success modal
                    SuccessModalMessage = $"Driver {(newStatus == "archived" ? "archived" : "activated")} successfully";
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
                    Console.WriteLine("Failed to update driver status");
                    IsArchiveConfirmModalVisible = false;
                    DriverToArchive = null;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An error occurred: {ex.Message}";
                Console.WriteLine($"ConfirmArchiveAsync error: {ex.Message}");
                IsArchiveConfirmModalVisible = false;
                DriverToArchive = null;
            }
        }

        [RelayCommand]
        public void CancelArchive()
        {
            Console.WriteLine("CancelArchive called");
            IsArchiveConfirmModalVisible = false;
            DriverToArchive = null;
        }

        private async Task LoadDrivers()
        {
            try
            {
                Console.WriteLine("LoadDrivers started");
                var allDrivers = await _databaseService.GetAllDriversAsync();
                Console.WriteLine($"Fetched {allDrivers?.Count ?? 0} drivers from database");

                if (allDrivers != null && allDrivers.Any())
                {
                    foreach (var driver in allDrivers)
                    {
                        Console.WriteLine($"Driver: ID={driver.DriverId}, Name={driver.FullName}, License={driver.LicenseNumber}");
                    }
                }

                // Update on main thread to ensure UI updates properly
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Drivers = allDrivers ?? new List<Driver>();
                    Console.WriteLine($"ViewModel Drivers property set to {Drivers.Count} items");
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in LoadDrivers: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");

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
            Console.WriteLine("ShowAddDriverModal called");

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
            Console.WriteLine("CloseAddDriverModal called");
            IsAddDriverModalVisible = false;
            Name = string.Empty;
            LicenseNumber = string.Empty;
            Phone = string.Empty;
            HiredDate = DateTime.Now;
            NameError = string.Empty;
            LicenseNumberError = string.Empty;
            PhoneError = string.Empty;
        }

        // Add a refresh command for debugging
        [RelayCommand]
        public async Task RefreshDriversAsync()
        {
            Console.WriteLine("RefreshDriversAsync called");
            await LoadDrivers();
        }
    }
}