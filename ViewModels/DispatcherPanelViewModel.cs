using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using BlueLineTransit_FinalProject.Models;
using BlueLineTransit_FinalProject.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Graphics;

namespace BlueLineTransit_FinalProject.ViewModels
{
    public partial class DispatcherPanelViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;
        private readonly List<DispatchOrderDisplay> _allOrders = new();

        public ObservableCollection<DispatchOrderDisplay> VisibleOrders { get; } = new();
        public ObservableCollection<string> AvailableDrivers { get; } = new();
        public ObservableCollection<string> AvailableVehicles { get; } = new();
        public ObservableCollection<string> AvailableRoutes { get; } = new();

        [ObservableProperty]
        private string searchQuery = string.Empty;

        [ObservableProperty]
        private string selectedOrdersTab = "Active";

        [ObservableProperty]
        private int pendingOrdersCount;

        [ObservableProperty]
        private int inTransitOrdersCount;

        [ObservableProperty]
        private int completedTodayCount;

        [ObservableProperty]
        private int pendingCancellationCount;

        [ObservableProperty]
        private bool isLoadingOrders;

        [ObservableProperty]
        private string emptyStateMessage = "No orders available.";

        [ObservableProperty]
        private string? selectedDriver;

        [ObservableProperty]
        private string? selectedVehicle;

        [ObservableProperty]
        private string? selectedRoute;

        [ObservableProperty]
        private bool isDispatchModalVisible;

        [ObservableProperty]
        private DispatchOrderDisplay? selectedDispatchOrder;

        [ObservableProperty]
        private bool isOrderDetailsModalVisible;

        [ObservableProperty]
        private DispatchOrderDisplay? selectedOrderDetails;

        [ObservableProperty]
        private bool isOrderReceiptModalVisible;

        [ObservableProperty]
        private DispatchOrderDisplay? selectedOrderReceipt;

        [ObservableProperty]
        private bool isCancellationModalVisible;

        [ObservableProperty]
        private DispatchOrderDisplay? selectedCancellationOrder;

        [ObservableProperty]
        private string cancellationReason = string.Empty;

        [ObservableProperty]
        private bool isApprovalModalVisible;

        [ObservableProperty]
        private DispatchOrderDisplay? selectedApprovalOrder;

        // Commands
        public IRelayCommand<DispatchOrderDisplay> OpenDispatchModalCommand { get; }
        public IRelayCommand<DispatchOrderDisplay> MarkCompleteCommand { get; }
        public IRelayCommand<DispatchOrderDisplay> OpenOrderDetailsCommand { get; }
        public IRelayCommand<DispatchOrderDisplay> RequestCancellationCommand { get; }
        public IRelayCommand<DispatchOrderDisplay> ApproveCancellationCommand { get; }
        public IRelayCommand<DispatchOrderDisplay> RejectCancellationCommand { get; }
        public IRelayCommand LoadDispatchDataCommand { get; }
        public IRelayCommand RefreshDataCommand { get; }
        public IRelayCommand SubmitCancellationCommand { get; }
        public IRelayCommand CancelCancellationRequestCommand { get; }
        public IRelayCommand CloseCancellationModalCommand { get; }
        public IRelayCommand CloseApprovalModalCommand { get; }


        public string OrdersSectionTitle => SelectedOrdersTab switch
        {
            "Completed" => "Completed Deliveries",
            "PendingCancellation" => "Pending Cancellation",
            "ApprovedCancellation" => "Approved Cancellations",
            _ => "Active Orders"
        };

        public string OrdersSectionDescription => SelectedOrdersTab switch
        {
            "Completed" => "Orders successfully delivered",
            "PendingCancellation" => "Awaiting approval for cancellation requests",
            "ApprovedCancellation" => "Orders with approved cancellation requests",
            _ => "Orders pending dispatch or in transit"
        };

        public bool HasPendingCancellation => PendingCancellationCount > 0;

        public bool IsDispatchActionEnabled
        {
            get
            {
                return SelectedDispatchOrder != null &&
                       !string.IsNullOrWhiteSpace(SelectedDriver) &&
                       !string.IsNullOrWhiteSpace(SelectedVehicle) &&
                       !string.IsNullOrWhiteSpace(SelectedRoute);
            }
        }

        public bool ShowViewButton => SelectedOrdersTab != "Active";

        public DispatcherPanelViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;

            // Initialize commands
            OpenDispatchModalCommand = new RelayCommand<DispatchOrderDisplay>(OpenDispatchModal);
            MarkCompleteCommand = new RelayCommand<DispatchOrderDisplay>(async (order) => await MarkOrderAsComplete(order));
            OpenOrderDetailsCommand = new RelayCommand<DispatchOrderDisplay>(OpenOrderDetailsModal);
            RequestCancellationCommand = new RelayCommand<DispatchOrderDisplay>(OpenCancellationModal);
            ApproveCancellationCommand = new RelayCommand<DispatchOrderDisplay>(async (order) => await ApproveCancellation(order));
            RejectCancellationCommand = new RelayCommand<DispatchOrderDisplay>(async (order) => await RejectCancellation(order));
            LoadDispatchDataCommand = new RelayCommand(async () => await LoadDispatchDataAsync());
            RefreshDataCommand = new RelayCommand(async () => await RefreshDataAsync());
            SubmitCancellationCommand = new RelayCommand(async () => await SubmitCancellationRequest());
            CancelCancellationRequestCommand = new RelayCommand(CancelCancellationRequest);
            CloseCancellationModalCommand = new RelayCommand(CloseCancellationModal);
            CloseApprovalModalCommand = new RelayCommand(CloseApprovalModal);
            // REMOVED DUPLICATE: OpenOrderDetailsCommand = new RelayCommand<DispatchOrderDisplay>(OpenOrderDetailsModal);

            // Initialize routes
            InitializeRoutes();

            _ = LoadDispatchDataAsync();
            _ = LoadAssignmentOptionsAsync();
        }

        private void InitializeRoutes()
        {
            AvailableRoutes.Clear();
            AvailableRoutes.Add("Buhangin Branch");
            AvailableRoutes.Add("Matina Branch");
            AvailableRoutes.Add("Toril Branch");
            AvailableRoutes.Add("Roxas Branch");
            AvailableRoutes.Add("Calinan Branch");
            AvailableRoutes.Add("Express Delivery");
            AvailableRoutes.Add("Cross-City");
        }

        private async Task LoadAssignmentOptionsAsync()
        {
            try
            {
                var drivers = await _databaseService.GetAllDriversAsync();
                var vehicles = await _databaseService.GetAllVehiclesAsync();

                var driverNames = drivers?
                    .Where(d => string.Equals(d.Status, "available", StringComparison.OrdinalIgnoreCase) ||
                               string.Equals(d.Status, "active", StringComparison.OrdinalIgnoreCase))
                    .Select(d => $"DRV-{d.DriverId:D3} • {d.FullName}")
                    .ToList() ?? new List<string>();

                var vehicleNames = vehicles?
                    .Where(v => string.Equals(v.Status, "available", StringComparison.OrdinalIgnoreCase) ||
                               string.Equals(v.Status, "active", StringComparison.OrdinalIgnoreCase))
                    .Select(v => $"VH-{v.VehicleId:D3} • {v.PlateNumber} - {v.Model}")
                    .ToList() ?? new List<string>();

                if (driverNames.Count == 0)
                {
                    driverNames.Add("DRV-001 • Michael Johnson");
                    driverNames.Add("DRV-002 • Sarah Williams");
                    driverNames.Add("DRV-003 • Robert Chen");
                    driverNames.Add("DRV-004 • Maria Garcia");
                }

                if (vehicleNames.Count == 0)
                {
                    vehicleNames.Add("VH-001 • ABC-123 - Ford Transit");
                    vehicleNames.Add("VH-002 • DEF-456 - Mercedes Sprinter");
                    vehicleNames.Add("VH-003 • GHI-789 - Chevrolet Express");
                    vehicleNames.Add("VH-004 • JKL-012 - Ram ProMaster");
                }

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    AvailableDrivers.Clear();
                    foreach (var name in driverNames)
                    {
                        AvailableDrivers.Add(name);
                    }

                    AvailableVehicles.Clear();
                    foreach (var name in vehicleNames)
                    {
                        AvailableVehicles.Add(name);
                    }
                });
            }
            catch
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    AvailableDrivers.Clear();
                    AvailableDrivers.Add("DRV-001 • Michael Johnson");
                    AvailableDrivers.Add("DRV-002 • Sarah Williams");
                    AvailableDrivers.Add("DRV-003 • Robert Chen");

                    AvailableVehicles.Clear();
                    AvailableVehicles.Add("VH-001 • ABC-123 - Ford Transit");
                    AvailableVehicles.Add("VH-002 • DEF-456 - Mercedes Sprinter");
                    AvailableVehicles.Add("VH-003 • GHI-789 - Chevrolet Express");
                });
            }
        }

        // Open cancellation request modal
        public void OpenCancellationModal(DispatchOrderDisplay order)
        {
            SelectedCancellationOrder = order;
            CancellationReason = string.Empty;
            IsCancellationModalVisible = true;
        }

        // Close cancellation modal
        public void CloseCancellationModal()
        {
            IsCancellationModalVisible = false;
            SelectedCancellationOrder = null;
            CancellationReason = string.Empty;
        }

        // Cancel cancellation request (cancel button in modal)
        public void CancelCancellationRequest()
        {
            CloseCancellationModal();
        }

        // Submit cancellation request
        public async Task SubmitCancellationRequest()
        {
            if (SelectedCancellationOrder == null || string.IsNullOrWhiteSpace(CancellationReason))
            {
                return;
            }

            try
            {
                var orderId = int.Parse(SelectedCancellationOrder.OrderId.Replace("ORD-", ""));
                var order = await _databaseService.GetOrderByIdAsync(orderId);

                if (order == null)
                {
                    return;
                }

                // Update order status to Pending Cancellation
                order.Status = "Pending Cancellation";
                order.AdditionalNotes = $"Cancellation Request: {CancellationReason}\n" +
                                       $"Requested: {DateTime.Now:yyyy-MM-dd HH:mm}\n" +
                                       (string.IsNullOrEmpty(order.AdditionalNotes) ? "" : $"\n{order.AdditionalNotes}");

                var success = await _databaseService.UpdateOrderAsync(order);

                if (success)
                {
                    var updatedDisplay = SelectedCancellationOrder.WithAssignment(
                        SelectedCancellationOrder.Driver,
                        SelectedCancellationOrder.Vehicle,
                        "Pending Cancellation");

                    ReplaceOrderDisplay(SelectedCancellationOrder, updatedDisplay);
                    UpdateSummaryCounts();
                    ApplyFilters();
                    CloseCancellationModal();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error submitting cancellation request: {ex.Message}");
            }
        }

        // Open approval modal for pending cancellation
        public void OpenApprovalModal(DispatchOrderDisplay order)
        {
            SelectedApprovalOrder = order;
            IsApprovalModalVisible = true;
        }

        // Close approval modal
        public void CloseApprovalModal()
        {
            IsApprovalModalVisible = false;
            SelectedApprovalOrder = null;
        }

        // Approve cancellation
        public async Task ApproveCancellation(DispatchOrderDisplay order)
        {
            if (order == null)
            {
                return;
            }

            try
            {
                var orderId = int.Parse(order.OrderId.Replace("ORD-", ""));
                var dbOrder = await _databaseService.GetOrderByIdAsync(orderId);

                if (dbOrder == null)
                {
                    return;
                }

                // Update order status to Approved Cancellation
                dbOrder.Status = "Approved Cancellation";
                dbOrder.AdditionalNotes = $"Cancellation Approved: {DateTime.Now:yyyy-MM-dd HH:mm}\n" +
                                         (string.IsNullOrEmpty(dbOrder.AdditionalNotes) ? "" : $"\n{dbOrder.AdditionalNotes}");

                var success = await _databaseService.UpdateOrderAsync(dbOrder);

                if (success)
                {
                    var updatedDisplay = order.WithAssignment(order.Driver, order.Vehicle, "Approved Cancellation");
                    ReplaceOrderDisplay(order, updatedDisplay);
                    UpdateSummaryCounts();
                    ApplyFilters();
                    CloseApprovalModal();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error approving cancellation: {ex.Message}");
            }
        }

        // Reject cancellation request
        public async Task RejectCancellation(DispatchOrderDisplay order)
        {
            if (order == null)
            {
                return;
            }

            try
            {
                var orderId = int.Parse(order.OrderId.Replace("ORD-", ""));
                var dbOrder = await _databaseService.GetOrderByIdAsync(orderId);

                if (dbOrder == null)
                {
                    return;
                }

                // Revert to previous status (Pending or In Transit)
                string newStatus = order.Driver == "Not assigned" ? "Pending" : "In Transit";
                dbOrder.Status = newStatus;
                dbOrder.AdditionalNotes = $"Cancellation Rejected: {DateTime.Now:yyyy-MM-dd HH:mm}\n" +
                                         (string.IsNullOrEmpty(dbOrder.AdditionalNotes) ? "" : $"\n{dbOrder.AdditionalNotes}");

                var success = await _databaseService.UpdateOrderAsync(dbOrder);

                if (success)
                {
                    var updatedDisplay = order.WithAssignment(order.Driver, order.Vehicle, newStatus);
                    ReplaceOrderDisplay(order, updatedDisplay);
                    UpdateSummaryCounts();
                    ApplyFilters();
                    CloseApprovalModal();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error rejecting cancellation: {ex.Message}");
            }
        }

        // Existing methods (dispatch modal, mark complete, etc.)
        public void OpenDispatchModal(DispatchOrderDisplay order)
        {
            SelectedDispatchOrder = order;
            SelectedDriver = null;
            SelectedVehicle = null;
            SelectedRoute = null;
            IsDispatchModalVisible = true;
            OnPropertyChanged(nameof(IsDispatchActionEnabled));
        }

        public void CloseDispatchModal()
        {
            IsDispatchModalVisible = false;
            SelectedDispatchOrder = null;
            SelectedDriver = null;
            SelectedVehicle = null;
            SelectedRoute = null;
            OnPropertyChanged(nameof(IsDispatchActionEnabled));
        }

        public async Task<string?> ConfirmDispatchAssignment()
        {
            if (!IsDispatchActionEnabled || SelectedDispatchOrder == null)
            {
                return "Please select a driver, vehicle, and route before dispatching.";
            }

            try
            {
                // Get the order from database to update
                var orderId = int.Parse(SelectedDispatchOrder.OrderId.Replace("ORD-", ""));
                var order = await _databaseService.GetOrderByIdAsync(orderId);

                if (order == null)
                {
                    return "Order not found in database.";
                }

                // Parse driver name safely
                string driverName = "Not assigned";
                if (!string.IsNullOrWhiteSpace(SelectedDriver))
                {
                    var driverParts = SelectedDriver.Split(" • ");
                    if (driverParts.Length > 1)
                    {
                        driverName = driverParts[1].Trim();
                    }
                    else
                    {
                        driverName = SelectedDriver.Trim();
                    }
                }

                // Parse vehicle name safely
                string vehicleName = "Not assigned";
                if (!string.IsNullOrWhiteSpace(SelectedVehicle))
                {
                    var vehicleParts = SelectedVehicle.Split(" • ");
                    if (vehicleParts.Length > 1)
                    {
                        vehicleName = vehicleParts[1].Trim();
                    }
                    else
                    {
                        vehicleName = SelectedVehicle.Trim();
                    }
                }

                // Save references before closing modal
                var originalOrderId = SelectedDispatchOrder.OrderId;
                var selectedDriverCopy = SelectedDriver;
                var selectedVehicleCopy = SelectedVehicle;
                var selectedRouteCopy = SelectedRoute;

                // Update the order
                order.DriverName = driverName;
                order.VehicleName = vehicleName;
                order.Status = "In Transit";

                // Update in database
                var success = await _databaseService.UpdateOrderAsync(order);

                if (success)
                {
                    // Update the display
                    var updatedDisplay = SelectedDispatchOrder.WithAssignment(
                        driverName,
                        vehicleName,
                        "In Transit");

                    ReplaceOrderDisplay(SelectedDispatchOrder, updatedDisplay);
                    UpdateSummaryCounts();

                    // Create success message
                    string successMessage = $"Order {originalOrderId} has been dispatched.\n\n" +
                                           $"Driver: {driverName}\n" +
                                           $"Vehicle: {vehicleName}\n" +
                                           $"Route: {selectedRouteCopy ?? "Not specified"}";

                    CloseDispatchModal();
                    return successMessage;
                }

                return "Failed to update order in database.";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error dispatching order: {ex.Message}");
                return $"Error dispatching order: {ex.Message}";
            }
        }

        private void ReplaceOrderDisplay(DispatchOrderDisplay original, DispatchOrderDisplay updated)
        {
            var index = _allOrders.IndexOf(original);
            if (index >= 0)
            {
                _allOrders[index] = updated;
            }

            var visibleIndex = VisibleOrders.IndexOf(original);
            if (visibleIndex >= 0)
            {
                VisibleOrders[visibleIndex] = updated;
            }
        }

        public async Task MarkOrderAsComplete(DispatchOrderDisplay order)
        {
            if (order == null)
            {
                return;
            }

            try
            {
                var orderId = int.Parse(order.OrderId.Replace("ORD-", ""));
                var dbOrder = await _databaseService.GetOrderByIdAsync(orderId);

                if (dbOrder == null)
                {
                    return;
                }

                dbOrder.Status = "Completed";
                dbOrder.AdditionalNotes = $"Completed: {DateTime.Now:yyyy-MM-dd HH:mm}\n" +
                                         (string.IsNullOrEmpty(dbOrder.AdditionalNotes) ? "" : $"\n{dbOrder.AdditionalNotes}");

                var success = await _databaseService.UpdateOrderAsync(dbOrder);

                if (success)
                {
                    var updatedDisplay = order.WithAssignment(order.Driver, order.Vehicle, "Completed");
                    ReplaceOrderDisplay(order, updatedDisplay);
                    UpdateSummaryCounts();
                    ApplyFilters();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error marking order as complete: {ex.Message}");
            }
        }

        public async Task RefreshDataAsync()
        {
            await LoadDispatchDataAsync();
            await LoadAssignmentOptionsAsync();
        }

        public void OpenOrderDetailsModal(DispatchOrderDisplay order)
        {
            SelectedOrderDetails = order;
            IsOrderDetailsModalVisible = true;
        }

        public void CloseOrderDetailsModal()
        {
            IsOrderDetailsModalVisible = false;
            SelectedOrderDetails = null;
        }

        public void OpenOrderReceiptModal(DispatchOrderDisplay order)
        {
            SelectedOrderReceipt = order;
            IsOrderReceiptModalVisible = true;
        }

        public void CloseOrderReceiptModal()
        {
            IsOrderReceiptModalVisible = false;
            SelectedOrderReceipt = null;
        }

        partial void OnSelectedDriverChanged(string? value)
        {
            OnPropertyChanged(nameof(IsDispatchActionEnabled));
        }

        partial void OnSelectedVehicleChanged(string? value)
        {
            OnPropertyChanged(nameof(IsDispatchActionEnabled));
        }

        partial void OnSelectedRouteChanged(string? value)
        {
            OnPropertyChanged(nameof(IsDispatchActionEnabled));
        }

        partial void OnSelectedDispatchOrderChanged(DispatchOrderDisplay? value)
        {
            OnPropertyChanged(nameof(IsDispatchActionEnabled));
        }

        public async Task LoadDispatchDataAsync()
        {
            IsLoadingOrders = true;

            try
            {
                var orders = await _databaseService.GetAllOrdersAsync();

                if (orders == null || orders.Count == 0)
                {
                    MapOrders(BuildSampleOrders());
                }
                else
                {
                    MapOrders(orders);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading orders: {ex.Message}");
                MapOrders(BuildSampleOrders());
            }
            finally
            {
                IsLoadingOrders = false;
            }
        }

        private void MapOrders(IEnumerable<Order> orders)
        {
            _allOrders.Clear();

            var index = 0;
            foreach (var order in orders.Take(25))
            {
                _allOrders.Add(DispatchOrderDisplay.FromOrder(order, index));
                index++;
            }

            UpdateSummaryCounts();
            ApplyFilters();
        }

        private void UpdateSummaryCounts()
        {
            PendingOrdersCount = _allOrders.Count(o => o.Status == "Pending");
            InTransitOrdersCount = _allOrders.Count(o => o.Status == "In Transit");
            CompletedTodayCount = _allOrders.Count(o =>
                o.Status == "Completed" &&
                o.ScheduledDate.Date == DateTime.Today);
            PendingCancellationCount = _allOrders.Count(o => o.Status == "Pending Cancellation");

            OnPropertyChanged(nameof(OrdersSectionTitle));
            OnPropertyChanged(nameof(OrdersSectionDescription));
            OnPropertyChanged(nameof(HasPendingCancellation));
        }

        partial void OnPendingCancellationCountChanged(int value)
        {
            OnPropertyChanged(nameof(HasPendingCancellation));
        }

        partial void OnSelectedOrdersTabChanged(string value)
        {
            ApplyFilters();
            OnPropertyChanged(nameof(OrdersSectionTitle));
            OnPropertyChanged(nameof(OrdersSectionDescription));
            OnPropertyChanged(nameof(ShowViewButton));
        }

        partial void OnSearchQueryChanged(string value)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            IEnumerable<DispatchOrderDisplay> query = _allOrders;

            switch (SelectedOrdersTab)
            {
                case "Completed":
                    query = query.Where(o => o.Status == "Completed");
                    break;
                case "PendingCancellation":
                    query = query.Where(o => o.Status == "Pending Cancellation");
                    break;
                case "ApprovedCancellation":
                    query = query.Where(o => o.Status == "Approved Cancellation");
                    break;
                default:
                    query = query.Where(o =>
                        o.Status == "Pending" ||
                        o.Status == "In Transit");
                    break;
            }

            if (!string.IsNullOrWhiteSpace(SearchQuery))
            {
                var term = SearchQuery.Trim();
                query = query.Where(o =>
                    o.OrderId.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    o.ClientName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    o.ClientPhone.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    o.RouteFrom.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    o.RouteTo.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    o.Vehicle.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    o.Driver.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            var result = query.ToList();

            MainThread.BeginInvokeOnMainThread(() =>
            {
                VisibleOrders.Clear();
                foreach (var item in result)
                {
                    VisibleOrders.Add(item);
                }

                EmptyStateMessage = result.Count == 0
                    ? "No orders match the current filters."
                    : string.Empty;
            });
        }

        private static List<Order> BuildSampleOrders()
        {
            return new List<Order>
            {
                new Order
                {
                    OrderId = 1,
                    ClientName = "John Smith",
                    ClientPhone = "+1 555-0123",
                    ServiceType = "Pick Up",
                    PickupAddress = "456 Oak Street, Brooklyn, NY",
                    Destination = "Main Hub - Manhattan",
                    CargoDescription = "Documents",
                    CargoWeight = 2,
                    ScheduledDate = DateTime.Today,
                    RequestDate = DateTime.UtcNow,
                    Amount = 500,
                    Status = "Pending"
                },
                new Order
                {
                    OrderId = 2,
                    ClientName = "Maria Garcia",
                    ClientPhone = "+1 555-0456",
                    ServiceType = "Deliver",
                    Origin = "Main Hub - Manhattan",
                    Destination = "789 Park Ave, Queens, NY",
                    CargoDescription = "Electronics",
                    CargoWeight = 15,
                    ScheduledDate = DateTime.Today.AddDays(1),
                    RequestDate = DateTime.UtcNow,
                    Amount = 1200,
                    Status = "In Transit",
                    DriverName = "Michael Johnson",
                    VehicleName = "ABC-123 - Ford Transit"
                },
                new Order
                {
                    OrderId = 117,
                    ClientName = "Robert Lee",
                    ClientPhone = "+1 555-0771",
                    ServiceType = "Deliver",
                    PickupAddress = "Main Hub - Manhattan",
                    Destination = "221B Baker Street, NY",
                    CargoDescription = "Medical supplies",
                    CargoWeight = 6.5,
                    ScheduledDate = DateTime.Today,
                    RequestDate = DateTime.UtcNow,
                    Amount = 800,
                    Status = "Completed",
                    DriverName = "Sarah Williams",
                    VehicleName = "XYZ-789 - Mercedes Sprinter"
                },
                new Order
                {
                    OrderId = 130,
                    ClientName = "Emily Davis",
                    ClientPhone = "+1 555-0953",
                    ServiceType = "Pick Up",
                    PickupAddress = "Louis Vuitton, Soho, NY",
                    Destination = "Main Hub - Manhattan",
                    CargoDescription = "Retail returns",
                    CargoWeight = 4,
                    ScheduledDate = DateTime.Today.AddDays(2),
                    RequestDate = DateTime.UtcNow,
                    Amount = 650,
                    Status = "Pending Cancellation",
                    AdditionalNotes = "Cancellation Request: Client changed mind\nRequested: 2024-01-15 14:30"
                },
                new Order
                {
                    OrderId = 141,
                    ClientName = "James Wilson",
                    ClientPhone = "+1 555-1212",
                    ServiceType = "Deliver",
                    PickupAddress = "Main Hub - Manhattan",
                    Destination = "Newark Airport Cargo Bay",
                    CargoDescription = "Aviation parts",
                    CargoWeight = 32,
                    ScheduledDate = DateTime.Today.AddDays(-1),
                    RequestDate = DateTime.UtcNow,
                    Amount = 2500,
                    Status = "Approved Cancellation",
                    AdditionalNotes = "Cancellation Request: Flight cancelled\nRequested: 2024-01-14 10:15\nCancellation Approved: 2024-01-14 11:30"
                }
            };
        }
    }

    public class DispatchOrderDisplay
    {
        public string OrderId { get; }
        public string ClientName { get; }
        public string ClientPhone { get; }
        public string ServiceType { get; }
        public string RouteFrom { get; }
        public string RouteTo { get; }
        public string Origin => RouteFrom.Replace("From: ", "").Trim();
        public string Destination => RouteTo.Replace("To: ", "").Trim();
        public string CargoSummary { get; }
        public DateTime ScheduledDate { get; }
        public string ScheduledDisplay => ScheduledDate.ToString("yyyy-MM-dd");
        public string Driver { get; }
        public string Vehicle { get; }
        public string Status { get; }
        public Color StatusBackground { get; }
        public Color StatusTextColor { get; }
        public Color StatusStrokeColor { get; }
        public double StatusStrokeThickness { get; }
        public Color ServiceBadgeBackground { get; }
        public Color ServiceBadgeTextColor { get; }
        public Color DriverTextColor { get; }
        public Color VehicleTextColor { get; }
        public bool CanDispatch { get; }
        public bool CanComplete { get; }
        public bool CanCancel { get; }
        public bool CanApproveCancel { get; }
        public bool CanRejectCancel { get; }
        public Color RowBackground { get; }
        public decimal Amount { get; }
        public string PaymentMethod { get; }
        public string AmountDisplay => $"₱{Amount:N0}";
        public string Route { get; }
        public string CreatedBy { get; }
        public string AdditionalNotes { get; }
        public string DropoffBranch { get; }

        private DispatchOrderDisplay(
            string orderId,
            string clientName,
            string clientPhone,
            string serviceType,
            string routeFrom,
            string routeTo,
            string cargoSummary,
            DateTime scheduledDate,
            string driver,
            string vehicle,
            string status,
            Color statusBackground,
            Color statusTextColor,
            Color statusStrokeColor,
            double statusStrokeThickness,
            Color serviceBadgeBackground,
            Color serviceBadgeTextColor,
            Color driverTextColor,
            Color vehicleTextColor,
            bool canDispatch,
            bool canComplete,
            bool canCancel,
            bool canApproveCancel,
            bool canRejectCancel,
            Color rowBackground,
            decimal amount,
            string paymentMethod,
            string route,
            string createdBy,
            string additionalNotes,
            string dropoffBranch)
        {
            OrderId = orderId;
            ClientName = clientName;
            ClientPhone = clientPhone;
            ServiceType = serviceType;
            RouteFrom = routeFrom;
            RouteTo = routeTo;
            CargoSummary = cargoSummary;
            ScheduledDate = scheduledDate;
            Driver = driver;
            Vehicle = vehicle;
            Status = status;
            StatusBackground = statusBackground;
            StatusTextColor = statusTextColor;
            StatusStrokeColor = statusStrokeColor;
            StatusStrokeThickness = statusStrokeThickness;
            ServiceBadgeBackground = serviceBadgeBackground;
            ServiceBadgeTextColor = serviceBadgeTextColor;
            DriverTextColor = driverTextColor;
            VehicleTextColor = vehicleTextColor;
            CanDispatch = canDispatch;
            CanComplete = canComplete;
            CanCancel = canCancel;
            CanApproveCancel = canApproveCancel;
            CanRejectCancel = canRejectCancel;
            RowBackground = rowBackground;
            Amount = amount;
            PaymentMethod = paymentMethod;
            Route = route;
            CreatedBy = createdBy;
            AdditionalNotes = additionalNotes;
            DropoffBranch = dropoffBranch;
        }

        public static DispatchOrderDisplay FromOrder(Order order, int rowIndex)
        {
            var orderIdStr = $"ORD-{order.OrderId:D3}";
            var status = string.IsNullOrWhiteSpace(order.Status) ? "Pending" : order.Status;
            var serviceType = string.IsNullOrWhiteSpace(order.ServiceType) ? "Pick Up" : order.ServiceType;

            var driver = string.IsNullOrWhiteSpace(order.DriverName) ? "Not assigned" : order.DriverName;
            var vehicle = string.IsNullOrWhiteSpace(order.VehicleName) ? "Not assigned" : order.VehicleName;

            var from = string.IsNullOrWhiteSpace(order.PickupAddress)
                ? string.IsNullOrWhiteSpace(order.Origin) ? "N/A" : order.Origin
                : order.PickupAddress;

            var to = string.IsNullOrWhiteSpace(order.Destination)
                ? string.IsNullOrWhiteSpace(order.DropoffBranch) ? "N/A" : order.DropoffBranch
                : order.Destination;

            var cargoLabel = string.IsNullOrWhiteSpace(order.CargoDescription)
                ? "General cargo"
                : order.CargoDescription;

            var weightLabel = order.CargoWeight > 0
                ? $"{order.CargoWeight:0.#} kg"
                : "N/A";

            var (statusBg, statusText, statusStroke, strokeThickness) = GetStatusColors(status);
            var (serviceBg, serviceText) = GetServiceColors(serviceType);

            var driverColor = driver.Equals("Not assigned", StringComparison.OrdinalIgnoreCase)
                ? Color.FromArgb("#9CA3AF")
                : Color.FromArgb("#111827");

            var vehicleColor = vehicle.Equals("Not assigned", StringComparison.OrdinalIgnoreCase)
                ? Color.FromArgb("#9CA3AF")
                : Color.FromArgb("#111827");

            var rowBackground = rowIndex % 2 == 0 ? Colors.White : Color.FromArgb("#F6F7F9");

            // Generate route name based on destination - IMPROVED LOGIC
            var routeName = to.ToLower() switch
            {
                string s when s.Contains("buhangin") => "Buhangin Branch",
                string s when s.Contains("matina") => "Matina Branch",
                string s when s.Contains("toril") => "Toril Branch",
                string s when s.Contains("roxas") => "Roxas Branch",
                string s when s.Contains("calinan") => "Calinan Branch",
                string s when s.Contains("airport") => "Express Delivery",
                string s when s.Contains("express") => "Express Delivery",
                _ => "Standard Route"
            };

            // Determine action availability based on status
            bool canDispatch = status == "Pending";
            bool canComplete = status == "In Transit";
            bool canCancel = status == "Pending" || status == "In Transit";
            bool canApproveCancel = status == "Pending Cancellation";
            bool canRejectCancel = status == "Pending Cancellation";

            return new DispatchOrderDisplay(
                orderIdStr,
                order.ClientName,
                order.ClientPhone,
                serviceType,
                $"From: {from}",
                $"To: {to}",
                $"{cargoLabel} - {weightLabel}",
                order.ScheduledDate == default ? DateTime.Today : order.ScheduledDate,
                driver,
                vehicle,
                status,
                statusBg,
                statusText,
                statusStroke,
                strokeThickness,
                serviceBg,
                serviceText,
                driverColor,
                vehicleColor,
                canDispatch,
                canComplete,
                canCancel,
                canApproveCancel,
                canRejectCancel,
                rowBackground,
                order.Amount,
                "Cash",
                routeName,
                "Lisa Chen (Staff)",
                order.AdditionalNotes ?? "",
                order.DropoffBranch ?? "");
        }

        public DispatchOrderDisplay WithAssignment(string driver, string vehicle, string status)
        {
            var (statusBg, statusText, statusStroke, strokeThickness) = GetStatusColors(status);
            var driverColor = string.Equals(driver, "Not assigned", StringComparison.OrdinalIgnoreCase)
                ? Color.FromArgb("#9CA3AF")
                : Color.FromArgb("#111827");
            var vehicleColor = string.Equals(vehicle, "Not assigned", StringComparison.OrdinalIgnoreCase)
                ? Color.FromArgb("#9CA3AF")
                : Color.FromArgb("#111827");

            bool canDispatch = status == "Pending";
            bool canComplete = status == "In Transit";
            bool canCancel = status == "Pending" || status == "In Transit";
            bool canApproveCancel = status == "Pending Cancellation";
            bool canRejectCancel = status == "Pending Cancellation";

            return new DispatchOrderDisplay(
                OrderId,
                ClientName,
                ClientPhone,
                ServiceType,
                RouteFrom,
                RouteTo,
                CargoSummary,
                ScheduledDate,
                driver,
                vehicle,
                status,
                statusBg,
                statusText,
                statusStroke,
                strokeThickness,
                ServiceBadgeBackground,
                ServiceBadgeTextColor,
                driverColor,
                vehicleColor,
                canDispatch,
                canComplete,
                canCancel,
                canApproveCancel,
                canRejectCancel,
                RowBackground,
                Amount,
                PaymentMethod,
                Route,
                CreatedBy,
                AdditionalNotes,
                DropoffBranch);
        }

        private static (Color Bg, Color Text, Color Stroke, double StrokeThickness) GetStatusColors(string status)
        {
            return status switch
            {
                "Pending" => (Colors.White, Color.FromArgb("#1F2937"), Color.FromArgb("#E5E7EB"), 1d),
                "In Transit" => (Color.FromArgb("#EEF2FF"), Color.FromArgb("#1E1B4B"), Colors.Transparent, 0d),
                "Completed" => (Color.FromArgb("#111827"), Colors.White, Colors.Transparent, 0d),
                "Pending Cancellation" => (Color.FromArgb("#FEF3C7"), Color.FromArgb("#92400E"), Colors.Transparent, 0d),
                "Approved Cancellation" => (Color.FromArgb("#F3F4F6"), Color.FromArgb("#374151"), Colors.Transparent, 0d),
                _ => (Color.FromArgb("#F4F4F6"), Color.FromArgb("#1F2937"), Colors.Transparent, 0d)
            };
        }

        private static (Color Bg, Color Text) GetServiceColors(string serviceType)
        {
            return (Color.FromArgb("#F4F4F6"), Color.FromArgb("#111827"));
        }
    }
}