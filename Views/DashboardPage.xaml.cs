using BlueLineTransit_FinalProject.ViewModels;
using BlueLineTransit_FinalProject.Services;

namespace BlueLineTransit_FinalProject.Views
{
    public partial class DashboardPage : ContentView
    {
        private DashboardViewModel? _viewModel;

        public DashboardPage()
        {
            InitializeComponent();
            var databaseService = Application.Current?.Handler?.MauiContext?.Services.GetService<DatabaseService>();
            if (databaseService == null)
            {
                throw new InvalidOperationException("DatabaseService not found");
            }
            _viewModel = new DashboardViewModel(databaseService);
            BindingContext = _viewModel;
        }

        private void OnDriverPerformanceTabTapped(object sender, EventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.SelectedTab = "DriverPerformance";
                UpdateTabStyles("DriverPerformance");
            }
        }

        private void OnRecentTransactionsTabTapped(object sender, EventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.SelectedTab = "RecentTransactions";
                UpdateTabStyles("RecentTransactions");
            }
        }

        private void OnAuditLogsTabTapped(object sender, EventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.SelectedTab = "AuditLogs";
                UpdateTabStyles("AuditLogs");
            }
        }

        private void UpdateTabStyles(string activeTab)
        {
            // Reset all tabs to inactive style
            DriverPerformanceTab.BackgroundColor = Colors.Transparent;
            RecentTransactionsTab.BackgroundColor = Colors.Transparent;
            AuditLogsTab.BackgroundColor = Colors.Transparent;

            // Update active tab
            switch (activeTab)
            {
                case "DriverPerformance":
                    DriverPerformanceTab.BackgroundColor = Color.FromArgb("#E5E7EB"); // Gray200
                    break;
                case "RecentTransactions":
                    RecentTransactionsTab.BackgroundColor = Color.FromArgb("#E5E7EB"); // Gray200
                    break;
                case "AuditLogs":
                    AuditLogsTab.BackgroundColor = Color.FromArgb("#E5E7EB"); // Gray200
                    break;
            }
        }
    }
}

