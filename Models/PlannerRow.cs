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

        // 1 = normal, 0.5 = half see-through (used for finished activities)
        public double RowOpacity { get; set; } = 1;
    }
}
