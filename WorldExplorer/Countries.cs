// This class will represent data taken from an external JSON country list
// Source: https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json

using System.Text.Json.Serialization;

namespace WorldExplorer
{
    public class Name
    {
        //JsonPropertyName allows the class to fetch JSON items regardless of naming convention
        [JsonPropertyName("common")]
        public string Common { get; set; }

        [JsonPropertyName("official")]
        public string Official { get; set; }
    }

    public class Flags
    {
        [JsonPropertyName("png")]
        public string PNG { get; set; }

        [JsonPropertyName("svg")]
        public string SVG { get; set; }
    }

    public class Currencies
    {
        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("symbol")]
        public string Symbol { get; set; }
    }

    public class Countries
    {
        [JsonPropertyName("cca2")]
        public string CCA2 { get; set; }

        [JsonPropertyName("cca3")]
        public string CCA3 { get; set; }

        [JsonPropertyName("name")]
        public Name Name { get; set; }

        [JsonPropertyName("capital")]
        public List<string> Capital { get; set; }

        [JsonPropertyName("region")]
        public string Region { get; set; }

        [JsonPropertyName("subregion")]
        public string Subregion { get; set; }

        [JsonPropertyName("population")]
        public string Population { get; set; }

        [JsonPropertyName("area")]
        public int Area { get; set; }

        [JsonPropertyName("flags")]
        public Flags Flags { get; set; }

        [JsonPropertyName("languages")]
        public List<string> Languages { get; set; }

        [JsonPropertyName("currencies")]
        public List<Currencies> Currencies { get; set; }

        [JsonPropertyName("borders")]
        public List<string> Borders { get; set; }

        [JsonPropertyName("continents")]
        public List<string> Continents { get; set; }

        [JsonPropertyName("latlng")]
        public List<int> Latlng { get; set; }

        [JsonPropertyName("landlocked")]
        public bool Landlocked { get; set; }

        [JsonPropertyName("sovereign")]
        public bool Sovereign { get; set; }

        [JsonPropertyName("unMember")]
        public bool UNMember { get; set; }
    }
}