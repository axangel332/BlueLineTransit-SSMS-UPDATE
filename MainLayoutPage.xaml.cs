using BlueLineTransit_FinalProject.Views;
using BlueLineTransit_FinalProject.ViewModels;
using BlueLineTransit_FinalProject.Services;
using Microsoft.Maui.Controls;
using BlueLineTransit_FinalProject.Models;

namespace BlueLineTransit_FinalProject
{
    public partial class MainLayoutPage : ContentPage
    {
        private ContentView? _currentView;

        public MainLayoutPage()
        {
            InitializeComponent();
            InitializeUserInfo();
            SetupRoleBasedNavigation();
            LoadDashboard();
        }

        private void InitializeUserInfo()
        {
            var currentUser = UserSessionService.CurrentUser;
            if (currentUser != null)
            {
                // Get initials from full name
                string initials = GetInitials(currentUser.FullName);
                UserInitialsLabel.Text = initials;

                // Set user info
                UserNameLabel.Text = currentUser.FullName;
                UserEmailLabel.Text = currentUser.Email;
                UserRoleLabel.Text = currentUser.Role;
            }
        }

        private string GetInitials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return "??";

            var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
                return $"{parts[0][0]}{parts[1][0]}".ToUpper();
            else if (parts.Length == 1 && parts[0].Length >= 2)
                return $"{parts[0][0]}{parts[0][1]}".ToUpper();
            else if (parts.Length == 1 && parts[0].Length == 1)
                return $"{parts[0][0]}".ToUpper();
            else
                return "??";
        }

        private void SetupRoleBasedNavigation()
        {
            var currentUser = UserSessionService.CurrentUser;
            if (currentUser == null) return;

            // Hide all navigation items first
            DashboardNav.IsVisible = true; // Dashboard is visible for all
            UsersNav.IsVisible = false;
            DriversNav.IsVisible = false;
            VehiclesNav.IsVisible = false;
            ClientsNav.IsVisible = false;
            TransactionsNav.IsVisible = false;

            // Show navigation items based on role
            switch (currentUser.Role)
            {
                case "Admin":
                    UsersNav.IsVisible = true;
                    DriversNav.IsVisible = true;
                    VehiclesNav.IsVisible = true;
                    ClientsNav.IsVisible = true;
                    TransactionsNav.IsVisible = true;
                    break;

                case "Staff":
                    ClientsNav.IsVisible = true;
                    TransactionsNav.IsVisible = true;
                    // Add accounting later if needed
                    break;

                case "Dispatcher":
                    DriversNav.IsVisible = true;
                    VehiclesNav.IsVisible = true;
                    // For now, Dispatcher uses MainLayoutPage too
                    // We'll filter their navigation items here
                    break;

                    // Add more roles as needed
            }
        }

        private void LoadDashboard()
        {
            // Load dashboard content after page is loaded
            this.Loaded += OnPageLoaded;

            // Also try immediately
            if (this.IsLoaded)
            {
                LoadDashboardNow();
            }
        }

        private void OnPageLoaded(object? sender, EventArgs e)
        {
            LoadDashboardNow();
            UpdateNavigationHighlight("Dashboard");
        }

        private void LoadDashboardNow()
        {
            Dispatcher.Dispatch(() =>
            {
                try
                {
                    ContentArea.Children.Clear();

                    // Create dashboard view with DatabaseService dependency
                    var databaseService = GetDatabaseService();
                    if (databaseService == null)
                    {
                        throw new InvalidOperationException("DatabaseService not found");
                    }

                    var viewModel = new DashboardViewModel(databaseService);
                    var dashboardView = new DashboardPage(viewModel);
                    ContentArea.Children.Add(dashboardView);

                    _currentView = dashboardView;
                    UpdateNavigationHighlight("Dashboard");
                }
                catch (Exception ex)
                {
                    ShowError($"Error loading dashboard: {ex.Message}");
                }
            });
        }

        private void OnDashboardTapped(object sender, EventArgs e)
        {
            LoadDashboardNow();
            UpdateNavigationHighlight("Dashboard");
        }

        private void OnUsersTapped(object sender, EventArgs e)
        {
            LoadManageUsers();
            UpdateNavigationHighlight("Users");
        }

        private void LoadManageUsers()
        {
            Dispatcher.Dispatch(() =>
            {
                try
                {
                    ContentArea.Children.Clear();

                    var databaseService = GetDatabaseService();
                    if (databaseService == null)
                    {
                        throw new InvalidOperationException("DatabaseService not found");
                    }

                    var viewModel = new ManageUsersViewModel(databaseService);
                    var manageUsersView = new ManageUsersPage(viewModel);

                    // Ensure the ContentView fills the available space
                    manageUsersView.HorizontalOptions = LayoutOptions.FillAndExpand;
                    manageUsersView.VerticalOptions = LayoutOptions.FillAndExpand;

                    ContentArea.Children.Add(manageUsersView);
                    _currentView = manageUsersView;
                    UpdateNavigationHighlight("Users");
                }
                catch (Exception ex)
                {
                    ShowError($"Error loading manage users: {ex.Message}");
                }
            });
        }

        private void OnDriversTapped(object sender, EventArgs e)
        {
            LoadManageDrivers();
            UpdateNavigationHighlight("Drivers");
        }

        private void LoadManageDrivers()
        {
            Dispatcher.Dispatch(() =>
            {
                try
                {
                    ContentArea.Children.Clear();

                    var databaseService = GetDatabaseService();
                    if (databaseService == null)
                    {
                        throw new InvalidOperationException("DatabaseService not found");
                    }

                    var viewModel = new ManageDriversViewModel(databaseService);
                    var manageDriversView = new ManageDriversPage(viewModel);

                    manageDriversView.HorizontalOptions = LayoutOptions.FillAndExpand;
                    manageDriversView.VerticalOptions = LayoutOptions.FillAndExpand;

                    ContentArea.Children.Add(manageDriversView);
                    _currentView = manageDriversView;
                    UpdateNavigationHighlight("Drivers");
                }
                catch (Exception ex)
                {
                    ShowError($"Error loading manage drivers: {ex.Message}");
                }
            });
        }

        private void OnVehiclesTapped(object sender, EventArgs e)
        {
            LoadManageVehicles();
            UpdateNavigationHighlight("Vehicles");
        }

        private void LoadManageVehicles()
        {
            Dispatcher.Dispatch(() =>
            {
                try
                {
                    ContentArea.Children.Clear();

                    var databaseService = GetDatabaseService();
                    if (databaseService == null)
                    {
                        throw new InvalidOperationException("DatabaseService not found");
                    }

                    var viewModel = new ManageVehiclesViewModel(databaseService);
                    var manageVehiclesView = new ManageVehiclesPage(viewModel);

                    manageVehiclesView.HorizontalOptions = LayoutOptions.FillAndExpand;
                    manageVehiclesView.VerticalOptions = LayoutOptions.FillAndExpand;

                    ContentArea.Children.Add(manageVehiclesView);
                    _currentView = manageVehiclesView;
                    UpdateNavigationHighlight("Vehicles");
                }
                catch (Exception ex)
                {
                    ShowError($"Error loading manage vehicles: {ex.Message}");
                }
            });
        }

        private void OnClientsTapped(object sender, EventArgs e)
        {
            LoadManageClients();
            UpdateNavigationHighlight("Clients");
        }

        private void LoadManageClients()
        {
            Dispatcher.Dispatch(() =>
            {
                try
                {
                    ContentArea.Children.Clear();

                    var databaseService = GetDatabaseService();
                    if (databaseService == null)
                    {
                        throw new InvalidOperationException("DatabaseService not found");
                    }

                    var viewModel = new ManageClientsViewModel(databaseService);
                    var manageClientsView = new ManageClientsPage(viewModel);

                    manageClientsView.HorizontalOptions = LayoutOptions.FillAndExpand;
                    manageClientsView.VerticalOptions = LayoutOptions.FillAndExpand;

                    ContentArea.Children.Add(manageClientsView);
                    _currentView = manageClientsView;
                    UpdateNavigationHighlight("Clients");
                }
                catch (Exception ex)
                {
                    ShowError($"Error loading manage clients: {ex.Message}");
                }
            });
        }

        private void OnTransactionsTapped(object sender, EventArgs e)
        {
            LoadManageTransactions();
            UpdateNavigationHighlight("Transactions");
        }

        private void LoadManageTransactions()
        {
            Dispatcher.Dispatch(() =>
            {
                try
                {
                    ContentArea.Children.Clear();

                    var databaseService = GetDatabaseService();
                    if (databaseService == null)
                    {
                        throw new InvalidOperationException("DatabaseService not found");
                    }

                    var viewModel = new ManageTransactionsViewModel(databaseService);
                    var manageTransactionsView = new ManageTransactionsPage(viewModel)
                    {
                        HorizontalOptions = LayoutOptions.FillAndExpand,
                        VerticalOptions = LayoutOptions.FillAndExpand
                    };

                    ContentArea.Children.Add(manageTransactionsView);
                    _currentView = manageTransactionsView;
                    UpdateNavigationHighlight("Transactions");
                }
                catch (Exception ex)
                {
                    ShowError($"Error loading transactions: {ex.Message}");
                }
            });
        }

        private DatabaseService? GetDatabaseService()
        {
            return Application.Current?.Handler?.MauiContext?.Services.GetService<DatabaseService>();
        }

        private void ShowError(string errorMessage)
        {
            ContentArea.Children.Clear();
            ContentArea.Children.Add(new Label
            {
                Text = errorMessage,
                FontSize = 12,
                TextColor = Colors.Red,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                Margin = new Thickness(20),
                HorizontalTextAlignment = TextAlignment.Center
            });
        }

        private void UpdateNavigationHighlight(string activeItem)
        {
            // Reset all navigation items
            DashboardNav.BackgroundColor = Color.FromArgb("#00000000");
            UsersNav.BackgroundColor = Color.FromArgb("#00000000");
            DriversNav.BackgroundColor = Color.FromArgb("#00000000");
            VehiclesNav.BackgroundColor = Color.FromArgb("#00000000");
            ClientsNav.BackgroundColor = Color.FromArgb("#00000000");
            TransactionsNav.BackgroundColor = Color.FromArgb("#00000000");

            // Update label styles for all items
            ResetLabelStyle(DashboardNav);
            ResetLabelStyle(UsersNav);
            ResetLabelStyle(DriversNav);
            ResetLabelStyle(VehiclesNav);
            ResetLabelStyle(ClientsNav);
            ResetLabelStyle(TransactionsNav);

            // Highlight active item
            switch (activeItem)
            {
                case "Dashboard":
                    DashboardNav.BackgroundColor = Color.FromArgb("#1A6F93");
                    SetActiveLabelStyle(DashboardNav);
                    break;
                case "Users":
                    UsersNav.BackgroundColor = Color.FromArgb("#1A6F93");
                    SetActiveLabelStyle(UsersNav);
                    break;
                case "Drivers":
                    DriversNav.BackgroundColor = Color.FromArgb("#1A6F93");
                    SetActiveLabelStyle(DriversNav);
                    break;
                case "Vehicles":
                    VehiclesNav.BackgroundColor = Color.FromArgb("#1A6F93");
                    SetActiveLabelStyle(VehiclesNav);
                    break;
                case "Clients":
                    ClientsNav.BackgroundColor = Color.FromArgb("#1A6F93");
                    SetActiveLabelStyle(ClientsNav);
                    break;
                case "Transactions":
                    TransactionsNav.BackgroundColor = Color.FromArgb("#1A6F93");
                    SetActiveLabelStyle(TransactionsNav);
                    break;
            }
        }

        private void ResetLabelStyle(Border navItem)
        {
            if (navItem.Content is HorizontalStackLayout layout)
            {
                if (layout.Children[1] is Label label)
                {
                    label.FontAttributes = FontAttributes.None;
                    label.FontFamily = "OpenSansRegular";
                }
            }
        }

        private void SetActiveLabelStyle(Border navItem)
        {
            if (navItem.Content is HorizontalStackLayout layout)
            {
                if (layout.Children[1] is Label label)
                {
                    label.FontAttributes = FontAttributes.Bold;
                    label.FontFamily = "OpenSansSemibold";
                }
            }
        }

        private async void OnSignOutClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Sign Out",
                "Are you sure you want to sign out?",
                "Yes", "No");

            if (confirm)
            {
                // Use the correct method name based on your UserSessionService
                // If you have UserSessionService.ClearCurrentUser(), use that
                // If you have UserSessionService.Clear(), use that
                UserSessionService.ClearCurrentUser(); // or UserSessionService.Clear();
                await Shell.Current.GoToAsync("//LoginPage");
            }
        }
    }
}