using WeatherStation.Models;
using WeatherStation.Services;

namespace WeatherStation
{
    public partial class MainPage : ContentPage
    {
        private WeatherService _weatherService = new WeatherService();
        private FavouritesService _favouritesService = new FavouritesService();
        private List<Place> _places = PlaceList.GetAll();
        private List<string> _favourites = new List<string>();

        public MainPage()
        {
            InitializeComponent();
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

        // Runs every time this page comes on screen
        protected override void OnAppearing()
        {
            base.OnAppearing();
            ShowHeaderImage();

            // Reload the weather too, in case the units were changed in Settings
            // (this runs the same method as the Refresh button)
            OnShowWeather(this, EventArgs.Empty);
        }

        // Shows the user's photo at the top, or hides it if there isn't one
        private void ShowHeaderImage()
        {
            string? path = CustomImageService.GetImagePath();

            if (path == null)
            {
                HeaderImage.IsVisible = false;
                return;
            }

            HeaderImage.Source = ImageSource.FromFile(path);
            HeaderImage.IsVisible = true;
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

            // Tells it to Remember this place for next time the app opens
            Preferences.Default.Set("LastPlace", selectedPlace.Name);

            UpdateFavouriteButton();

            TemperatureLabel.Text = "Loading...";
            ConditionLabel.Text = "";
            WindLabel.Text = "";
            UpdatedLabel.Text = "";
            BestDayLabel.Text = "";
            ForecastTitleLabel.Text = "";
            ForecastList.ItemsSource = null;

            // Read the units the user picked on the Settings page
            string tempSymbol = UnitSettings.GetTempSymbol();
            string windSymbol = UnitSettings.GetWindSymbol();

            // Show the spinner while we wait for the weather, then hide it
            LoadingSpinner.IsVisible = true;
            LoadingSpinner.IsRunning = true;

            CachedWeather? result = await _weatherService.GetWeatherAsync(selectedPlace, UnitSettings.GetTempUnit(), UnitSettings.GetWindUnit());

            LoadingSpinner.IsRunning = false;
            LoadingSpinner.IsVisible = false;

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
            WindLabel.Text = "Wind: " + weather.current.wind_speed_10m + " " + windSymbol
                + "\nFeels like " + weather.current.apparent_temperature + " " + tempSymbol
                + "   Humidity " + weather.current.relative_humidity_2m + "%";

            // Turn the weather code number into an icon and words
            int? code = weather.current.weather_code;
            ConditionLabel.Text = WeatherCodes.GetIcon(code) + " " + WeatherCodes.GetDescription(code);

            // Colour the card to match the weather
            CurrentCard.BackgroundColor = WeatherCodes.GetCardColour(code);

            // Animation: make the icon invisible, then fade it in over half a second
            ConditionLabel.Opacity = 0;
            await ConditionLabel.FadeToAsync(1, 500);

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
                // Turn "2026-11-28" into "Sat 28 Nov"
                day.Date = DateTime.Parse(weather.daily.time[i]).ToString("ddd d MMM");
                day.Icon = WeatherCodes.GetIcon(weather.daily.weather_code[i]);
                day.High = "High " + weather.daily.temperature_2m_max[i] + " " + tempSymbol;
                day.Low = "Low " + weather.daily.temperature_2m_min[i] + " " + tempSymbol;
                day.Rain = "Rain " + weather.daily.precipitation_probability_max[i] + "%";
                days.Add(day);
            }

            // Find the best day: the one with the lowest chance of rain.
            // Start by guessing day 0, then check every other day
            int bestDay = 0;
            for (int i = 1; i < days.Count; i++)
            {
                if (weather.daily.precipitation_probability_max[i] < weather.daily.precipitation_probability_max[bestDay])
                    bestDay = i;
            }

            if (days.Count > 0)
                BestDayLabel.Text = "🌟 Best day this week: " + days[bestDay].Date + " (" + weather.daily.precipitation_probability_max[bestDay] + "% rain)";

            // Show the rows in the list on screen
            ForecastTitleLabel.Text = "Next 7 days";
            ForecastList.ItemsSource = days;

            // Animation: fade the forecast list in
            ForecastList.Opacity = 0;
            await ForecastList.FadeToAsync(1, 500);
        }

        // Adds the current place to favourites, or removes it if it's already there
        private async void OnFavouriteClicked(object? sender, EventArgs e)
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

            // Animation: make the button grow a bit, then shrink back (a little "bounce")
            await FavouriteButton.ScaleToAsync(1.1, 100);
            await FavouriteButton.ScaleToAsync(1, 100);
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
