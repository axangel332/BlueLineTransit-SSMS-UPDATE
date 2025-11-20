using BlueLineTransit_FinalProject.Models;
using BlueLineTransit_FinalProject.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.ApplicationModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BlueLineTransit_FinalProject.ViewModels
{
    public partial class ManageTransactionsViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;

        public IReadOnlyList<string> BranchOptions { get; } = new List<string>
        {
            "Buhangin Branch",
            "Matina Branch",
            "Toril Branch",
            "Roxas Branch",
            "Calinan Branch"
        };

        public IReadOnlyList<string> ServiceTypeOptions { get; } = new List<string>
        {
            "Pick Up",
            "Deliver"
        };

        [ObservableProperty]
        private List<Order> orders = new();

        [ObservableProperty]
        private List<Client> availableClients = new();

        [ObservableProperty]
        private Client? selectedClient;

        [ObservableProperty]
        private string activeSearchText = string.Empty;

        [ObservableProperty]
        private string recentSearchText = string.Empty;

        [ObservableProperty]
        private bool isCreateOrderModalVisible;

        [ObservableProperty]
        private bool isEditOrderModalVisible;

        [ObservableProperty]
        private bool isViewOrderModalVisible;

        [ObservableProperty]
        private Order? selectedOrderForEdit;

        [ObservableProperty]
        private Order? selectedOrderForView;

        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private string toastMessage = string.Empty;

        [ObservableProperty]
        private bool isToastVisible;

        // Create form fields
        [ObservableProperty]
        private string createClientName = string.Empty;

        [ObservableProperty]
        private string createClientPhone = string.Empty;

        [ObservableProperty]
        private string createServiceType = "Pick Up";

        [ObservableProperty]
        private string createPickupAddress = string.Empty;

        [ObservableProperty]
        private string createDropoffBranch = "Main Hub - Manhattan";

        [ObservableProperty]
        private string createCargoDescription = string.Empty;

        [ObservableProperty]
        private string createCargoWeightText = string.Empty;

        [ObservableProperty]
        private DateTime createScheduledDate = DateTime.Today.AddDays(1);

        [ObservableProperty]
        private string createAdditionalNotes = string.Empty;

        [ObservableProperty]
        private decimal createCalculatedAmount = 0m;

        [ObservableProperty]
        private string createClientNameError = string.Empty;

        [ObservableProperty]
        private string createClientPhoneError = string.Empty;

        [ObservableProperty]
        private string createPickupAddressError = string.Empty;

        [ObservableProperty]
        private string createCargoDescriptionError = string.Empty;

        [ObservableProperty]
        private string createCargoWeightError = string.Empty;

        [ObservableProperty]
        private string createScheduledDateError = string.Empty;

        [ObservableProperty]
        private string createGeneralError = string.Empty;

        // Edit form fields
        [ObservableProperty]
        private string editClientName = string.Empty;

        [ObservableProperty]
        private string editClientPhone = string.Empty;

        [ObservableProperty]
        private string editServiceType = "Pick Up";

        [ObservableProperty]
        private string editPickupAddress = string.Empty;

        [ObservableProperty]
        private string editDropoffBranch = "Main Hub - Manhattan";

        [ObservableProperty]
        private string editCargoDescription = string.Empty;

        [ObservableProperty]
        private string editCargoWeightText = string.Empty;

        [ObservableProperty]
        private DateTime editScheduledDate = DateTime.Today;

        [ObservableProperty]
        private string editAdditionalNotes = string.Empty;

        [ObservableProperty]
        private decimal editCalculatedAmount = 0m;

        [ObservableProperty]
        private string editClientNameError = string.Empty;

        [ObservableProperty]
        private string editClientPhoneError = string.Empty;

        [ObservableProperty]
        private string editPickupAddressError = string.Empty;

        [ObservableProperty]
        private string editCargoDescriptionError = string.Empty;

        [ObservableProperty]
        private string editCargoWeightError = string.Empty;

        [ObservableProperty]
        private string editScheduledDateError = string.Empty;

        [ObservableProperty]
        private string editGeneralError = string.Empty;

        public List<Order> FilteredActiveOrders =>
            Orders.Where(o => o.Status == "Pending" || o.Status == "In Transit")
                  .Where(o => MatchesSearch(o, ActiveSearchText))
                  .ToList();

        public List<Order> FilteredRecentOrders =>
            Orders.Where(o => o.Status == "Delivered")
                  .Where(o => MatchesSearch(o, RecentSearchText))
                  .ToList();

        public ManageTransactionsViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            Task.Run(async () => await InitializeAsync());
        }

        private async Task InitializeAsync()
        {
            await LoadClientsAsync();
            await LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                IsBusy = true;
                var allOrders = await _databaseService.GetAllOrdersAsync();

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Orders = allOrders;
                    OnPropertyChanged(nameof(FilteredActiveOrders));
                    OnPropertyChanged(nameof(FilteredRecentOrders));
                });
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LoadClientsAsync()
        {
            var clients = await _databaseService.GetAllClientsAsync();
            MainThread.BeginInvokeOnMainThread(() =>
            {
                AvailableClients = clients;
            });
        }

        private bool MatchesSearch(Order order, string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return true;

            return order.OrderId.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                   order.ClientName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                   order.ClientPhone.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                   order.PickupAddress.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                   order.DropoffBranch.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                   order.Status.Contains(searchText, StringComparison.OrdinalIgnoreCase);
        }

        partial void OnOrdersChanged(List<Order> value)
        {
            OnPropertyChanged(nameof(FilteredActiveOrders));
            OnPropertyChanged(nameof(FilteredRecentOrders));
        }

        partial void OnActiveSearchTextChanged(string value)
        {
            OnPropertyChanged(nameof(FilteredActiveOrders));
        }

        partial void OnRecentSearchTextChanged(string value)
        {
            OnPropertyChanged(nameof(FilteredRecentOrders));
        }

        partial void OnSelectedClientChanged(Client? value)
        {
            if (value == null) return;

            CreateClientName = value.FullName;
            CreateClientPhone = value.ContactNumber;

            if (string.IsNullOrWhiteSpace(CreatePickupAddress))
            {
                CreatePickupAddress = value.Address;
            }
        }

        partial void OnCreateCargoWeightTextChanged(string value)
        {
            RecalculateCreateAmount();
        }

        partial void OnCreateServiceTypeChanged(string value)
        {
            RecalculateCreateAmount();
        }

        partial void OnEditCargoWeightTextChanged(string value)
        {
            RecalculateEditAmount();
        }

        partial void OnEditServiceTypeChanged(string value)
        {
            RecalculateEditAmount();
        }

        private void RecalculateCreateAmount()
        {
            if (double.TryParse(CreateCargoWeightText, out var weight) && weight >= 0)
            {
                CreateCalculatedAmount = CalculateAmount(weight, CreateServiceType);
            }
            else
            {
                CreateCalculatedAmount = 0m;
            }
        }

        private void RecalculateEditAmount()
        {
            if (double.TryParse(EditCargoWeightText, out var weight) && weight >= 0)
            {
                EditCalculatedAmount = CalculateAmount(weight, EditServiceType);
            }
            else
            {
                EditCalculatedAmount = 0m;
            }
        }

        private decimal CalculateAmount(double weight, string serviceType)
        {
            const decimal baseRate = 120m;
            const decimal perKgRate = 35m;
            const decimal deliveryPremium = 60m;

            var amount = baseRate + (decimal)weight * perKgRate;
            if (serviceType == "Deliver")
            {
                amount += deliveryPremium;
            }

            // Add 12% VAT
            amount += amount * 0.12m;
            return Math.Round(amount, 2);
        }

        [RelayCommand]
        private void ShowCreateOrderModal()
        {
            ResetCreateForm();
            MainThread.BeginInvokeOnMainThread(() =>
            {
                IsCreateOrderModalVisible = true;
            });
        }

        [RelayCommand]
        private void CloseCreateOrderModal()
        {
            IsCreateOrderModalVisible = false;
            SelectedClient = null;
        }

        [RelayCommand]
        private async Task CreateOrderAsync()
        {
            ClearCreateErrors();

            if (!ValidateCreateForm(out var weight))
            {
                return;
            }

            var order = new Order
            {
                ClientName = CreateClientName.Trim(),
                ClientPhone = CreateClientPhone.Trim(),
                ServiceType = CreateServiceType,
                PickupAddress = CreatePickupAddress.Trim(),
                DropoffBranch = CreateDropoffBranch,
                CargoDescription = CreateCargoDescription.Trim(),
                CargoWeight = weight,
                ScheduledDate = CreateScheduledDate,
                RequestDate = DateTime.UtcNow,
                AdditionalNotes = CreateAdditionalNotes?.Trim() ?? string.Empty,
                Amount = CreateCalculatedAmount,
                Status = "Pending"
            };

            if (CreateServiceType == "Pick Up")
            {
                order.Origin = order.PickupAddress;
                order.Destination = order.DropoffBranch;
            }
            else
            {
                order.Origin = order.DropoffBranch;
                order.Destination = order.PickupAddress;
            }

            var success = await _databaseService.CreateOrderAsync(order);

            if (success)
            {
                await LoadOrdersAsync();
                CloseCreateOrderModal();
                ShowToast("Order created successfully");
            }
            else
            {
                CreateGeneralError = "Unable to save order right now.";
            }
        }

        [RelayCommand]
        private void ShowEditOrderModal(Order order)
        {
            SelectedOrderForEdit = order;
            EditClientName = order.ClientName;
            EditClientPhone = order.ClientPhone;
            EditServiceType = order.ServiceType;
            EditPickupAddress = order.PickupAddress;
            EditDropoffBranch = order.DropoffBranch;
            EditCargoDescription = order.CargoDescription;
            EditCargoWeightText = order.CargoWeight.ToString();
            EditScheduledDate = order.ScheduledDate;
            EditAdditionalNotes = order.AdditionalNotes;
            EditCalculatedAmount = order.Amount;

            ClearEditErrors();

            MainThread.BeginInvokeOnMainThread(() =>
            {
                IsEditOrderModalVisible = true;
            });
        }

        [RelayCommand]
        private void CloseEditOrderModal()
        {
            IsEditOrderModalVisible = false;
            SelectedOrderForEdit = null;
        }

        [RelayCommand]
        private async Task UpdateOrderAsync()
        {
            if (SelectedOrderForEdit == null) return;

            ClearEditErrors();

            if (!ValidateEditForm(out var weight))
            {
                return;
            }

            SelectedOrderForEdit.ClientName = EditClientName.Trim();
            SelectedOrderForEdit.ClientPhone = EditClientPhone.Trim();
            SelectedOrderForEdit.ServiceType = EditServiceType;
            SelectedOrderForEdit.PickupAddress = EditPickupAddress.Trim();
            SelectedOrderForEdit.DropoffBranch = EditDropoffBranch;
            SelectedOrderForEdit.CargoDescription = EditCargoDescription.Trim();
            SelectedOrderForEdit.CargoWeight = weight;
            SelectedOrderForEdit.ScheduledDate = EditScheduledDate;
            SelectedOrderForEdit.AdditionalNotes = EditAdditionalNotes?.Trim() ?? string.Empty;
            SelectedOrderForEdit.Amount = EditCalculatedAmount;

            if (EditServiceType == "Pick Up")
            {
                SelectedOrderForEdit.Origin = SelectedOrderForEdit.PickupAddress;
                SelectedOrderForEdit.Destination = SelectedOrderForEdit.DropoffBranch;
            }
            else
            {
                SelectedOrderForEdit.Origin = SelectedOrderForEdit.DropoffBranch;
                SelectedOrderForEdit.Destination = SelectedOrderForEdit.PickupAddress;
            }

            var success = await _databaseService.UpdateOrderAsync(SelectedOrderForEdit);

            if (success)
            {
                await LoadOrdersAsync();
                CloseEditOrderModal();
                ShowToast("Order updated successfully");
            }
            else
            {
                EditGeneralError = "Unable to update order.";
            }
        }

        [RelayCommand]
        private void ShowOrderDetails(Order order)
        {
            SelectedOrderForView = order;
            MainThread.BeginInvokeOnMainThread(() =>
            {
                IsViewOrderModalVisible = true;
            });
        }

        [RelayCommand]
        private void CloseViewModal()
        {
            IsViewOrderModalVisible = false;
            SelectedOrderForView = null;
        }

        [RelayCommand]
        private void SetCreateServiceType(string serviceType)
        {
            CreateServiceType = serviceType;
        }

        [RelayCommand]
        private void SetEditServiceType(string serviceType)
        {
            EditServiceType = serviceType;
        }

        private bool ValidateCreateForm(out double weight)
        {
            var isValid = true;
            weight = 0;

            if (string.IsNullOrWhiteSpace(CreateClientName))
            {
                CreateClientNameError = "Client name is required.";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(CreateClientPhone))
            {
                CreateClientPhoneError = "Client phone is required.";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(CreatePickupAddress))
            {
                CreatePickupAddressError = "Pickup address is required.";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(CreateCargoDescription))
            {
                CreateCargoDescriptionError = "Cargo description is required.";
                isValid = false;
            }

            if (!double.TryParse(CreateCargoWeightText, out weight) || weight <= 0)
            {
                CreateCargoWeightError = "Enter a valid cargo weight.";
                isValid = false;
            }

            if (CreateScheduledDate.Date < DateTime.Today)
            {
                CreateScheduledDateError = "Scheduled date cannot be in the past.";
                isValid = false;
            }

            return isValid;
        }

        private bool ValidateEditForm(out double weight)
        {
            var isValid = true;
            weight = 0;

            if (string.IsNullOrWhiteSpace(EditClientName))
            {
                EditClientNameError = "Client name is required.";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(EditClientPhone))
            {
                EditClientPhoneError = "Client phone is required.";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(EditPickupAddress))
            {
                EditPickupAddressError = "Pickup address is required.";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(EditCargoDescription))
            {
                EditCargoDescriptionError = "Cargo description is required.";
                isValid = false;
            }

            if (!double.TryParse(EditCargoWeightText, out weight) || weight <= 0)
            {
                EditCargoWeightError = "Enter a valid cargo weight.";
                isValid = false;
            }

            if (EditScheduledDate.Date < DateTime.Today.AddDays(-1))
            {
                EditScheduledDateError = "Scheduled date should be current or future.";
                isValid = false;
            }

            return isValid;
        }

        private void ResetCreateForm()
        {
            SelectedClient = null;
            CreateClientName = string.Empty;
            CreateClientPhone = string.Empty;
            CreateServiceType = "Pick Up";
            CreatePickupAddress = string.Empty;
            CreateDropoffBranch = BranchOptions.First();
            CreateCargoDescription = string.Empty;
            CreateCargoWeightText = string.Empty;
            CreateScheduledDate = DateTime.Today.AddDays(1);
            CreateAdditionalNotes = string.Empty;
            CreateCalculatedAmount = 0m;
            ClearCreateErrors();
        }

        private void ClearCreateErrors()
        {
            CreateClientNameError = string.Empty;
            CreateClientPhoneError = string.Empty;
            CreatePickupAddressError = string.Empty;
            CreateCargoDescriptionError = string.Empty;
            CreateCargoWeightError = string.Empty;
            CreateScheduledDateError = string.Empty;
            CreateGeneralError = string.Empty;
        }

        private void ClearEditErrors()
        {
            EditClientNameError = string.Empty;
            EditClientPhoneError = string.Empty;
            EditPickupAddressError = string.Empty;
            EditCargoDescriptionError = string.Empty;
            EditCargoWeightError = string.Empty;
            EditScheduledDateError = string.Empty;
            EditGeneralError = string.Empty;
        }

        private void ShowToast(string message)
        {
            ToastMessage = message;
            IsToastVisible = true;

            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await Task.Delay(2500);
                IsToastVisible = false;
                ToastMessage = string.Empty;
            });
        }
    }
}

