namespace BlueLineTransit_FinalProject
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            // Register routes
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(MainLayoutPage), typeof(MainLayoutPage));
            
            // Set initial route to LoginPage
            CurrentItem = Items[0];
        }
    }
}
