namespace WorldExplorer
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register other pages to Shell
            Routing.RegisterRoute(nameof(ListOfCountries), typeof(ListOfCountries));
            Routing.RegisterRoute(nameof(CompareCountries), typeof(CompareCountries));
            Routing.RegisterRoute(nameof(FavouriteCountries), typeof(FavouriteCountries));
            Routing.RegisterRoute(nameof(CountryQuiz), typeof(CountryQuiz));
            Routing.RegisterRoute(nameof(Settings), typeof(Settings));
        }
    }
}