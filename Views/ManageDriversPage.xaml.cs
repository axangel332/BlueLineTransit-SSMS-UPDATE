using BlueLineTransit_FinalProject.ViewModels;
using BlueLineTransit_FinalProject.Services;
using Microsoft.Maui.ApplicationModel;

namespace BlueLineTransit_FinalProject.Views
{
    public partial class ManageDriversPage : ContentView
    {
        private ManageDriversViewModel? _viewModel;

        public ManageDriversPage(ManageDriversViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
            _viewModel = viewModel;
        }

        private void OnAddModalBackgroundTapped(object sender, EventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.CloseAddDriverModalCommand.Execute(null);
            }
        }

        private void OnEditModalBackgroundTapped(object sender, EventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.CloseEditModalCommand.Execute(null);
            }
        }

        private void OnArchiveModalBackgroundTapped(object sender, EventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.CancelArchiveCommand.Execute(null);
            }
        }

        private void OnSuccessModalBackgroundTapped(object sender, EventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.IsSuccessModalVisible = false;
            }
        }

        private void OnEditDriverClicked(object sender, EventArgs e)
        {
            if (_viewModel == null) return;

            Models.Driver? driver = null;

            // Try to get Driver from CommandParameter first
            if (sender is ImageButton button)
            {
                driver = button.CommandParameter as Models.Driver;
            }

            // Fallback: Get from visual tree (parent Grid's BindingContext)
            if (driver == null && sender is VisualElement element)
            {
                var parent = element.Parent; // HorizontalStackLayout
                if (parent != null)
                {
                    var grid = parent.Parent as Grid; // Grid with Driver BindingContext
                    if (grid != null && grid.BindingContext is Models.Driver driverFromGrid)
                    {
                        driver = driverFromGrid;
                    }
                }
            }

            if (driver != null)
            {
                _viewModel.EditDriverCommand(driver);
            }
        }

        private void OnArchiveDriverClicked(object sender, EventArgs e)
        {
            if (_viewModel == null) return;

            Models.Driver? driver = null;

            // Try to get Driver from CommandParameter first
            if (sender is ImageButton button)
            {
                driver = button.CommandParameter as Models.Driver;
            }

            // Fallback: Get from visual tree (parent Grid's BindingContext)
            if (driver == null && sender is VisualElement element)
            {
                var parent = element.Parent; // HorizontalStackLayout
                if (parent != null)
                {
                    var grid = parent.Parent as Grid; // Grid with Driver BindingContext
                    if (grid != null && grid.BindingContext is Models.Driver driverFromGrid)
                    {
                        driver = driverFromGrid;
                    }
                }
            }

            if (driver != null)
            {
                _viewModel.ShowArchiveConfirmModalCommand(driver);
            }
        }
    }
}

