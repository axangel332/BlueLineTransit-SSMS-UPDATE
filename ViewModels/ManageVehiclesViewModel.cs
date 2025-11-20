using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BlueLineTransit_FinalProject.Services;
using BlueLineTransit_FinalProject.Models;
using Microsoft.Maui.ApplicationModel;

namespace BlueLineTransit_FinalProject.ViewModels
{
    public partial class ManageVehiclesViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;

        [ObservableProperty]
        private string plateNumber = string.Empty;

        [ObservableProperty]
        private string model = string.Empty;

        [ObservableProperty]
        private string selectedType = "Van";

        [ObservableProperty]
        private string capacity = string.Empty;

        [ObservableProperty]
        private DateTime lastMaintenance = DateTime.Now;

        [ObservableProperty]
        private string plateNumberError = string.Empty;

        [ObservableProperty]
        private string modelError = string.Empty;

        [ObservableProperty]
        private string capacityError = string.Empty;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private bool isLoading = false;

        [ObservableProperty]
        private List<Vehicle> vehicles = new();

        [ObservableProperty]
        private string searchText = string.Empty;

        [ObservableProperty]
        private bool isAddVehicleModalVisible = false;

        [ObservableProperty]
        private bool isEditModalVisible = false;

        [ObservableProperty]
        private bool isDeleteConfirmModalVisible = false;

        [ObservableProperty]
        private bool isSuccessModalVisible = false;

        [ObservableProperty]
        private string successModalMessage = string.Empty;

        [ObservableProperty]
        private Vehicle? selectedVehicleForEdit;

        [ObservableProperty]
        private Vehicle? vehicleToDelete;

        [ObservableProperty]
        private string deleteConfirmMessageText = string.Empty;

        [ObservableProperty]
        private string editPlateNumber = string.Empty;

        [ObservableProperty]
        private string editModel = string.Empty;

        [ObservableProperty]
        private string editSelectedType = "Van";

        [ObservableProperty]
        private string editCapacity = string.Empty;

        [ObservableProperty]
        private DateTime editLastMaintenance = DateTime.Now;

        [ObservableProperty]
        private string editSelectedStatus = "Active";

        [ObservableProperty]
        private string editPlateNumberError = string.Empty;

        [ObservableProperty]
        private string editModelError = string.Empty;

        [ObservableProperty]
        private string editCapacityError = string.Empty;

        public List<string> Types { get; } = new() { "Van", "Truck", "Car", "Motorcycle" };

        public List<string> Statuses { get; } = new() { "Active", "Maintenance", "Archived" };

        public List<Vehicle> FilteredVehicles
        {
            get
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                    return Vehicles;

                return Vehicles.Where(v =>
                    v.VehicleId.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    v.PlateNumber.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    v.Model.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    v.Type.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }
        }

        public ManageVehiclesViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            Task.Run(async () => await LoadVehicles()); // Load vehicles asynchronously
        }

        partial void OnSearchTextChanged(string value)
        {
            OnPropertyChanged(nameof(FilteredVehicles));
        }

        partial void OnVehiclesChanged(List<Vehicle> value)
        {
            OnPropertyChanged(nameof(FilteredVehicles));
        }

        [RelayCommand]
        private async Task CreateVehicleAsync()
        {
            // Clear previous errors
            PlateNumberError = string.Empty;
            ModelError = string.Empty;
            CapacityError = string.Empty;
            ErrorMessage = string.Empty;

            // Validate fields
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(PlateNumber))
            {
                PlateNumberError = "Plate number is required";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(Model))
            {
                ModelError = "Model is required";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(Capacity))
            {
                CapacityError = "Capacity is required";
                isValid = false;
            }
            else if (!int.TryParse(Capacity, out int capacityValue) || capacityValue <= 0)
            {
                CapacityError = "Please enter a valid capacity (positive number)";
                isValid = false;
            }

            if (!isValid)
                return;

            try
            {
                IsLoading = true;

                var success = await _databaseService.CreateVehicleAsync(
                    PlateNumber, 
                    Model, 
                    SelectedType, 
                    int.Parse(Capacity), 
                    LastMaintenance);

                if (success)
                {
                    // Clear form
                    PlateNumber = string.Empty;
                    Model = string.Empty;
                    SelectedType = "Van";
                    Capacity = string.Empty;
                    LastMaintenance = DateTime.Now;

                    // Reload vehicles list
                    await LoadVehicles();

                    // Show success modal
                    SuccessModalMessage = "Vehicle added successfully!";
                    IsSuccessModalVisible = true;

                    // Auto-hide success modal after 3 seconds
                    await Task.Delay(3000);
                    IsSuccessModalVisible = false;
                    SuccessModalMessage = string.Empty;
                }
                else
                {
                    ErrorMessage = "Failed to create vehicle. Plate number may already exist.";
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
        public void EditVehicleCommand(Vehicle vehicle)
        {
            if (vehicle == null) return;

            SelectedVehicleForEdit = vehicle;
            EditPlateNumber = vehicle.PlateNumber;
            EditModel = vehicle.Model;
            EditSelectedType = vehicle.Type;
            EditCapacity = vehicle.Capacity.ToString();
            EditLastMaintenance = vehicle.LastMaintenance;
            EditSelectedStatus = vehicle.Status;

            // Clear errors
            EditPlateNumberError = string.Empty;
            EditModelError = string.Empty;
            EditCapacityError = string.Empty;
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
            SelectedVehicleForEdit = null;
            EditPlateNumber = string.Empty;
            EditModel = string.Empty;
            EditSelectedType = "Van";
            EditCapacity = string.Empty;
            EditLastMaintenance = DateTime.Now;
            EditSelectedStatus = "Active";
            EditPlateNumberError = string.Empty;
            EditModelError = string.Empty;
            EditCapacityError = string.Empty;
        }

        [RelayCommand]
        private async Task SaveEditVehicleAsync()
        {
            if (SelectedVehicleForEdit == null) return;

            // Clear previous errors
            EditPlateNumberError = string.Empty;
            EditModelError = string.Empty;
            EditCapacityError = string.Empty;
            ErrorMessage = string.Empty;

            // Validate fields
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(EditPlateNumber))
            {
                EditPlateNumberError = "Plate number is required";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(EditModel))
            {
                EditModelError = "Model is required";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(EditCapacity))
            {
                EditCapacityError = "Capacity is required";
                isValid = false;
            }
            else if (!int.TryParse(EditCapacity, out int capacityValue) || capacityValue <= 0)
            {
                EditCapacityError = "Please enter a valid capacity (positive number)";
                isValid = false;
            }

            // Check if plate number is being changed and if it already exists
            if (EditPlateNumber != SelectedVehicleForEdit.PlateNumber)
            {
                var existingVehicle = Vehicles.FirstOrDefault(v => v.PlateNumber == EditPlateNumber && v.Id != SelectedVehicleForEdit.Id);
                if (existingVehicle != null)
                {
                    EditPlateNumberError = "This plate number is already in use";
                    isValid = false;
                }
            }

            if (!isValid)
                return;

            try
            {
                IsLoading = true;

                // Update vehicle properties
                SelectedVehicleForEdit.PlateNumber = EditPlateNumber;
                SelectedVehicleForEdit.Model = EditModel;
                SelectedVehicleForEdit.Type = EditSelectedType;
                SelectedVehicleForEdit.Capacity = int.Parse(EditCapacity);
                SelectedVehicleForEdit.LastMaintenance = EditLastMaintenance;
                SelectedVehicleForEdit.Status = EditSelectedStatus;

                var success = await _databaseService.UpdateVehicleAsync(SelectedVehicleForEdit);

                if (success)
                {
                    await LoadVehicles();
                    CloseEditModal();

                    // Show success modal
                    SuccessModalMessage = "Vehicle updated successfully!";
                    IsSuccessModalVisible = true;

                    // Auto-hide success modal after 3 seconds
                    await Task.Delay(3000);
                    IsSuccessModalVisible = false;
                    SuccessModalMessage = string.Empty;
                }
                else
                {
                    ErrorMessage = "Failed to update vehicle";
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
        public void ShowDeleteConfirmModalCommand(Vehicle vehicle)
        {
            if (vehicle == null) return;

            VehicleToDelete = vehicle;
            DeleteConfirmMessageText = $"Are you sure you want to delete vehicle {vehicle.VehicleId} ({vehicle.PlateNumber})? This action cannot be undone.";
            
            // Ensure we're on the main thread
            MainThread.BeginInvokeOnMainThread(() =>
            {
                IsDeleteConfirmModalVisible = true;
            });
        }

        [RelayCommand]
        public async Task ConfirmDeleteAsync()
        {
            if (VehicleToDelete == null) return;

            try
            {
                var success = await _databaseService.DeleteVehicleAsync(VehicleToDelete.Id);
                if (success)
                {
                    IsDeleteConfirmModalVisible = false;
                    VehicleToDelete = null;
                    
                    // Show success modal
                    SuccessModalMessage = "Vehicle deleted successfully";
                    IsSuccessModalVisible = true;
                    
                    await LoadVehicles();
                    
                    // Auto-hide success modal after 3 seconds
                    await Task.Delay(3000);
                    IsSuccessModalVisible = false;
                    SuccessModalMessage = string.Empty;
                }
                else
                {
                    ErrorMessage = "Failed to delete vehicle";
                    IsDeleteConfirmModalVisible = false;
                    VehicleToDelete = null;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An error occurred: {ex.Message}";
                IsDeleteConfirmModalVisible = false;
                VehicleToDelete = null;
            }
        }

        [RelayCommand]
        public void CancelDelete()
        {
            IsDeleteConfirmModalVisible = false;
            VehicleToDelete = null;
        }

        [RelayCommand]
        public void ShowAddVehicleModal()
        {
            // Clear form
            PlateNumber = string.Empty;
            Model = string.Empty;
            SelectedType = "Van";
            Capacity = string.Empty;
            LastMaintenance = DateTime.Now;
            PlateNumberError = string.Empty;
            ModelError = string.Empty;
            CapacityError = string.Empty;
            ErrorMessage = string.Empty;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                IsAddVehicleModalVisible = true;
            });
        }

        [RelayCommand]
        public void CloseAddVehicleModal()
        {
            IsAddVehicleModalVisible = false;
            PlateNumber = string.Empty;
            Model = string.Empty;
            SelectedType = "Van";
            Capacity = string.Empty;
            LastMaintenance = DateTime.Now;
            PlateNumberError = string.Empty;
            ModelError = string.Empty;
            CapacityError = string.Empty;
        }

        private async Task LoadVehicles()
        {
            try
            {
                var allVehicles = await _databaseService.GetAllVehiclesAsync();
                
                // Ensure all vehicles have VehicleId
                foreach (var vehicle in allVehicles)
                {
                    if (string.IsNullOrEmpty(vehicle.VehicleId))
                    {
                        // Generate Vehicle ID based on Id
                        vehicle.VehicleId = $"VH-{vehicle.Id:D3}";
                        // Update in database
                        await _databaseService.UpdateVehicleAsync(vehicle);
                    }
                }
                
                // Update on main thread to ensure UI updates properly
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Vehicles = allVehicles;
                });
            }
            catch
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Vehicles = new List<Vehicle>();
                });
            }
        }
    }
}

