using WeatherStation.Models;
using WeatherStation.Services;

namespace WeatherStation
{
    public partial class PlannerPage : ContentPage
    {
        private WeatherService _weatherService = new WeatherService();
        private ActivityService _activityService = new ActivityService();
        private List<Place> _places = PlaceList.GetAll();
        private List<PlannedActivity> _activities = new List<PlannedActivity>();

        public PlannerPage()
        {
            InitializeComponent();

            foreach (Place place in _places)
            {
                PlacePicker.Items.Add(place.Name);
            }
            PlacePicker.SelectedIndex = 0;

            // Start on today, and don't allow days in the past
            ActivityDatePicker.Date = DateTime.Today;
            ActivityDatePicker.MinimumDate = DateTime.Today;

            _activities = _activityService.LoadActivities();
        }

        // Runs every time this page comes on screen
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await ShowActivitiesAsync();
        }

        private async void OnAddClicked(object? sender, EventArgs e)
        {
            // IsNullOrWhiteSpace = "is it empty, or only spaces?"
            if (string.IsNullOrWhiteSpace(NameEntry.Text))
            {
                MessageLabel.Text = "Please type a name for the activity.";
                return;
            }

            if (PlacePicker.SelectedIndex == -1)
            {
                MessageLabel.Text = "Please choose a place.";
                return;
            }

            PlannedActivity activity = new PlannedActivity();
            activity.Name = NameEntry.Text;
            activity.Date = (DateTime)ActivityDatePicker.Date;
            activity.PlaceName = _places[PlacePicker.SelectedIndex].Name;
            activity.Notes = NotesEntry.Text;
            activity.IsDone = false;

            _activities.Add(activity);
            _activityService.SaveActivities(_activities);

            // Clear the form for the next one
            NameEntry.Text = "";
            NotesEntry.Text = "";
            MessageLabel.Text = "";

            await ShowActivitiesAsync();
        }

        private async void OnDoneClicked(object? sender, EventArgs e)
        {
            PlannedActivity? activity = GetActivityFromButton(sender);
            if (activity == null)
                return;

            // ! flips it: not done becomes done, done becomes not done
            activity.IsDone = !activity.IsDone;

            _activityService.SaveActivities(_activities);
            await ShowActivitiesAsync();
        }

        private async void OnDeleteClicked(object? sender, EventArgs e)
        {
            PlannedActivity? activity = GetActivityFromButton(sender);
            if (activity == null)
                return;

            // Ask first. sure is true if they press "Yes", false if "No"
            bool sure = await DisplayAlertAsync("Delete activity", "Delete " + activity.Name + "?", "Yes", "No");
            if (!sure)
                return;

            _activities.Remove(activity);

            _activityService.SaveActivities(_activities);
            await ShowActivitiesAsync();
        }

        // Finds which activity a Done or Delete button belongs to
        private PlannedActivity? GetActivityFromButton(object? sender)
        {
            // "as" = treat it as a Button, or give null if it isn't one
            Button? button = sender as Button;
            if (button == null)
                return null;

            // BindingContext = the row this button is in
            PlannerRow? row = button.BindingContext as PlannerRow;
            if (row == null)
                return null;

            return row.Activity;
        }

        // Builds a row for each activity and shows them in the list
        private async Task ShowActivitiesAsync()
        {
            List<PlannerRow> rows = new List<PlannerRow>();

            foreach (PlannedActivity activity in _activities)
            {
                PlannerRow row = new PlannerRow();
                row.Activity = activity;

                row.Title = activity.Name;
                // Finished activities get a tick and go half see-through
                if (activity.IsDone)
                {
                    row.Title = "✅ " + activity.Name;
                    row.RowOpacity = 0.5;
                }

                // e.g. "Sat 28 Nov · Galway"
                row.Details = activity.Date.ToString("ddd dd MMM") + " · " + activity.PlaceName;
                if (!string.IsNullOrWhiteSpace(activity.Notes))
                    row.Details = row.Details + "\n" + activity.Notes;

                await AddForecastAsync(row, activity);

                rows.Add(row);
            }

            ActivityList.ItemsSource = rows;
        }

        // Fills in the forecast and any warning for one activity
        private async Task AddForecastAsync(PlannerRow row, PlannedActivity activity)
        {
            if (activity.Date < DateTime.Today)
            {
                row.Forecast = "This day has passed.";
                return;
            }

            Place? place = FindPlace(activity.PlaceName);
            if (place == null)
            {
                row.Forecast = "Unknown place.";
                return;
            }

            CachedWeather? result = await _weatherService.GetWeatherAsync(place, UnitSettings.GetTempUnit(), UnitSettings.GetWindUnit());
            if (result == null || result.Weather == null || result.Weather.daily == null)
            {
                row.Forecast = "Couldn't get the forecast.";
                return;
            }

            DailyWeather daily = result.Weather.daily;
            if (daily.time == null
                || daily.temperature_2m_max == null
                || daily.temperature_2m_min == null
                || daily.precipitation_probability_max == null
                || daily.weather_code == null)
            {
                row.Forecast = "No forecast available.";
                return;
            }

            // Find the activity's day in the forecast. The dates look like "2026-11-28"
            int i = daily.time.IndexOf(activity.Date.ToString("yyyy-MM-dd"));
            if (i == -1)
            {
                row.Forecast = "Forecast not out yet (more than 7 days away).";
                return;
            }

            string tempSymbol = UnitSettings.GetTempSymbol();
            string windSymbol = UnitSettings.GetWindSymbol();

            row.Forecast = WeatherCodes.GetIcon(daily.weather_code[i]) + " " + WeatherCodes.GetDescription(daily.weather_code[i])
                + ", High " + daily.temperature_2m_max[i] + " " + tempSymbol
                + ", Low " + daily.temperature_2m_min[i] + " " + tempSymbol
                + ", Rain " + daily.precipitation_probability_max[i] + "%";

            // Warn if rain might spoil the activity
            if (daily.precipitation_probability_max[i] >= 50)
                row.Warning = "⚠️ Rain likely ";

            // Add the wind, and warn if it's strong (older saved forecasts might not have wind)
            if (daily.wind_speed_10m_max != null)
            {
                row.Forecast = row.Forecast + ", Wind " + daily.wind_speed_10m_max[i] + " " + windSymbol;

                int windLimit = 40;
                if (UnitSettings.GetWindUnit() == "mph")
                    windLimit = 25;

                if (daily.wind_speed_10m_max[i] >= windLimit)
                    row.Warning = row.Warning + "⚠️ Strong wind";
            }

            if (row.Warning == "")
                row.Warning = "👍 Weather looks fine";
        }

        // Finds the Place with this name in the list
        private Place? FindPlace(string name)
        {
            foreach (Place place in _places)
            {
                if (place.Name == name)
                    return place;
            }

            return null;
        }
    }
}
