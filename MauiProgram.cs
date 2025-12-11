using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using BlueLineTransit_FinalProject.ViewModels;
using BlueLineTransit_FinalProject.Views;
using BlueLineTransit_FinalProject.Services;

namespace BlueLineTransit_FinalProject
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Register services
            builder.Services.AddSingleton<DatabaseService>();

            // Register pages and viewmodels
            builder.Services.AddTransient<MainLayoutPage>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<DispatcherPanelPage>(); // Add this
            builder.Services.AddTransient<ManageUsersPage>();
            builder.Services.AddTransient<ManageDriversPage>();
            builder.Services.AddTransient<ManageVehiclesPage>();
            builder.Services.AddTransient<ManageClientsPage>();
            builder.Services.AddTransient<ManageTransactionsPage>();

            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<DispatcherPanelViewModel>(); // Add this
            builder.Services.AddTransient<ManageUsersViewModel>();
            builder.Services.AddTransient<ManageDriversViewModel>();
            builder.Services.AddTransient<ManageVehiclesViewModel>();
            builder.Services.AddTransient<ManageClientsViewModel>();
            builder.Services.AddTransient<ManageTransactionsViewModel>();

            return builder.Build();
        }
    }
}