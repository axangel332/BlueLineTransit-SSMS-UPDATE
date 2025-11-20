using BlueLineTransit_FinalProject.ViewModels;
using BlueLineTransit_FinalProject.Services;
using Microsoft.Maui.ApplicationModel;

namespace BlueLineTransit_FinalProject.Views
{
    public partial class ManageUsersPage : ContentView
    {
        private ManageUsersViewModel? _viewModel;

        public ManageUsersPage(ManageUsersViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
            _viewModel = viewModel;
        }

        private void OnModalBackgroundTapped(object sender, EventArgs e)
        {
            // Close modal when clicking the background
            if (_viewModel != null)
            {
                _viewModel.CloseEditModalCommand.Execute(null);
            }
        }

        private void OnArchiveModalBackgroundTapped(object sender, EventArgs e)
        {
            // Close archive confirmation modal when clicking the background
            if (_viewModel != null)
            {
                _viewModel.CancelArchiveCommand.Execute(null);
            }
        }

        // These methods are no longer needed - we're using Commands now
        // Keeping them for reference but they won't be called

        private void OnSuccessModalBackgroundTapped(object sender, EventArgs e)
        {
            // Close success modal when clicking the background
            if (_viewModel != null)
            {
                _viewModel.IsSuccessModalVisible = false;
            }
        }

        private void OnEditUserClicked(object sender, EventArgs e)
        {
            if (_viewModel == null) return;

            Models.User? user = null;

            // Try to get User from CommandParameter first
            if (sender is ImageButton button)
            {
                user = button.CommandParameter as Models.User;
            }

            // Fallback: Get from visual tree (parent Grid's BindingContext)
            if (user == null && sender is VisualElement element)
            {
                var parent = element.Parent; // HorizontalStackLayout
                if (parent != null)
                {
                    var grid = parent.Parent as Grid; // Grid with User BindingContext
                    if (grid != null && grid.BindingContext is Models.User userFromGrid)
                    {
                        user = userFromGrid;
                    }
                }
            }

            if (user != null)
            {
                _viewModel.EditUserCommand(user);
            }
        }

        private void OnArchiveUserClicked(object sender, EventArgs e)
        {
            if (_viewModel == null) return;

            Models.User? user = null;

            // Try to get User from CommandParameter first
            if (sender is ImageButton button)
            {
                user = button.CommandParameter as Models.User;
            }

            // Fallback: Get from visual tree (parent Grid's BindingContext)
            if (user == null && sender is VisualElement element)
            {
                var parent = element.Parent; // HorizontalStackLayout
                if (parent != null)
                {
                    var grid = parent.Parent as Grid; // Grid with User BindingContext
                    if (grid != null && grid.BindingContext is Models.User userFromGrid)
                    {
                        user = userFromGrid;
                    }
                }
            }

            if (user != null)
            {
                _viewModel.ShowArchiveConfirmModalCommand(user);
            }
        }
    }
}

