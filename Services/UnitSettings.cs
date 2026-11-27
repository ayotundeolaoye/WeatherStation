namespace WeatherStation.Services
{
    // Reads the units the user picked on the Settings page
    public static class UnitSettings
    {
        public static string GetTempUnit()
        {
            return Preferences.Default.Get("TempUnit", "celsius");
        }

        public static string GetWindUnit()
        {
            return Preferences.Default.Get("WindUnit", "kmh");
        }

        public static string GetTempSymbol()
        {
            if (GetTempUnit() == "fahrenheit")
                return "°F";

            return "°C";
        }

        public static string GetWindSymbol()
        {
            if (GetWindUnit() == "mph")
                return "mph";

            return "km/h";
        }
    }
}
