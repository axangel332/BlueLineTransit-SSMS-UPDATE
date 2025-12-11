using BlueLineTransit_FinalProject.Views;
using BlueLineTransit_FinalProject.ViewModels;
using BlueLineTransit_FinalProject.Services;
using Microsoft.Maui.Controls;
using BlueLineTransit_FinalProject.Models;
using Microsoft.Maui.Controls.Shapes;

namespace BlueLineTransit_FinalProject
{
    public partial class DispatcherPanelPage : ContentPage
    {
        private ContentView? _currentView;
        private DatabaseService? _databaseService;

        public DispatcherPanelPage()
        {
            InitializeComponent();
            InitializeUserInfo();
            LoadDispatcherPanelNow();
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

        private void LoadDispatcherPanelNow()
        {
            Dispatcher.Dispatch(() =>
            {
                try
                {
                    ContentArea.Children.Clear();

                    // Get database service
                    _databaseService = GetDatabaseService();
                    if (_databaseService == null)
                    {
                        throw new InvalidOperationException("DatabaseService not found");
                    }

                    // Create the viewmodel for DispatcherPanel
                    var dispatcherPanelViewModel = new DispatcherPanelViewModel(_databaseService);

                    // Create the actual dispatcher content VIEW
                    var dispatcherContentView = CreateDispatcherContentView(dispatcherPanelViewModel);

                    // Add it to the content area
                    ContentArea.Children.Add(dispatcherContentView);

                    _currentView = dispatcherContentView;
                    UpdateNavigationHighlight("DispatchOrders");
                }
                catch (Exception ex)
                {
                    ShowError($"Error loading dispatcher panel: {ex.Message}");
                }
            });
        }

        private ContentView CreateDispatcherContentView(DispatcherPanelViewModel viewModel)
        {
            // Create a Grid that will hold both the scrollable content AND the modals as overlays
            var mainGrid = new Grid
            {
                HorizontalOptions = LayoutOptions.FillAndExpand,
                VerticalOptions = LayoutOptions.FillAndExpand,
                BackgroundColor = Color.FromArgb("#F5F5F5")
            };

            // Create the scrollable content area
            var scrollView = new ScrollView
            {
                HorizontalOptions = LayoutOptions.FillAndExpand,
                VerticalOptions = LayoutOptions.FillAndExpand
            };

            // Main content container
            var mainLayout = new VerticalStackLayout
            {
                Spacing = 24,
                Padding = new Thickness(24),
                BackgroundColor = Color.FromArgb("#F5F5F5")
            };

            // Add header
            mainLayout.Children.Add(new Label
            {
                Text = "Dispatcher Dashboard",
                FontSize = 28,
                FontAttributes = FontAttributes.Bold,
                TextColor = Colors.Black
            });

            // Create stats grid    
            var statsGrid = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }
                },
                ColumnSpacing = 16
            };

            // Add stat cards
            AddStatCard(statsGrid, 0, "Pending Orders", viewModel.PendingOrdersCount.ToString(), "Awaiting dispatch", "Pending", viewModel);
            AddStatCard(statsGrid, 1, "In Transit", viewModel.InTransitOrdersCount.ToString(), "Currently active", "InTransit", viewModel);
            AddStatCard(statsGrid, 2, "Completed Today", viewModel.CompletedTodayCount.ToString(), "Successful deliveries", "Completed", viewModel);
            AddStatCard(statsGrid, 3, "Pending Cancellation", viewModel.PendingCancellationCount.ToString(), "Require review", "PendingCancellation", viewModel);

            mainLayout.Children.Add(statsGrid);

            // Add search and filter section
            var searchGrid = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = GridLength.Auto }
                },
                ColumnSpacing = 16
            };

            // Search entry
            var searchEntry = new Entry
            {
                Placeholder = "Search orders by ID, client, or destination...",
                BackgroundColor = Colors.White,
                TextColor = Colors.Black,
                FontSize = 14,
                HeightRequest = 44,
                Margin = new Thickness(0, 0, 0, 0)
            };

            // Bind search query
            searchEntry.SetBinding(Entry.TextProperty, new Binding(nameof(viewModel.SearchQuery),
                source: viewModel, mode: BindingMode.TwoWay));

            searchGrid.Add(searchEntry, 0, 0);

            // Refresh button
            var refreshButton = new Button
            {
                Text = "🔄 Refresh",
                BackgroundColor = Color.FromArgb("#0066CC"),
                TextColor = Colors.White,
                CornerRadius = 8,
                HeightRequest = 44,
                WidthRequest = 120
            };

            refreshButton.SetBinding(Button.CommandProperty, new Binding(nameof(viewModel.LoadDispatchDataCommand),
                source: viewModel));

            searchGrid.Add(refreshButton, 1, 0);
            mainLayout.Children.Add(searchGrid);

            // Add tabs for order filtering
            var tabsLayout = new HorizontalStackLayout
            {
                Spacing = 8
            };

            var tabs = new Dictionary<string, string>
            {
                { "Active", "Active Orders" },
                { "Completed", "Completed" },
                { "PendingCancellation", "Pending Cancellation" },
                { "ApprovedCancellation", "Approved Cancellations" }
            };

            foreach (var tab in tabs)
            {
                var tabButton = new Button
                {
                    Text = tab.Value,
                    BackgroundColor = viewModel.SelectedOrdersTab == tab.Key ?
                        Color.FromArgb("#0066CC") : Colors.Transparent,
                    TextColor = viewModel.SelectedOrdersTab == tab.Key ?
                        Colors.White : Colors.Black,
                    CornerRadius = 20,
                    HeightRequest = 36,
                    Padding = new Thickness(20, 0)
                };

                tabButton.Clicked += (s, e) =>
                {
                    viewModel.SelectedOrdersTab = tab.Key;
                    // Update all button colors
                    foreach (var child in tabsLayout.Children)
                    {
                        if (child is Button btn)
                        {
                            btn.BackgroundColor = btn == tabButton ?
                                Color.FromArgb("#0066CC") : Colors.Transparent;
                            btn.TextColor = btn == tabButton ? Colors.White : Colors.Black;
                        }
                    }
                };

                tabsLayout.Children.Add(tabButton);
            }

            mainLayout.Children.Add(tabsLayout);

            // Create orders table header
            var tableHeader = CreateTableHeader();
            mainLayout.Children.Add(tableHeader);

            // Create orders table
            var ordersCollectionView = new CollectionView
            {
                ItemsSource = viewModel.VisibleOrders,
                ItemsLayout = new LinearItemsLayout(ItemsLayoutOrientation.Vertical)
                {
                    ItemSpacing = 0
                },
                SelectionMode = SelectionMode.None,
                EmptyView = new Label
                {
                    Text = viewModel.EmptyStateMessage,
                    FontSize = 14,
                    TextColor = Colors.Gray,
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center,
                    Margin = new Thickness(0, 40)
                }
            };

            // Define item template
            ordersCollectionView.ItemTemplate = new DataTemplate(() =>
            {
                // Create the order row
                var border = new Border
                {
                    StrokeThickness = 0,
                    Padding = new Thickness(16),
                    BackgroundColor = Colors.White
                };

                var grid = new Grid
                {
                    ColumnDefinitions =
                    {
                        new ColumnDefinition { Width = new GridLength(100) },
                        new ColumnDefinition { Width = new GridLength(150) },
                        new ColumnDefinition { Width = new GridLength(120) },
                        new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                        new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                        new ColumnDefinition { Width = new GridLength(120) },
                        new ColumnDefinition { Width = new GridLength(100) },
                        new ColumnDefinition { Width = new GridLength(100) }
                    },
                    RowSpacing = 4
                };

                // Order ID
                var orderIdLabel = new Label
                {
                    FontSize = 13,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Colors.Black,
                    VerticalOptions = LayoutOptions.Center
                };
                orderIdLabel.SetBinding(Label.TextProperty, nameof(DispatchOrderDisplay.OrderId));
                grid.Add(orderIdLabel, 0, 0);

                // Client info
                var clientStack = new VerticalStackLayout { Spacing = 2, VerticalOptions = LayoutOptions.Center };
                var clientNameLabel = new Label
                {
                    FontSize = 13,
                    TextColor = Colors.Black
                };
                clientNameLabel.SetBinding(Label.TextProperty, nameof(DispatchOrderDisplay.ClientName));

                var clientPhoneLabel = new Label
                {
                    FontSize = 11,
                    TextColor = Colors.Gray
                };
                clientPhoneLabel.SetBinding(Label.TextProperty, nameof(DispatchOrderDisplay.ClientPhone));

                clientStack.Children.Add(clientNameLabel);
                clientStack.Children.Add(clientPhoneLabel);
                grid.Add(clientStack, 1, 0);

                // Service type badge
                var serviceBadge = new Border
                {
                    BackgroundColor = Color.FromArgb("#F4F4F6"),
                    StrokeThickness = 0,
                    StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(6) },
                    Padding = new Thickness(6, 2),
                    HorizontalOptions = LayoutOptions.Start,
                    VerticalOptions = LayoutOptions.Center
                };

                var serviceLabel = new Label
                {
                    FontSize = 11,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Colors.Black
                };
                serviceLabel.SetBinding(Label.TextProperty, nameof(DispatchOrderDisplay.ServiceType));
                serviceBadge.Content = serviceLabel;
                grid.Add(serviceBadge, 2, 0);

                // Route info
                var routeStack = new VerticalStackLayout { Spacing = 2, VerticalOptions = LayoutOptions.Center };
                var fromLabel = new Label
                {
                    FontSize = 12,
                    TextColor = Colors.Black,
                    LineBreakMode = LineBreakMode.TailTruncation
                };
                fromLabel.SetBinding(Label.TextProperty, nameof(DispatchOrderDisplay.RouteFrom));

                var toLabel = new Label
                {
                    FontSize = 12,
                    TextColor = Colors.Gray,
                    LineBreakMode = LineBreakMode.TailTruncation
                };
                toLabel.SetBinding(Label.TextProperty, nameof(DispatchOrderDisplay.RouteTo));

                routeStack.Children.Add(fromLabel);
                routeStack.Children.Add(toLabel);
                grid.Add(routeStack, 3, 0);

                // Cargo summary
                var cargoLabel = new Label
                {
                    FontSize = 12,
                    TextColor = Colors.Gray,
                    VerticalOptions = LayoutOptions.Center
                };
                cargoLabel.SetBinding(Label.TextProperty, nameof(DispatchOrderDisplay.CargoSummary));
                grid.Add(cargoLabel, 4, 0);

                // Scheduled date
                var dateLabel = new Label
                {
                    FontSize = 12,
                    TextColor = Colors.Gray,
                    VerticalOptions = LayoutOptions.Center
                };
                dateLabel.SetBinding(Label.TextProperty, nameof(DispatchOrderDisplay.ScheduledDisplay));
                grid.Add(dateLabel, 5, 0);

                // Driver
                var driverLabel = new Label
                {
                    FontSize = 12,
                    VerticalOptions = LayoutOptions.Center
                };
                driverLabel.SetBinding(Label.TextProperty, nameof(DispatchOrderDisplay.Driver));
                driverLabel.SetBinding(Label.TextColorProperty, nameof(DispatchOrderDisplay.DriverTextColor));
                grid.Add(driverLabel, 6, 0);

                // Actions
                var actionsStack = new HorizontalStackLayout { Spacing = 8, VerticalOptions = LayoutOptions.Center };

                var dispatchButton = new Button
                {
                    Text = "Dispatch",
                    BackgroundColor = Color.FromArgb("#0066CC"),
                    TextColor = Colors.White,
                    FontSize = 11,
                    CornerRadius = 6,
                    HeightRequest = 30,
                    WidthRequest = 80
                };
                dispatchButton.SetBinding(Button.IsVisibleProperty, nameof(DispatchOrderDisplay.CanDispatch));
                dispatchButton.SetBinding(Button.CommandProperty, new Binding(nameof(viewModel.OpenDispatchModalCommand), source: viewModel));
                dispatchButton.SetBinding(Button.CommandParameterProperty, ".");

                var completeButton = new Button
                {
                    Text = "Complete",
                    BackgroundColor = Color.FromArgb("#059669"),
                    TextColor = Colors.White,
                    FontSize = 11,
                    CornerRadius = 6,
                    HeightRequest = 30,
                    WidthRequest = 80
                };
                completeButton.SetBinding(Button.IsVisibleProperty, nameof(DispatchOrderDisplay.CanComplete));
                completeButton.SetBinding(Button.CommandProperty, new Binding(nameof(viewModel.MarkCompleteCommand), source: viewModel));
                completeButton.SetBinding(Button.CommandParameterProperty, ".");

                actionsStack.Children.Add(dispatchButton);
                actionsStack.Children.Add(completeButton);
                grid.Add(actionsStack, 7, 0);

                border.Content = grid;
                return border;
            });

            mainLayout.Children.Add(ordersCollectionView);
            scrollView.Content = mainLayout;

            // Add scroll view to main grid
            mainGrid.Children.Add(scrollView);

            // Create modals as overlays
            var dispatchModal = CreateDispatchModal(viewModel);
            var orderDetailsModal = CreateOrderDetailsModal(viewModel);

            // Add modals to main grid (they will overlay on top)
            mainGrid.Children.Add(dispatchModal);
            mainGrid.Children.Add(orderDetailsModal);

            // Create the content view
            var contentView = new ContentView
            {
                Content = mainGrid,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                VerticalOptions = LayoutOptions.FillAndExpand
            };

            // Set binding context
            contentView.BindingContext = viewModel;

            return contentView;
        }

        private Border CreateDispatchModal(DispatcherPanelViewModel viewModel)
        {
            var modal = new Border
            {
                BackgroundColor = Colors.Transparent,
                IsVisible = false,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                VerticalOptions = LayoutOptions.FillAndExpand,
                ZIndex = 9999
            };
            modal.SetBinding(Border.IsVisibleProperty, new Binding(nameof(viewModel.IsDispatchModalVisible), source: viewModel));

            var overlay = new Grid
            {
                BackgroundColor = Color.FromArgb("#80000000"),
                HorizontalOptions = LayoutOptions.FillAndExpand,
                VerticalOptions = LayoutOptions.FillAndExpand
            };

            var modalContent = new Border
            {
                BackgroundColor = Colors.White,
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(16) },
                WidthRequest = 500,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                Padding = new Thickness(0),
                InputTransparent = false // This allows clicks inside the modal
            };

            // Add shadow
            var shadow = new Shadow
            {
                Brush = Color.FromArgb("#000000"),
                Offset = new Point(0, 8),
                Radius = 24,
                Opacity = 0.3f
            };
            modalContent.Shadow = shadow;

            // Track whether click is inside modal
            bool isClickInsideModal = false;

            // Add tap gesture to close modal when clicking outside
            var overlayTapGesture = new TapGestureRecognizer();
            overlayTapGesture.Tapped += (s, e) =>
            {
                if (!isClickInsideModal)
                {
                    viewModel.CloseDispatchModal();
                }
                // Reset for next click
                isClickInsideModal = false;
            };
            overlay.GestureRecognizers.Add(overlayTapGesture);

            // Track clicks inside modal
            var modalTapGesture = new TapGestureRecognizer();
            modalTapGesture.Tapped += (s, e) =>
            {
                // Mark that click was inside modal
                isClickInsideModal = true;
            };
            modalContent.GestureRecognizers.Add(modalTapGesture);

            var grid = new Grid
            {
                RowDefinitions =
        {
            new RowDefinition { Height = GridLength.Auto },
            new RowDefinition { Height = GridLength.Star }
        }
            };

            // Modal Header
            var headerBorder = new Border
            {
                BackgroundColor = Color.FromArgb("#1A6F93"),
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(16, 16, 0, 0) },
                Padding = new Thickness(25, 20)
            };

            var headerGrid = new Grid
            {
                ColumnDefinitions =
        {
            new ColumnDefinition { Width = GridLength.Star },
            new ColumnDefinition { Width = GridLength.Auto }
        }
            };

            var headerLabel = new Label
            {
                Text = "Dispatch Order",
                FontSize = 22,
                FontAttributes = FontAttributes.Bold,
                TextColor = Colors.White,
                FontFamily = "OpenSansSemibold",
                VerticalOptions = LayoutOptions.Center
            };
            headerGrid.Add(headerLabel, 0, 0);

            var closeButton = new Border
            {
                BackgroundColor = Colors.Transparent,
                StrokeThickness = 1,
                Stroke = Colors.White,
                StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(20) },
                WidthRequest = 40,
                HeightRequest = 40,
                Padding = new Thickness(0)
            };

            var closeGesture = new TapGestureRecognizer();
            closeGesture.Tapped += (s, e) =>
            {
                viewModel.CloseDispatchModal();
                // Mark as inside click so overlay doesn't also trigger
                isClickInsideModal = true;
            };
            closeButton.GestureRecognizers.Add(closeGesture);

            var closeLabel = new Label
            {
                Text = "✕",
                FontSize = 18,
                TextColor = Colors.White,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };
            closeButton.Content = closeLabel;
            headerGrid.Add(closeButton, 1, 0);

            headerBorder.Content = headerGrid;
            grid.Add(headerBorder, 0, 0);

            // Modal Content
            var scrollView = new ScrollView
            {
                VerticalOptions = LayoutOptions.FillAndExpand,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                InputTransparent = false
            };

            var modalLayout = new VerticalStackLayout
            {
                Spacing = 20,
                Padding = new Thickness(30),
                InputTransparent = false
            };

            // Order Info
            var orderInfoLabel = new Label
            {
                Text = "Order Information",
                FontSize = 18,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#1F2937"),
                HorizontalOptions = LayoutOptions.Start
            };
            modalLayout.Children.Add(orderInfoLabel);

            var orderGrid = new Grid
            {
                ColumnDefinitions =
        {
            new ColumnDefinition { Width = new GridLength(120) },
            new ColumnDefinition { Width = GridLength.Star }
        },
                RowDefinitions =
        {
            new RowDefinition { Height = GridLength.Auto },
            new RowDefinition { Height = GridLength.Auto },
            new RowDefinition { Height = GridLength.Auto },
            new RowDefinition { Height = GridLength.Auto },
            new RowDefinition { Height = GridLength.Auto }
        },
                RowSpacing = 12,
                ColumnSpacing = 16
            };

            // Driver Selection
            var driverSection = new VerticalStackLayout { Spacing = 8 };
            driverSection.Children.Add(new Label
            {
                Text = "Select Driver",
                FontSize = 16,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#1F2937"),
                HorizontalOptions = LayoutOptions.Start
            });

            var driverPicker = new Picker
            {
                Title = "Choose a driver",
                BackgroundColor = Colors.White,
                TextColor = Colors.Black,
                FontSize = 0,
                HeightRequest = 0,
                Margin = new Thickness(0, 0, 0, 0),
                InputTransparent = false 
            };

            driverPicker.SetBinding(Picker.ItemsSourceProperty,
                new Binding(nameof(viewModel.AvailableDrivers), source: viewModel));
            driverPicker.SetBinding(Picker.SelectedItemProperty,
                new Binding(nameof(viewModel.SelectedDriver), source: viewModel, mode: BindingMode.TwoWay));

            // Prevent picker from triggering overlay close
            driverPicker.Focused += (s, e) => isClickInsideModal = true;
            driverPicker.Unfocused += (s, e) => isClickInsideModal = true;

            driverSection.Children.Add(driverPicker);

            // Selected Driver Display
            var selectedDriverLabel = new Label
            {
                FontSize = 14,
                TextColor = Color.FromArgb("#059669"),
                Margin = new Thickness(0, 0, 0, 0),
                IsVisible = false
            };
            selectedDriverLabel.SetBinding(Label.TextProperty,
                new Binding(nameof(viewModel.SelectedDriver), source: viewModel,
                converter: new SelectedItemConverter()));
            selectedDriverLabel.SetBinding(Label.IsVisibleProperty,
                new Binding(nameof(viewModel.SelectedDriver), source: viewModel,
                converter: new IsNotNullOrEmptyConverter()));
            driverSection.Children.Add(selectedDriverLabel);

            modalLayout.Children.Add(driverSection);

            // Vehicle Selection
            var vehicleSection = new VerticalStackLayout { Spacing = 8 };
            vehicleSection.Children.Add(new Label
            {
                Text = "Select Vehicle",
                FontSize = 16,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#1F2937"),
                HorizontalOptions = LayoutOptions.Start
            });

            var vehiclePicker = new Picker
            {
                Title = "Choose a vehicle",
                BackgroundColor = Colors.White,
                TextColor = Colors.Black,
                FontSize = 0,
                HeightRequest = 0,
                Margin = new Thickness(0, 0, 0, 0),
                InputTransparent = false
            };

            vehiclePicker.SetBinding(Picker.ItemsSourceProperty,
                new Binding(nameof(viewModel.AvailableVehicles), source: viewModel));
            vehiclePicker.SetBinding(Picker.SelectedItemProperty,
                new Binding(nameof(viewModel.SelectedVehicle), source: viewModel, mode: BindingMode.TwoWay));

            // Prevent picker from triggering overlay close
            vehiclePicker.Focused += (s, e) => isClickInsideModal = true;
            vehiclePicker.Unfocused += (s, e) => isClickInsideModal = true;

            vehicleSection.Children.Add(vehiclePicker);

            // Selected Vehicle Display
            var selectedVehicleLabel = new Label
            {
                FontSize = 14,
                TextColor = Color.FromArgb("#059669"),
                Margin = new Thickness(0, 8, 0, 0),
                IsVisible = false
            };
            selectedVehicleLabel.SetBinding(Label.TextProperty,
                new Binding(nameof(viewModel.SelectedVehicle), source: viewModel,
                converter: new SelectedItemConverter()));
            selectedVehicleLabel.SetBinding(Label.IsVisibleProperty,
                new Binding(nameof(viewModel.SelectedVehicle), source: viewModel,
                converter: new IsNotNullOrEmptyConverter()));
            vehicleSection.Children.Add(selectedVehicleLabel);

            modalLayout.Children.Add(vehicleSection);

            // Route Selection
            var routeSection = new VerticalStackLayout { Spacing = 8 };
            routeSection.Children.Add(new Label
            {
                Text = "Select Route",
                FontSize = 15,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#1F2937"),
                HorizontalOptions = LayoutOptions.Start
            });

            var routePicker = new Picker
            {
                Title = "Choose a route",
                BackgroundColor = Colors.White,
                TextColor = Colors.Black,
                FontSize = 0,
                HeightRequest = 0,
                Margin = new Thickness(0, 0, 0, 0),
                InputTransparent = false
            };

            routePicker.SetBinding(Picker.ItemsSourceProperty,
                new Binding(nameof(viewModel.AvailableRoutes), source: viewModel));
            routePicker.SetBinding(Picker.SelectedItemProperty,
                new Binding(nameof(viewModel.SelectedRoute), source: viewModel, mode: BindingMode.TwoWay));

            // Prevent picker from triggering overlay close
            routePicker.Focused += (s, e) => isClickInsideModal = true;
            routePicker.Unfocused += (s, e) => isClickInsideModal = true;

            routeSection.Children.Add(routePicker);

            // Selected Route Display
            var selectedRouteLabel = new Label
            {
                FontSize = 14,
                TextColor = Color.FromArgb("#059669"),
                Margin = new Thickness(0, 8, 0, 0),
                IsVisible = false
            };
            selectedRouteLabel.SetBinding(Label.TextProperty,
                new Binding(nameof(viewModel.SelectedRoute), source: viewModel));
            selectedRouteLabel.SetBinding(Label.IsVisibleProperty,
                new Binding(nameof(viewModel.SelectedRoute), source: viewModel,
                converter: new IsNotNullOrEmptyConverter()));
            routeSection.Children.Add(selectedRouteLabel);

            modalLayout.Children.Add(routeSection);

            // Action Buttons
            var buttonGrid = new Grid
            {
                ColumnDefinitions =
        {
            new ColumnDefinition { Width = GridLength.Star },
            new ColumnDefinition { Width = GridLength.Star }
        },
                ColumnSpacing = 15,
                Margin = new Thickness(0, 30, 0, 0)
            };

            var cancelButton = new Button
            {
                Text = "Cancel",
                BackgroundColor = Color.FromArgb("#F3F4F6"),
                TextColor = Color.FromArgb("#374151"),
                FontSize = 16,
                FontAttributes = FontAttributes.Bold,
                FontFamily = "OpenSansSemibold",
                CornerRadius = 8,
                HeightRequest = 50
            };
            cancelButton.Clicked += (s, e) =>
            {
                viewModel.CloseDispatchModal();
                isClickInsideModal = true;
            };
            buttonGrid.Add(cancelButton, 0, 0);

            var dispatchButton = new Button
            {
                Text = "Dispatch Order",
                BackgroundColor = Color.FromArgb("#1A6F93"),
                TextColor = Colors.White,
                FontSize = 16,
                FontAttributes = FontAttributes.Bold,
                FontFamily = "OpenSansSemibold",
                CornerRadius = 8,
                HeightRequest = 50
            };
            dispatchButton.SetBinding(Button.IsEnabledProperty,
                new Binding(nameof(viewModel.IsDispatchActionEnabled), source: viewModel));
            dispatchButton.Clicked += async (s, e) =>
            {
                if (viewModel.SelectedDispatchOrder == null)
                {
                    await DisplayAlert("Error", "No order selected", "OK");
                    return;
                }

                var result = await viewModel.ConfirmDispatchAssignment();
                if (!string.IsNullOrEmpty(result))
                {
                    await DisplayAlert("Success", result, "OK");
                }
                else
                {
                    await DisplayAlert("Error", "Failed to dispatch order", "OK");
                }
                isClickInsideModal = true;
            };
            buttonGrid.Add(dispatchButton, 1, 0);

            modalLayout.Children.Add(buttonGrid);

            scrollView.Content = modalLayout;
            grid.Add(scrollView, 0, 1);
            modalContent.Content = grid;
            overlay.Children.Add(modalContent);
            modal.Content = overlay;

            return modal;
        }

        private Border CreateOrderDetailsModal(DispatcherPanelViewModel viewModel)
        {
            var modal = new Border
            {
                BackgroundColor = Colors.Transparent,
                IsVisible = false,
                HorizontalOptions = LayoutOptions.FillAndExpand,
                VerticalOptions = LayoutOptions.FillAndExpand,
                ZIndex = 1000
            };
            modal.SetBinding(Border.IsVisibleProperty,
                new Binding(nameof(viewModel.IsOrderDetailsModalVisible), source: viewModel));

            var overlay = new Grid
            {
                BackgroundColor = Color.FromArgb("#80000000"),
                HorizontalOptions = LayoutOptions.FillAndExpand,
                VerticalOptions = LayoutOptions.FillAndExpand
            };

            var modalContent = new Border
            {
                BackgroundColor = Colors.White,
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(16) },
                WidthRequest = 600,
                HeightRequest = 500,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                Padding = new Thickness(30)
            };

            var modalLayout = new VerticalStackLayout
            {
                Spacing = 15
            };

            // Header
            modalLayout.Children.Add(new Label
            {
                Text = "Order Details",
                FontSize = 22,
                FontAttributes = FontAttributes.Bold,
                TextColor = Colors.Black,
                HorizontalOptions = LayoutOptions.Center
            });

            // Order details grid
            var detailsGrid = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(150) },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }
                },
                RowDefinitions =
                {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto }
                },
                RowSpacing = 10,
                ColumnSpacing = 10
            };

            AddDetailRow(detailsGrid, 0, "Order ID:", new Binding(nameof(viewModel.SelectedOrderDetails.OrderId)));
            AddDetailRow(detailsGrid, 1, "Client:", new Binding(nameof(viewModel.SelectedOrderDetails.ClientName)));
            AddDetailRow(detailsGrid, 2, "Phone:", new Binding(nameof(viewModel.SelectedOrderDetails.ClientPhone)));
            AddDetailRow(detailsGrid, 3, "Service:", new Binding(nameof(viewModel.SelectedOrderDetails.ServiceType)));
            AddDetailRow(detailsGrid, 4, "From:", new Binding(nameof(viewModel.SelectedOrderDetails.Origin)));
            AddDetailRow(detailsGrid, 5, "To:", new Binding(nameof(viewModel.SelectedOrderDetails.Destination)));
            AddDetailRow(detailsGrid, 6, "Cargo:", new Binding(nameof(viewModel.SelectedOrderDetails.CargoSummary)));
            AddDetailRow(detailsGrid, 7, "Status:", new Binding(nameof(viewModel.SelectedOrderDetails.Status)));

            modalLayout.Children.Add(detailsGrid);

            // Close button
            var closeButton = new Button
            {
                Text = "Close",
                BackgroundColor = Color.FromArgb("#0066CC"),
                TextColor = Colors.White,
                HorizontalOptions = LayoutOptions.Center,
                Margin = new Thickness(0, 20, 0, 0),
                WidthRequest = 120,
                HeightRequest = 50
            };
            closeButton.Clicked += (s, e) => viewModel.CloseOrderDetailsModal();
            modalLayout.Children.Add(closeButton);

            modalContent.Content = modalLayout;
            overlay.Children.Add(modalContent);
            modal.Content = overlay;

            return modal;
        }

        private void AddDetailRow(Grid grid, int row, string label, Binding valueBinding)
        {
            var labelControl = new Label
            {
                Text = label,
                FontSize = 14,
                FontAttributes = FontAttributes.Bold,
                TextColor = Colors.Gray
            };
            grid.Add(labelControl, 0, row);

            var valueControl = new Label
            {
                FontSize = 14,
                TextColor = Colors.Black
            };
            valueControl.SetBinding(Label.TextProperty, valueBinding);
            grid.Add(valueControl, 1, row);
        }

        private void AddStatCard(Grid grid, int column, string title, string value, string description, string statType, DispatcherPanelViewModel viewModel)
        {
            var border = new Border
            {
                BackgroundColor = Colors.White,
                StrokeThickness = 1,
                Stroke = Color.FromArgb("#E5E7EB"),
                StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(12) },
                Padding = new Thickness(20)
            };

            // Make the stat card clickable
            var tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += (s, e) =>
            {
                // Handle the click based on stat type
                switch (statType)
                {
                    case "Pending":
                        viewModel.SelectedOrdersTab = "Active";
                        viewModel.SearchQuery = "";
                        break;
                    case "InTransit":
                        viewModel.SelectedOrdersTab = "Active";
                        viewModel.SearchQuery = "";
                        break;
                    case "Completed":
                        viewModel.SelectedOrdersTab = "Completed";
                        viewModel.SearchQuery = "";
                        break;
                    case "PendingCancellation":
                        viewModel.SelectedOrdersTab = "PendingCancellation";
                        viewModel.SearchQuery = "";
                        break;
                }

                // Update tab buttons to reflect the change
                var tabsLayout = border.Parent?.Parent?.Parent as VerticalStackLayout;
                if (tabsLayout != null && tabsLayout.Children.Count > 2)
                {
                    // Find the tabs layout (it's the 3rd child in mainLayout)
                    var horizontalStack = tabsLayout.Children[2] as HorizontalStackLayout;
                    if (horizontalStack != null)
                    {
                        foreach (var child in horizontalStack.Children)
                        {
                            if (child is Button btn)
                            {
                                var btnText = btn.Text.ToLower();
                                var isActive = statType switch
                                {
                                    "Pending" or "InTransit" => btnText.Contains("active"),
                                    "Completed" => btnText.Contains("completed"),
                                    "PendingCancellation" => btnText.Contains("pending cancellation"),
                                    _ => false
                                };

                                btn.BackgroundColor = isActive ? Color.FromArgb("#0066CC") : Colors.Transparent;
                                btn.TextColor = isActive ? Colors.White : Colors.Black;
                            }
                        }
                    }
                }
            };
            border.GestureRecognizers.Add(tapGesture);

            var stack = new VerticalStackLayout { Spacing = 8 };

            // Title with icon
            var titleLayout = new HorizontalStackLayout
            {
                Spacing = 6,
                VerticalOptions = LayoutOptions.Center
            };

            string icon = statType switch
            {
                "Pending" => "⏱️",
                "InTransit" => "🚚",
                "Completed" => "✅",
                "PendingCancellation" => "⚠️",
                _ => "📊"
            };

            titleLayout.Children.Add(new Label
            {
                Text = icon,
                FontSize = 12
            });

            titleLayout.Children.Add(new Label
            {
                Text = title,
                FontSize = 12,
                TextColor = Color.FromArgb("#6B7280"),
                VerticalOptions = LayoutOptions.Center
            });
            stack.Children.Add(titleLayout);

            // Value (with binding)
            var valueLabel = new Label
            {
                FontSize = 32,
                FontAttributes = FontAttributes.Bold,
                TextColor = statType switch
                {
                    "Pending" => Color.FromArgb("#1D4ED8"), // Blue
                    "InTransit" => Color.FromArgb("#7C3AED"), // Purple
                    "Completed" => Color.FromArgb("#059669"), // Green
                    "PendingCancellation" => Color.FromArgb("#DC2626"), // Red
                    _ => Color.FromArgb("#1F2937") // Default
                }
            };

            // Bind value to ViewModel property
            switch (statType)
            {
                case "Pending":
                    valueLabel.SetBinding(Label.TextProperty,
                        new Binding(nameof(viewModel.PendingOrdersCount),
                        source: viewModel,
                        stringFormat: "{0}"));
                    break;
                case "InTransit":
                    valueLabel.SetBinding(Label.TextProperty,
                        new Binding(nameof(viewModel.InTransitOrdersCount),
                        source: viewModel,
                        stringFormat: "{0}"));
                    break;
                case "Completed":
                    valueLabel.SetBinding(Label.TextProperty,
                        new Binding(nameof(viewModel.CompletedTodayCount),
                        source: viewModel,
                        stringFormat: "{0}"));
                    break;
                case "PendingCancellation":
                    valueLabel.SetBinding(Label.TextProperty,
                        new Binding(nameof(viewModel.PendingCancellationCount),
                        source: viewModel,
                        stringFormat: "{0}"));
                    break;
            }

            stack.Children.Add(valueLabel);

            // Description with click indicator
            var descLayout = new HorizontalStackLayout
            {
                Spacing = 6,
                VerticalOptions = LayoutOptions.Center
            };

            descLayout.Children.Add(new Label
            {
                Text = description,
                FontSize = 12,
                TextColor = Color.FromArgb("#6B7280"),
                VerticalOptions = LayoutOptions.Center
            });

            // Add click indicator
            descLayout.Children.Add(new Label
            {
                Text = "👉",
                FontSize = 10,
                TextColor = Color.FromArgb("#9CA3AF"),
                VerticalOptions = LayoutOptions.Center,
                Opacity = 0.7
            });

            stack.Children.Add(descLayout);

            border.Content = stack;
            grid.Add(border, column, 0);
        }

        private Border CreateTableHeader()
        {
            var border = new Border
            {
                BackgroundColor = Colors.White,
                StrokeThickness = 1,
                Stroke = Color.FromArgb("#E5E7EB"),
                StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(12, 12, 0, 0) },
                Padding = new Thickness(16),
                Margin = new Thickness(0, 0, 0, -1)
            };

            var grid = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(100) },
                    new ColumnDefinition { Width = new GridLength(150) },
                    new ColumnDefinition { Width = new GridLength(120) },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = new GridLength(120) },
                    new ColumnDefinition { Width = new GridLength(100) },
                    new ColumnDefinition { Width = new GridLength(100) }
                },
                BackgroundColor = Color.FromArgb("#F9FAFB")
            };

            // Header labels
            var headers = new[] { "ORDER ID", "CLIENT", "SERVICE", "ROUTE", "CARGO", "SCHEDULED", "DRIVER", "ACTIONS" };

            for (int i = 0; i < headers.Length; i++)
            {
                var headerLabel = new Label
                {
                    Text = headers[i],
                    FontSize = 11,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Color.FromArgb("#6B7280"),
                    VerticalOptions = LayoutOptions.Center
                };
                grid.Add(headerLabel, i, 0);
            }

            border.Content = grid;
            return border;
        }

        private void OnDispatchOrdersTapped(object sender, EventArgs e)
        {
            LoadDispatcherPanelNow();
            UpdateNavigationHighlight("DispatchOrders");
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

                    _databaseService ??= GetDatabaseService();
                    if (_databaseService == null)
                    {
                        throw new InvalidOperationException("DatabaseService not found");
                    }

                    var viewModel = new ManageDriversViewModel(_databaseService);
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

                    _databaseService ??= GetDatabaseService();
                    if (_databaseService == null)
                    {
                        throw new InvalidOperationException("DatabaseService not found");
                    }

                    var viewModel = new ManageVehiclesViewModel(_databaseService);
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
            DispatchOrdersNav.BackgroundColor = Color.FromArgb("#00000000");
            DriversNav.BackgroundColor = Color.FromArgb("#00000000");
            VehiclesNav.BackgroundColor = Color.FromArgb("#00000000");

            // Reset label styles
            DispatchOrdersLabel.FontAttributes = FontAttributes.None;
            DispatchOrdersLabel.FontFamily = "OpenSansRegular";

            DriversLabel.FontAttributes = FontAttributes.None;
            DriversLabel.FontFamily = "OpenSansRegular";

            VehiclesLabel.FontAttributes = FontAttributes.None;
            VehiclesLabel.FontFamily = "OpenSansRegular";

            // Highlight active item
            switch (activeItem)
            {
                case "DispatchOrders":
                    DispatchOrdersNav.BackgroundColor = Color.FromArgb("#1A6F93");
                    DispatchOrdersLabel.FontAttributes = FontAttributes.Bold;
                    DispatchOrdersLabel.FontFamily = "OpenSansSemibold";
                    break;
                case "Drivers":
                    DriversNav.BackgroundColor = Color.FromArgb("#1A6F93");
                    DriversLabel.FontAttributes = FontAttributes.Bold;
                    DriversLabel.FontFamily = "OpenSansSemibold";
                    break;
                case "Vehicles":
                    VehiclesNav.BackgroundColor = Color.FromArgb("#1A6F93");
                    VehiclesLabel.FontAttributes = FontAttributes.Bold;
                    VehiclesLabel.FontFamily = "OpenSansSemibold";
                    break;
            }
        }

        private async void OnSignOutClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Sign Out",
                "Are you sure you want to sign out?",
                "Yes", "No");

            if (confirm)
            {
                UserSessionService.ClearCurrentUser();
                await Shell.Current.GoToAsync("//LoginPage");
            }
        }
    }

    // Converter classes
    public class FuncConverter<TFrom> : IValueConverter
    {
        public Func<TFrom, object> ConvertFunc { get; set; }

        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is TFrom typedValue)
            {
                return ConvertFunc?.Invoke(typedValue);
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class StringFuncConverter : IValueConverter
    {
        public Func<string, string> ConvertFunc { get; set; }

        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is string stringValue)
            {
                return ConvertFunc?.Invoke(stringValue);
            }
            return "Select";
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class SafeOrderIdConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value == null)
                return "Order #N/A";

            return $"Order #{value}";
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class NullToDefaultStringConverter : IValueConverter
    {
        public string DefaultValue { get; set; } = string.Empty;

        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value == null)
                return DefaultValue;

            if (value is string stringValue)
            {
                return string.IsNullOrWhiteSpace(stringValue) ? DefaultValue : stringValue;
            }

            return value.ToString() ?? DefaultValue;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class SelectedItemConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is string selectedValue && !string.IsNullOrWhiteSpace(selectedValue))
            {
                return $"Selected: {selectedValue}";
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class IsNotNullOrEmptyConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is string stringValue)
            {
                return !string.IsNullOrWhiteSpace(stringValue);
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}   