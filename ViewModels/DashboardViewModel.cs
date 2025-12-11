using CommunityToolkit.Mvvm.ComponentModel;
using BlueLineTransit_FinalProject.Services;
using BlueLineTransit_FinalProject.Models;

namespace BlueLineTransit_FinalProject.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;

        [ObservableProperty]
        private string selectedTab = "DriverPerformance";

        [ObservableProperty]
        private bool isDriverPerformanceVisible = true;

        [ObservableProperty]
        private bool isRecentTransactionsVisible = false;

        [ObservableProperty]
        private bool isAuditLogsVisible = false;

        // REAL DATA - These 4 cards will work
        [ObservableProperty]
        private int registeredClientsCount;

        [ObservableProperty]
        private string clientsDetailText = string.Empty;

        [ObservableProperty]
        private int totalVehiclesCount;

        [ObservableProperty]
        private string vehiclesDetailText = string.Empty;

        [ObservableProperty]
        private int activeDriversCount;

        [ObservableProperty]
        private string driversDetailText = string.Empty;

        [ObservableProperty]
        private int overallTransactionsCount; // NEW: Real transaction count

        [ObservableProperty]
        private string transactionsDetailText = string.Empty; // NEW: Transaction detail


        // FAKE DATA - These will remain hardcoded
        // Daily Revenue, Weekly Revenue, Monthly Revenue, Annual Revenue
        // Performance Summary, Recent Activity, Statistics tables

        public DashboardViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            _ = LoadRealMetricsAsync(); // Only load real data
        }

        partial void OnSelectedTabChanged(string value)
        {
            IsDriverPerformanceVisible = value == "DriverPerformance";
            IsRecentTransactionsVisible = value == "RecentTransactions";
            IsAuditLogsVisible = value == "AuditLogs";
        }

        private async Task LoadRealMetricsAsync()
        {
            try
            {
                await Task.WhenAll(
                    LoadClientsDataAsync(),
                    LoadVehiclesDataAsync(),
                    LoadDriversDataAsync(),
                    LoadTransactionsDataAsync()
                );
            }
            catch (Exception ex)
            {
                // Set default values on error
                SetDefaultValues();
                Console.WriteLine($"Error loading dashboard metrics: {ex.Message}");
            }
        }

        private async Task LoadClientsDataAsync()
        {
            try
            {
                var clients = await _databaseService.GetClientsAsync();
                RegisteredClientsCount = clients.Count;

                // Calculate new clients this month
                var currentMonth = DateTime.UtcNow.Month;
                var currentYear = DateTime.UtcNow.Year;
                var newClientsThisMonth = clients.Count(c =>
                    c.CreatedAt?.Month == currentMonth &&
                    c.CreatedAt?.Year == currentYear);

                ClientsDetailText = newClientsThisMonth > 0
                    ? $"+{newClientsThisMonth} new this month"
                    : "No new clients this month";
            }
            catch
            {
                RegisteredClientsCount = 0;
                ClientsDetailText = "Error loading clients";
            }
        }

        private async Task LoadVehiclesDataAsync()
        {
            try
            {
                var vehicles = await _databaseService.GetAllVehiclesAsync();
                TotalVehiclesCount = vehicles.Count;

                var activeVehicles = vehicles.Count(v => v.Status == "available");
                var maintenanceVehicles = vehicles.Count(v => v.Status == "maintenance");

                VehiclesDetailText = $"{activeVehicles} active, {maintenanceVehicles} maintenance";
            }
            catch
            {
                TotalVehiclesCount = 0;
                VehiclesDetailText = "Error loading vehicles";
            }
        }

        private async Task LoadDriversDataAsync()
        {
            try
            {
                var drivers = await _databaseService.GetAllDriversAsync();
                var totalDrivers = drivers.Count;
                ActiveDriversCount = drivers.Count(d => d.Status == "available");

                DriversDetailText = $"Out of {totalDrivers} total drivers";
            }
            catch
            {
                ActiveDriversCount = 0;
                DriversDetailText = "Error loading drivers";
            }
        }

        private async Task LoadTransactionsDataAsync()
        {
            try
            {
                // Get monthly transaction count (real data)
                OverallTransactionsCount = await _databaseService.GetMonthlyTransactionCountAsync();

                // Optional: Get daily or weekly count for comparison
                // var dailyCount = await _databaseService.GetDailyTransactionCountAsync();
                // var weeklyCount = await _databaseService.GetWeeklyTransactionCountAsync();

                TransactionsDetailText = "This month (real data)";
            }
            catch
            {
                OverallTransactionsCount = 0;
                TransactionsDetailText = "Error loading transactions";
            }
        }

        private void SetDefaultValues()
        {
            RegisteredClientsCount = 0;
            ClientsDetailText = "No data available";
            TotalVehiclesCount = 0;
            VehiclesDetailText = "No data available";
            ActiveDriversCount = 0;
            DriversDetailText = "No data available";
            OverallTransactionsCount = 0;
            TransactionsDetailText = "No data available";
        }
    }
}