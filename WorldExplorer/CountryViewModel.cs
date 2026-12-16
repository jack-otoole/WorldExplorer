using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace WorldExplorer
{
    public class CountryViewModel : INotifyPropertyChanged
    {
        // Create PropertyChangedEventHandler object
        public event PropertyChangedEventHandler PropertyChanged;

        // Create HttpClient and JsonSerializerOptions objects
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _serializerOptions;

        // Create properties using private variables and public getters and setters
        private ObservableCollection<Countries> _countryList = new();
        public ObservableCollection<Countries> CountryList
        {
            get => _countryList;
            set
            {
                if (_countryList != value)
                {
                    _countryList = value;
                    OnPropertyChanged();
                }
            }
        }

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
            // Declare _httpClient and _serializerOptions
            _httpClient = new HttpClient();
            _serializerOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        // OnPropertyChanged method
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // async LoadLibraryAsync method
        private async Task LoadLibraryAsync(string libraryName)
        {
            //Create URL string
            string url = "https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json";

            // Set default values for the properties
            IsLoading = true;
            ErrorMessage = "";
            ApiText = "";

            // Using try/catch to prevent the program from crashing when an internet connection can not be found
            try
            {
                string fileName = Path.Combine(FileSystem.Current.AppDataDirectory, "Countries.json");

                // Use file if it exists
                if (File.Exists(fileName))
                {
                    string text = await File.ReadAllTextAsync(fileName);
                    CountryList = JsonSerializer.Deserialize<ObservableCollection<Countries>>(text);
                }
                else
                {
                    // _httpClient should send HTTP GET request
                    using var response = await _httpClient.GetAsync(url);

                    // Check that this response was successful
                    if (response.IsSuccessStatusCode)
                    {
                        string text = await response.Content.ReadAsStringAsync();
                        CountryList = JsonSerializer.Deserialize<ObservableCollection<Countries>>(text);

                        // Create local cache of the downloaded file
                        await File.WriteAllTextAsync(fileName, text);
                    }
                }
            }
            catch(Exception error)
            {
                // Throw error message
                ErrorMessage = error.Message;
                return;
            }
            finally
            {
                // This should always run before everything else
                IsLoading = false;
            }
        }

        // async SaveLibraryAsync method
        private async Task SaveLibraryAsync()
        {
            string fileName = Path.Combine(FileSystem.Current.AppDataDirectory, "Countries.json");
            string json = JsonSerializer.Serialize(CountryList);

            // Replaces the cached JSON with an updated version
            await File.WriteAllTextAsync(fileName, json);
        }
    }
}