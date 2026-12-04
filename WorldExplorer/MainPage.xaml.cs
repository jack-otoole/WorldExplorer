namespace WorldExplorer
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        // Create CountryViewModel object
        private CountryViewModel _viewModel = new CountryViewModel();

        // Create methods that redirect to other pages in the program
        // When a button calling this method is clicked it should navigate to ListOfCountries.xaml
        async void ListOfCountriesButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ListOfCountries());
        }
        async void CompareCountriesButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CompareCountries());
        }
        async void FavouriteCountriesButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new FavouriteCountries());
        }
        async void CountryQuizButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CountryQuiz());
        }
        async void SettingsButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Settings());
        }

        // When the back button is clicked this page should pop back up
        async void OnBackButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}