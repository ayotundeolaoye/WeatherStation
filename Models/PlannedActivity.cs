namespace WeatherStation.Models
{
    // One activity the user has planned. This is what gets saved to the file
    public class PlannedActivity
    {
        public string Name { get; set; } = "";
        public DateTime Date { get; set; }
        public string PlaceName { get; set; } = "";
        public string? Notes { get; set; }
        public bool IsDone { get; set; }
    }
}
