using BlueLineTransit_FinalProject.ViewModels;
using BlueLineTransit_FinalProject.Services;
using Microsoft.Maui.ApplicationModel;

namespace BlueLineTransit_FinalProject.Views
{
    public partial class ManageVehiclesPage : ContentView
    {
        private ManageVehiclesViewModel? _viewModel;

        public ManageVehiclesPage(ManageVehiclesViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
            _viewModel = viewModel;
        }

        private void OnAddModalBackgroundTapped(object sender, EventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.CloseAddVehicleModalCommand.Execute(null);
            }
        }

        private void OnEditModalBackgroundTapped(object sender, EventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.CloseEditModalCommand.Execute(null);
            }
        }

        private void OnDeleteModalBackgroundTapped(object sender, EventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.CancelDeleteCommand.Execute(null);
            }
        }

        private void OnSuccessModalBackgroundTapped(object sender, EventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.IsSuccessModalVisible = false;
            }
        }

        private void OnEditVehicleClicked(object sender, EventArgs e)
        {
            if (_viewModel == null) return;

            Models.Vehicle? vehicle = null;

            // Try to get Vehicle from CommandParameter first
            if (sender is ImageButton button)
            {
                vehicle = button.CommandParameter as Models.Vehicle;
            }

            // Fallback: Get from visual tree (parent Grid's BindingContext)
            if (vehicle == null && sender is VisualElement element)
            {
                var parent = element.Parent; // HorizontalStackLayout
                if (parent != null)
                {
                    var grid = parent.Parent as Grid; // Grid with Vehicle BindingContext
                    if (grid != null && grid.BindingContext is Models.Vehicle vehicleFromGrid)
                    {
                        vehicle = vehicleFromGrid;
                    }
                }
            }

            if (vehicle != null)
            {
                _viewModel.EditVehicleCommand(vehicle);
            }
        }

        private void OnDeleteVehicleClicked(object sender, EventArgs e)
        {
            if (_viewModel == null) return;

            Models.Vehicle? vehicle = null;

            // Try to get Vehicle from CommandParameter first
            if (sender is ImageButton button)
            {
                vehicle = button.CommandParameter as Models.Vehicle;
            }

            // Fallback: Get from visual tree (parent Grid's BindingContext)
            if (vehicle == null && sender is VisualElement element)
            {
                var parent = element.Parent; // HorizontalStackLayout
                if (parent != null)
                {
                    var grid = parent.Parent as Grid; // Grid with Vehicle BindingContext
                    if (grid != null && grid.BindingContext is Models.Vehicle vehicleFromGrid)
                    {
                        vehicle = vehicleFromGrid;
                    }
                }
            }

            if (vehicle != null)
            {
                _viewModel.ShowDeleteConfirmModalCommand(vehicle);
            }
        }
    }
}

