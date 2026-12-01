using WeatherStation.Models;
using WeatherStation.Services;

namespace WeatherStation
{
    public partial class ComparePage : ContentPage
    {
        private WeatherService _weatherService = new WeatherService();
        private List<Place> _places = PlaceList.GetAll();

        public ComparePage()
        {
            InitializeComponent();

            // Put every place's name in both dropdowns
            foreach (Place place in _places)
            {
                FirstPicker.Items.Add(place.Name);
                SecondPicker.Items.Add(place.Name);
            }

            // Start by comparing the first two places
            FirstPicker.SelectedIndex = 0;
            SecondPicker.SelectedIndex = 1;
        }

        // Runs every time this page comes on screen.
        // Reloads both sides, in case the units were changed in Settings
        protected override void OnAppearing()
        {
            base.OnAppearing();
            OnPlaceChanged(this, EventArgs.Empty);
        }

        // Runs when either dropdown changes
        private async void OnPlaceChanged(object? sender, EventArgs e)
        {
            // Wait until both dropdowns have a place picked
            if (FirstPicker.SelectedIndex == -1 || SecondPicker.SelectedIndex == -1)
                return;

            FirstLabel.Text = "Loading...";
            SecondLabel.Text = "Loading...";

            FirstLabel.Text = await GetWeatherTextAsync(_places[FirstPicker.SelectedIndex]);
            SecondLabel.Text = await GetWeatherTextAsync(_places[SecondPicker.SelectedIndex]);
        }

        // Gets one place's weather and turns it into a few lines of text
        private async Task<string> GetWeatherTextAsync(Place place)
        {
            string tempSymbol = UnitSettings.GetTempSymbol();
            string windSymbol = UnitSettings.GetWindSymbol();

            CachedWeather? result = await _weatherService.GetWeatherAsync(place, UnitSettings.GetTempUnit(), UnitSettings.GetWindUnit());

            if (result == null || result.Weather == null || result.Weather.current == null)
                return place.Name + "\nCouldn't get the weather.";

            CurrentWeather now = result.Weather.current;

            // \n means "new line"
            string text = place.Name + "\n";
            text = text + WeatherCodes.GetIcon(now.weather_code) + " " + WeatherCodes.GetDescription(now.weather_code) + "\n";
            text = text + now.temperature_2m + " " + tempSymbol + "\n";
            text = text + "Wind " + now.wind_speed_10m + " " + windSymbol + "\n";

            // Add today's high, low and rain if the forecast is there.
            // [0] is the first day in the list, which is today
            DailyWeather? daily = result.Weather.daily;
            if (daily != null
                && daily.temperature_2m_max != null
                && daily.temperature_2m_min != null
                && daily.precipitation_probability_max != null
                && daily.temperature_2m_max.Count > 0)
            {
                text = text + "Today: High " + daily.temperature_2m_max[0] + " / Low " + daily.temperature_2m_min[0] + "\n";
                text = text + "Rain " + daily.precipitation_probability_max[0] + "%";
            }

            return text;
        }
    }
}
