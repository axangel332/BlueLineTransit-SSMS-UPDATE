using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.Defaults;
using SkiaSharp;
using BlueLineTransit_FinalProject.Services;
using BlueLineTransit_FinalProject.Models;
using Microsoft.Maui.ApplicationModel;
using BlueLineTransit_FinalProject.Services;

namespace BlueLineTransit_FinalProject.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {


        private readonly DatabaseService _databaseService;

        [ObservableProperty]
        private ISeries[]? monthlyRevenueSeries;

        [ObservableProperty]
        private ISeries[]? weeklyOrderSeries;

        [ObservableProperty]
        private Axis[]? xAxisMonthly;

        [ObservableProperty]
        private Axis[]? yAxisMonthly;

        [ObservableProperty]
        private Axis[]? xAxisWeekly;

        [ObservableProperty]
        private Axis[]? yAxisWeekly;

        [ObservableProperty]
        private ISeries[]? deliveryStatusSeries;

        [ObservableProperty]
        private string selectedTab = "DriverPerformance";

        [ObservableProperty]
        private bool isDriverPerformanceVisible = true;

        [ObservableProperty]
        private bool isRecentTransactionsVisible = false;

        [ObservableProperty]
        private bool isAuditLogsVisible = false;

        // Metrics properties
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

        public SolidColorPaint TooltipBackground { get; set; }
        public SolidColorPaint TooltipTextPaint { get; set; }

        public DashboardViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            TooltipBackground = new SolidColorPaint(SKColor.Parse("#333333"));
            TooltipTextPaint = new SolidColorPaint(SKColor.Parse("#FFFFFF"));

            InitializeMonthlyRevenueChart();
            InitializeWeeklyOrderChart();
            InitializeDeliveryStatusChart();

            _ = LoadMetricsAsync();
        }

        partial void OnSelectedTabChanged(string value)
        {
            IsDriverPerformanceVisible = value == "DriverPerformance";
            IsRecentTransactionsVisible = value == "RecentTransactions";
            IsAuditLogsVisible = value == "AuditLogs";
        }

        private async Task LoadMetricsAsync()
        {
            try
            {
                // Load Clients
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

                // Load Vehicles
                var vehicles = await _databaseService.GetAllVehiclesAsync();
                TotalVehiclesCount = vehicles.Count;

                var activeVehicles = vehicles.Count(v => v.Status == "available");
                var maintenanceVehicles = vehicles.Count(v => v.Status == "maintenance");

                VehiclesDetailText = $"{activeVehicles} active, {maintenanceVehicles} maintenance";

                // Load Drivers
                var drivers = await _databaseService.GetAllDriversAsync();
                var totalDrivers = drivers.Count;
                ActiveDriversCount = drivers.Count(d => d.Status == "available");

                DriversDetailText = $"Out of {totalDrivers} total drivers";
            }
            catch
            {
                // Set default values on error
                RegisteredClientsCount = 0;
                ClientsDetailText = "No data available";
                TotalVehiclesCount = 0;
                VehiclesDetailText = "No data available";
                ActiveDriversCount = 0;
                DriversDetailText = "No data available";
            }
        }

        private void InitializeMonthlyRevenueChart()
        {
            // Monthly Revenue Data (Jan to Jun)
            var revenueValues = new ObservableValue[]
            {
                new ObservableValue(285000),
                new ObservableValue(280000),
                new ObservableValue(295000),
                new ObservableValue(310000),
                new ObservableValue(350000),
                new ObservableValue(380000)
            };

            MonthlyRevenueSeries = new ISeries[]
            {
                new LineSeries<ObservableValue>
                {
                    Values = revenueValues,
                    Fill = new SolidColorPaint(new SKColor(153, 153, 153, 77)), // #999999 with 30% opacity
                    Stroke = new SolidColorPaint(SKColor.Parse("#666666"), 3),
                    GeometryFill = new SolidColorPaint(SKColor.Parse("#666666")),
                    GeometryStroke = new SolidColorPaint(SKColor.Parse("#666666"), 2),
                    GeometrySize = 8,
                    YToolTipLabelFormatter = (point) => $"₱{point.Coordinate.SecondaryValue:N0}"
                }
            };

            XAxisMonthly = new Axis[]
            {
                new Axis
                {
                    Labels = new[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun" },
                    LabelsRotation = 0,
                    TextSize = 12
                }
            };

            YAxisMonthly = new Axis[]
            {
                new Axis
                {
                    Labeler = value => value.ToString("N0"),
                    MinStep = 95000,
                    TextSize = 12
                }
            };
        }

        private void InitializeWeeklyOrderChart()
        {
            // Weekly Order Data by Day (Mon to Sun)
            // Each day has: Completed, In Transit, Pending
            var completedOrders = new ObservableValue[]
            {
                new ObservableValue(45), new ObservableValue(52), new ObservableValue(48),
                new ObservableValue(60), new ObservableValue(58), new ObservableValue(42), new ObservableValue(35)
            };
            var inTransitOrders = new ObservableValue[]
            {
                new ObservableValue(12), new ObservableValue(15), new ObservableValue(18),
                new ObservableValue(15), new ObservableValue(20), new ObservableValue(10), new ObservableValue(7)
            };
            var pendingOrders = new ObservableValue[]
            {
                new ObservableValue(7), new ObservableValue(5), new ObservableValue(10),
                new ObservableValue(8), new ObservableValue(10), new ObservableValue(5), new ObservableValue(4)
            };

            WeeklyOrderSeries = new ISeries[]
            {
                new StackedColumnSeries<ObservableValue>
                {
                    Values = completedOrders,
                    Name = "Completed",
                    Fill = new SolidColorPaint(SKColor.Parse("#212121")),
                    YToolTipLabelFormatter = (point) => $"Completed: {point.Coordinate.SecondaryValue}"
                },
                new StackedColumnSeries<ObservableValue>
                {
                    Values = inTransitOrders,
                    Name = "In Transit",
                    Fill = new SolidColorPaint(SKColor.Parse("#919191")),
                    YToolTipLabelFormatter = (point) => $"In Transit: {point.Coordinate.SecondaryValue}"
                },
                new StackedColumnSeries<ObservableValue>
                {
                    Values = pendingOrders,
                    Name = "Pending",
                    Fill = new SolidColorPaint(SKColor.Parse("#C8C8C8")),
                    YToolTipLabelFormatter = (point) => $"Pending: {point.Coordinate.SecondaryValue}"
                }
            };

            XAxisWeekly = new Axis[]
            {
                new Axis
                {
                    Labels = new[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" },
                    LabelsRotation = 0,
                    TextSize = 12
                }
            };

            YAxisWeekly = new Axis[]
            {
                new Axis
                {
                    Labeler = value => value.ToString("N0"),
                    MinStep = 20,
                    TextSize = 12
                }
            };
        }

        private void InitializeDeliveryStatusChart()
        {
            // Delivery Status Data: Completed (856), In Transit (124), Pending (43), Cancelled (12)
            DeliveryStatusSeries = new ISeries[]
            {
                new PieSeries<ObservableValue>
                {
                    Values = new ObservableValue[] { new ObservableValue(856) },
                    Name = "Completed",
                    Fill = new SolidColorPaint(SKColor.Parse("#212121")), // Black
                    DataLabelsPaint = new SolidColorPaint(SKColor.Parse("#FFFFFF")),
                    DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle,
                    DataLabelsFormatter = point => point?.StackedValue?.Share.ToString("P0") ?? "0%"
                },
                new PieSeries<ObservableValue>
                {
                    Values = new ObservableValue[] { new ObservableValue(124) },
                    Name = "In Transit",
                    Fill = new SolidColorPaint(SKColor.Parse("#919191")), // Medium gray
                    DataLabelsPaint = new SolidColorPaint(SKColor.Parse("#FFFFFF")),
                    DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle,
                    DataLabelsFormatter = point => point?.StackedValue?.Share.ToString("P0") ?? "0%"
                },
                new PieSeries<ObservableValue>
                {
                    Values = new ObservableValue[] { new ObservableValue(43) },
                    Name = "Pending",
                    Fill = new SolidColorPaint(SKColor.Parse("#C8C8C8")), // Light gray
                    DataLabelsPaint = new SolidColorPaint(SKColor.Parse("#212121")),
                    DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle,
                    DataLabelsFormatter = point => point?.StackedValue?.Share.ToString("P0") ?? "0%"
                },
                new PieSeries<ObservableValue>
                {
                    Values = new ObservableValue[] { new ObservableValue(12) },
                    Name = "Cancelled",
                    Fill = new SolidColorPaint(SKColor.Parse("#E8E8E8")), // Very light gray
                    DataLabelsPaint = new SolidColorPaint(SKColor.Parse("#212121")),
                    DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle,
                    DataLabelsFormatter = point => point?.StackedValue?.Share.ToString("P0") ?? "0%"
                }
            };
        }
    }
}