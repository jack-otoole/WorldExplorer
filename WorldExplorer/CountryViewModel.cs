using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace WorldExplorer
{
    public class CountryViewModel : INotifyPropertyChanged
    {
        // Create PropertyChangedEventHandler and HttpClient objects
        public event PropertyChangedEventHandler PropertyChanged;
        private static readonly HttpClient _httpClient = new HttpClient();

        // Create string LibraryUrl and Command LoadLibraryCommand
        private const string LibraryUrl = "https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json";
        public Command LoadLibraryCommand { get; }

        // Create properties using private variables and public getters and setters
        private bool _isLoading = true;
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (_isLoading != value)
                {
                    _isLoading = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _errorMessage = "";
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (_errorMessage != value)
                {
                    _errorMessage = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _apiText = "";
        public string ApiText
        {
            get => _apiText;
            set
            {
                if (_apiText != value)
                {
                    _apiText = value;
                    OnPropertyChanged();
                }
            }
        }

        // CountryViewModel constructor
        public CountryViewModel()
        {
            LoadLibraryCommand = new Command(async () => await LoadLibraryAsync(LibraryUrl, "Countries"));
        }

        // OnPropertyChanged method
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // async LoadLibraryAsync method
        private async Task LoadLibraryAsync(string url, string libraryName)
        {
            // Set default values for the properties
            IsLoading = true;
            ErrorMessage = "";
            ApiText = "";

            // Using 'try' to prevent the program from crashing when an internet connection can not be found
            try
            {
                string fileName = Path.Combine(FileSystem.Current.AppDataDirectory, libraryName + ".json");

                // Use file if it exists
                if (File.Exists(fileName))
                {
                    string text = await File.ReadAllTextAsync(fileName);
                }
                else
                {
                    // _httpClient should send HTTP GET request
                    using var response = await _httpClient.GetAsync(url);

                    // Check that this response was successful
                    if (response.IsSuccessStatusCode)
                    {
                        string text = await response.Content.ReadAsStringAsync();

                        // Create local cache of the downloaded file
                        await File.WriteAllTextAsync(fileName, text);
                    }
                }
            }
            catch (Exception error)
            {
                ErrorMessage = error.Message;
                return;
            }
            finally
            {
                // This should always run before everything else
                IsLoading = false;
            }
        }
    }
}