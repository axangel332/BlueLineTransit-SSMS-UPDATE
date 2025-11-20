using BlueLineTransit_FinalProject.ViewModels;

namespace BlueLineTransit_FinalProject
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage(LoginViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}

