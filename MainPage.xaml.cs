using WeatherStation.Models;
using WeatherStation.Services;

namespace WeatherStation
{
    public partial class MainPage : ContentPage
    {
        private WeatherService _weatherService = new WeatherService();
        private FavouritesService _favouritesService = new FavouritesService();
        private List<Place> _places = new List<Place>();
        private List<string> _favourites = new List<string>();

        public MainPage()
        {
            InitializeComponent();
            // Added the places and their position
            _places.Add(new Place { Name = "Galway", Latitude = 53.27, Longitude = -9.05 });
            _places.Add(new Place { Name = "Dublin", Latitude = 53.35, Longitude = -6.26 });
            _places.Add(new Place { Name = "Athlone", Latitude = 53.42, Longitude = -7.94 });
            _places.Add(new Place { Name = "Cork", Latitude = 51.90, Longitude = -8.47 });
            _places.Add(new Place { Name = "London", Latitude = 51.51, Longitude = -0.13 });

            // Put each place's name into the dropdown
            foreach (Place place in _places)
            {
                PlacePicker.Items.Add(place.Name);
            }

            // Load the saved favourites and put them in the favourites dropdown
            _favourites = _favouritesService.LoadFavourites();
            ShowFavourites();

            // Open on the place the user looked at last time (Galway the first time).
            // IndexOf finds where that name is in the dropdown (-1 if it's not there)
            string lastPlace = Preferences.Default.Get("LastPlace", "Galway");
            int index = PlacePicker.Items.IndexOf(lastPlace);
            if (index == -1)
                index = 0;

            // Changing the dropdown also loads the weather (see OnShowWeather)
            PlacePicker.SelectedIndex = index;
        }

        // Runs when a place is picked in the dropdown, or Refresh is pressed
        private async void OnShowWeather(object? sender, EventArgs e)
        {
            // -1 means nothing is picked
            if (PlacePicker.SelectedIndex == -1)
            {
                TemperatureLabel.Text = "Please choose a place first.";
                return;
            }

            // The picked name is at the same position in the list
            Place selectedPlace = _places[PlacePicker.SelectedIndex];

            // Remember this place for next time the app opens
            Preferences.Default.Set("LastPlace", selectedPlace.Name);

            UpdateFavouriteButton();

            TemperatureLabel.Text = "Loading...";
            ConditionLabel.Text = "";
            WindLabel.Text = "";
            UpdatedLabel.Text = "";
            ForecastTitleLabel.Text = "";
            ForecastList.ItemsSource = null;

            // Read the units the user picked on the Settings page
            string tempUnit = Preferences.Default.Get("TempUnit", "celsius");
            string windUnit = Preferences.Default.Get("WindUnit", "kmh");

            string tempSymbol = "°C";
            if (tempUnit == "fahrenheit")
                tempSymbol = "°F";

            string windSymbol = "km/h";
            if (windUnit == "mph")
                windSymbol = "mph";

            CachedWeather? result = await _weatherService.GetWeatherAsync(selectedPlace, tempUnit, windUnit);

            // Show a message if we got nothing back
            if (result == null || result.Weather == null || result.Weather.current == null)
            {
                TemperatureLabel.Text = "Couldn't get the weather. Check your internet.";
                return;
            }

            WeatherResponse weather = result.Weather;

            // Show when this weather was downloaded
            UpdatedLabel.Text = "Updated " + result.SavedAt.ToString("dd/MM HH:mm");

            TemperatureLabel.Text = selectedPlace.Name + ": " + weather.current.temperature_2m + " " + tempSymbol;
            WindLabel.Text = "Wind: " + weather.current.wind_speed_10m + " " + windSymbol;

            // Turn the weather code number into an icon and words
            int? code = weather.current.weather_code;
            ConditionLabel.Text = WeatherCodes.GetIcon(code) + " " + WeatherCodes.GetDescription(code);

            // Show a message if the forecast part is missing
            if (weather.daily == null
                || weather.daily.time == null
                || weather.daily.temperature_2m_max == null
                || weather.daily.temperature_2m_min == null
                || weather.daily.precipitation_probability_max == null
                || weather.daily.weather_code == null)
            {
                ForecastTitleLabel.Text = "No forecast available.";
                return;
            }

            // Make one ForecastDay (one row) for each day
            List<ForecastDay> days = new List<ForecastDay>();

            for (int i = 0; i < weather.daily.time.Count; i++)
            {
                ForecastDay day = new ForecastDay();
                day.Date = weather.daily.time[i];
                day.Icon = WeatherCodes.GetIcon(weather.daily.weather_code[i]);
                day.High = "High " + weather.daily.temperature_2m_max[i] + " " + tempSymbol;
                day.Low = "Low " + weather.daily.temperature_2m_min[i] + " " + tempSymbol;
                day.Rain = "Rain " + weather.daily.precipitation_probability_max[i] + "%";
                days.Add(day);
            }

            // Show the rows in the list on screen
            ForecastTitleLabel.Text = "Next 7 days";
            ForecastList.ItemsSource = days;
        }

        // Adds the current place to favourites, or removes it if it's already there
        private void OnFavouriteClicked(object? sender, EventArgs e)
        {
            if (PlacePicker.SelectedIndex == -1)
                return;

            string name = _places[PlacePicker.SelectedIndex].Name;

            if (_favourites.Contains(name))
                _favourites.Remove(name);
            else
                _favourites.Add(name);

            _favouritesService.SaveFavourites(_favourites);
            UpdateFavouriteButton();
            ShowFavourites();
        }

        // Runs when a place is picked in the favourites dropdown
        private void OnFavouritePicked(object? sender, EventArgs e)
        {
            if (FavouritesPicker.SelectedIndex == -1)
                return;

            string name = FavouritesPicker.Items[FavouritesPicker.SelectedIndex];

            // Pick the same place in the main dropdown, which loads its weather
            PlacePicker.SelectedIndex = PlacePicker.Items.IndexOf(name);

            // Clear the favourites dropdown so the same one can be picked again
            FavouritesPicker.SelectedIndex = -1;
        }

        // Makes the star button say "Add" or "Remove"
        private void UpdateFavouriteButton()
        {
            string name = _places[PlacePicker.SelectedIndex].Name;

            if (_favourites.Contains(name))
                FavouriteButton.Text = "★ Remove from favourites";
            else
                FavouriteButton.Text = "☆ Add to favourites";
        }

        // Fills the favourites dropdown with the saved names
        private void ShowFavourites()
        {
            FavouritesPicker.Items.Clear();

            foreach (string name in _favourites)
            {
                FavouritesPicker.Items.Add(name);
            }
        }
    }
}
