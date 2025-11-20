using BlueLineTransit_FinalProject.Views;
using BlueLineTransit_FinalProject.ViewModels;
using BlueLineTransit_FinalProject.Services;

namespace BlueLineTransit_FinalProject
{
    public partial class MainLayoutPage : ContentPage
    {
        private ContentView? _currentView;

        public MainLayoutPage()
        {
            InitializeComponent();
            LoadDashboard();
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
        }
        
        private void LoadDashboardNow()
        {
            Dispatcher.Dispatch(() =>
            {
                try
                {
                    ContentArea.Children.Clear();
                    
                    // Create dashboard view (now a ContentView, can be added directly to Grid)
                    var dashboardView = new Views.DashboardPage();
                    ContentArea.Children.Add(dashboardView);
                    
                    _currentView = dashboardView;
                    UpdateNavigationHighlight("Dashboard");
                }
                catch (Exception ex)
                {
                    ContentArea.Children.Clear();
                    ContentArea.Children.Add(new Label 
                    { 
                        Text = $"Error loading dashboard: {ex.Message}",
                        FontSize = 12,
                        TextColor = Colors.Red,
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center,
                        Margin = new Thickness(20),
                        HorizontalTextAlignment = TextAlignment.Center
                    });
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
                    
                    // Get services from DI container
                    var databaseService = Application.Current?.Handler?.MauiContext?.Services.GetService<Services.DatabaseService>();
                    if (databaseService == null)
                    {
                        throw new InvalidOperationException("DatabaseService not found");
                    }
                    
                    var viewModel = new ViewModels.ManageUsersViewModel(databaseService);
                    var manageUsersView = new Views.ManageUsersPage(viewModel);
                    
                    // Ensure the ContentView fills the available space
                    manageUsersView.HorizontalOptions = LayoutOptions.FillAndExpand;
                    manageUsersView.VerticalOptions = LayoutOptions.FillAndExpand;
                    
                    ContentArea.Children.Add(manageUsersView);
                    
                    _currentView = manageUsersView;
                }
                catch (Exception ex)
                {
                    ContentArea.Children.Clear();
                    ContentArea.Children.Add(new Label 
                    { 
                        Text = $"Error loading manage users: {ex.Message}",
                        FontSize = 12,
                        TextColor = Colors.Red,
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center,
                        Margin = new Thickness(20),
                        HorizontalTextAlignment = TextAlignment.Center
                    });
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
                    
                    // Get services from DI container
                    var databaseService = Application.Current?.Handler?.MauiContext?.Services.GetService<Services.DatabaseService>();
                    if (databaseService == null)
                    {
                        throw new InvalidOperationException("DatabaseService not found");
                    }
                    
                    var viewModel = new ViewModels.ManageDriversViewModel(databaseService);
                    var manageDriversView = new Views.ManageDriversPage(viewModel);
                    
                    // Ensure the ContentView fills the available space
                    manageDriversView.HorizontalOptions = LayoutOptions.FillAndExpand;
                    manageDriversView.VerticalOptions = LayoutOptions.FillAndExpand;
                    
                    ContentArea.Children.Add(manageDriversView);
                    
                    _currentView = manageDriversView;
                }
                catch (Exception ex)
                {
                    ContentArea.Children.Clear();
                    ContentArea.Children.Add(new Label 
                    { 
                        Text = $"Error loading manage drivers: {ex.Message}",
                        FontSize = 12,
                        TextColor = Colors.Red,
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center,
                        Margin = new Thickness(20),
                        HorizontalTextAlignment = TextAlignment.Center
                    });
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
                    
                    // Get services from DI container
                    var databaseService = Application.Current?.Handler?.MauiContext?.Services.GetService<Services.DatabaseService>();
                    if (databaseService == null)
                    {
                        throw new InvalidOperationException("DatabaseService not found");
                    }
                    
                    var viewModel = new ViewModels.ManageVehiclesViewModel(databaseService);
                    var manageVehiclesView = new Views.ManageVehiclesPage(viewModel);
                    
                    // Ensure the ContentView fills the available space
                    manageVehiclesView.HorizontalOptions = LayoutOptions.FillAndExpand;
                    manageVehiclesView.VerticalOptions = LayoutOptions.FillAndExpand;
                    
                    ContentArea.Children.Add(manageVehiclesView);
                    
                    _currentView = manageVehiclesView;
                }
                catch (Exception ex)
                {
                    ContentArea.Children.Clear();
                    ContentArea.Children.Add(new Label 
                    { 
                        Text = $"Error loading manage vehicles: {ex.Message}",
                        FontSize = 12,
                        TextColor = Colors.Red,
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center,
                        Margin = new Thickness(20),
                        HorizontalTextAlignment = TextAlignment.Center
                    });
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
                    
                    // Get services from DI container
                    var databaseService = Application.Current?.Handler?.MauiContext?.Services.GetService<Services.DatabaseService>();
                    if (databaseService == null)
                    {
                        throw new InvalidOperationException("DatabaseService not found");
                    }
                    
                    var viewModel = new ViewModels.ManageClientsViewModel(databaseService);
                    var manageClientsView = new Views.ManageClientsPage(viewModel);
                    
                    // Ensure the ContentView fills the available space
                    manageClientsView.HorizontalOptions = LayoutOptions.FillAndExpand;
                    manageClientsView.VerticalOptions = LayoutOptions.FillAndExpand;
                    
                    ContentArea.Children.Add(manageClientsView);
                    
                    _currentView = manageClientsView;
                }
                catch (Exception ex)
                {
                    ContentArea.Children.Clear();
                    ContentArea.Children.Add(new Label 
                    { 
                        Text = $"Error loading manage clients: {ex.Message}",
                        FontSize = 12,
                        TextColor = Colors.Red,
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center,
                        Margin = new Thickness(20),
                        HorizontalTextAlignment = TextAlignment.Center
                    });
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

                    var databaseService = Application.Current?.Handler?.MauiContext?.Services.GetService<Services.DatabaseService>();
                    if (databaseService == null)
                    {
                        throw new InvalidOperationException("DatabaseService not found");
                    }

                    var viewModel = new ViewModels.ManageTransactionsViewModel(databaseService);
                    var manageTransactionsView = new Views.ManageTransactionsPage(viewModel)
                    {
                        HorizontalOptions = LayoutOptions.FillAndExpand,
                        VerticalOptions = LayoutOptions.FillAndExpand
                    };

                    ContentArea.Children.Add(manageTransactionsView);
                    _currentView = manageTransactionsView;
                }
                catch (Exception ex)
                {
                    ContentArea.Children.Clear();
                    ContentArea.Children.Add(new Label
                    {
                        Text = $"Error loading transactions: {ex.Message}",
                        FontSize = 12,
                        TextColor = Colors.Red,
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center,
                        Margin = new Thickness(20),
                        HorizontalTextAlignment = TextAlignment.Center
                    });
                }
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

            // Highlight active item
            switch (activeItem)
            {
                case "Dashboard":
                    DashboardNav.BackgroundColor = Color.FromArgb("#3B82F6");
                    break;
                case "Users":
                    UsersNav.BackgroundColor = Color.FromArgb("#3B82F6");
                    break;
                case "Drivers":
                    DriversNav.BackgroundColor = Color.FromArgb("#3B82F6");
                    break;
                case "Vehicles":
                    VehiclesNav.BackgroundColor = Color.FromArgb("#3B82F6");
                    break;
                case "Clients":
                    ClientsNav.BackgroundColor = Color.FromArgb("#3B82F6");
                    break;
                case "Transactions":
                    TransactionsNav.BackgroundColor = Color.FromArgb("#3B82F6");
                    break;
            }
        }

        private async void OnSignOutClicked(object sender, EventArgs e)
        {
            UserSessionService.Clear();
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}

