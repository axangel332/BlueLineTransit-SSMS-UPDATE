using BlueLineTransit_FinalProject.ViewModels;

namespace BlueLineTransit_FinalProject.Views
{
    public partial class ManageTransactionsPage : ContentView
    {
        public ManageTransactionsPage(ManageTransactionsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}

