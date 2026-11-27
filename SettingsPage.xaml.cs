using WeatherStation.Services;

namespace WeatherStation
{
    public partial class SettingsPage : ContentPage
    {
        public SettingsPage()
        {
            InitializeComponent();

            TempPicker.Items.Add("Celsius");
            TempPicker.Items.Add("Fahrenheit");

            WindPicker.Items.Add("km/h");
            WindPicker.Items.Add("mph");

            ThemePicker.Items.Add("System");
            ThemePicker.Items.Add("Light");
            ThemePicker.Items.Add("Dark");

            // Show the choices that were saved last time
            if (Preferences.Default.Get("TempUnit", "celsius") == "fahrenheit")
                TempPicker.SelectedIndex = 1;
            else
                TempPicker.SelectedIndex = 0;

            if (Preferences.Default.Get("WindUnit", "kmh") == "mph")
                WindPicker.SelectedIndex = 1;
            else
                WindPicker.SelectedIndex = 0;

            string theme = Preferences.Default.Get("Theme", "System");
            if (theme == "Light")
                ThemePicker.SelectedIndex = 1;
            else if (theme == "Dark")
                ThemePicker.SelectedIndex = 2;
            else
                ThemePicker.SelectedIndex = 0;

            ShowPhotoPreview();
        }

        private async void OnChoosePhotoClicked(object? sender, EventArgs e)
        {
            bool picked = await CustomImageService.PickImageAsync();

            if (picked)
                ShowPhotoPreview();
        }

        private void OnRemovePhotoClicked(object? sender, EventArgs e)
        {
            CustomImageService.RemoveImage();
            ShowPhotoPreview();
        }

        // Shows the saved photo, or hides the picture if there isn't one
        private void ShowPhotoPreview()
        {
            string? path = CustomImageService.GetImagePath();

            if (path == null)
            {
                PhotoPreview.IsVisible = false;
                return;
            }

            PhotoPreview.Source = ImageSource.FromFile(path);
            PhotoPreview.IsVisible = true;
        }

        private void OnTempChanged(object? sender, EventArgs e)
        {
            if (TempPicker.SelectedIndex == 1)
                Preferences.Default.Set("TempUnit", "fahrenheit");
            else
                Preferences.Default.Set("TempUnit", "celsius");
        }

        private void OnWindChanged(object? sender, EventArgs e)
        {
            if (WindPicker.SelectedIndex == 1)
                Preferences.Default.Set("WindUnit", "mph");
            else
                Preferences.Default.Set("WindUnit", "kmh");
        }

        private void OnThemeChanged(object? sender, EventArgs e)
        {
            string theme = "System";
            if (ThemePicker.SelectedIndex == 1)
                theme = "Light";
            else if (ThemePicker.SelectedIndex == 2)
                theme = "Dark";

            Preferences.Default.Set("Theme", theme);
            App.ApplyTheme(theme);
        }

        private async void OnCreditTapped(object? sender, TappedEventArgs e)
        {
            try
            {
                // Open the website in the browser
                await Launcher.Default.OpenAsync("https://open-meteo.com/");
            }
            catch (Exception)
            {
                // Couldn't open the browser, so do nothing
            }
        }
    }
}
