namespace WeatherStation.Models
{
    // One row on the Planner page: an activity plus the text to show for it
    public class PlannerRow
    {
        public PlannedActivity Activity { get; set; } = new PlannedActivity();
        public string Title { get; set; } = "";
        public string Details { get; set; } = "";
        public string Forecast { get; set; } = "";
        public string Warning { get; set; } = "";
    }
}
