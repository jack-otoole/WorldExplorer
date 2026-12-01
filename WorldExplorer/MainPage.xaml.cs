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

        // When a button calling this method is clicked it should navigate to ListOfCountries.xaml
        async void OnNavigateButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ListOfCountries());
        }

        // When the back button is clicked this page should pop back up
        async void OnBackButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}