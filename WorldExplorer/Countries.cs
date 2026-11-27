// This class will represent data taken from an external JSON country list
// Source: https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json

namespace WorldExplorer
{
    public class Name
    {
        public string common { get; set; }
        public string official { get; set; }
    }

    public class Flags
    {
        public string png { get; set; }
        public string svg { get; set; }
    }

    public class Currencies
    {
        public string code { get; set; }
        public string name { get; set; }
        public string symbol { get; set; }
    }

    public class Countries
    {
        public string cca2 { get; set; }
        public string cca3 { get; set; }
        public Name name { get; set; }
        public List<string> capital { get; set; }
        public string region { get; set; }
        public string subregion { get; set; }
        public string population { get; set; }
        public int area { get; set; }
        public Flags flags { get; set; }
        public List<string> languages { get; set; }
        public List<Currencies> currencies { get; set; }
        public List<string> borders { get; set; }
        public List<string> continents { get; set; }
        public List<int> latlng { get; set; }
        public bool landlocked { get; set; }
        public bool sovereign { get; set; }
        public bool unMember { get; set; }
    }
}