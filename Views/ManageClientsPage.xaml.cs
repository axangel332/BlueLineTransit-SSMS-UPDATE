using BlueLineTransit_FinalProject.ViewModels;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using System;

namespace BlueLineTransit_FinalProject.Views
{
    public partial class ManageClientsPage : ContentView
    {
        private ManageClientsViewModel? _viewModel;

        public ManageClientsPage(ManageClientsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
            _viewModel = viewModel;
        }

        private void OnAddModalBackgroundTapped(object sender, TappedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.CloseAddClientModalCommand.Execute(null);
            }
        }

        private void OnEditModalBackgroundTapped(object sender, TappedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.CloseEditModalCommand.Execute(null);
            }
        }

        private void OnDeleteModalBackgroundTapped(object sender, TappedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.CancelDeleteCommand.Execute(null);
            }
        }

        private void OnSuccessModalBackgroundTapped(object sender, TappedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.IsSuccessModalVisible = false;
            }
        }

        private void OnEditClientClicked(object sender, EventArgs e)
        {
            if (_viewModel == null) return;

            Models.Client? client = null;

            if (sender is ImageButton button)
            {
                client = button.CommandParameter as Models.Client;
            }

            if (client != null)
            {
                _viewModel.EditClientCommand(client);
            }
        }

        private void OnDeleteClientClicked(object sender, EventArgs e)
        {
            if (_viewModel == null) return;

            Models.Client? client = null;

            if (sender is ImageButton button)
            {
                client = button.CommandParameter as Models.Client;
            }

            if (client != null)
            {
                _viewModel.ShowDeleteConfirmModalCommand(client);
            }
        }
    }
}

