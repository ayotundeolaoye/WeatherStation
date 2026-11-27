namespace WeatherStation
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Use the theme the user saved last time
            ApplyTheme(Preferences.Default.Get("Theme", "System"));
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

        // Changes the whole app to light, dark, or whatever the device uses
        public static void ApplyTheme(string theme)
        {
            if (Current == null)
                return;

            if (theme == "Light")
                Current.UserAppTheme = AppTheme.Light;
            else if (theme == "Dark")
                Current.UserAppTheme = AppTheme.Dark;
            else
                Current.UserAppTheme = AppTheme.Unspecified;
        }
    }
}
