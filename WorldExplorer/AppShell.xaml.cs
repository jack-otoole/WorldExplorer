namespace WorldExplorer
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register other pages to Shell
            Routing.RegisterRoute(nameof(ListOfCountries), typeof(ListOfCountries));
        }
    }
}
