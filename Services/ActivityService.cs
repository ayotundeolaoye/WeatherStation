using System.Text.Json;
using WeatherStation.Models;

namespace WeatherStation.Services
{
    // Saves and loads the user's planned activities
    public class ActivityService
    {
        private string _fileName = Path.Combine(FileSystem.Current.AppDataDirectory, "activities.json");

        public List<PlannedActivity> LoadActivities()
        {
            // First time running: there's no file yet
            if (!File.Exists(_fileName))
                return new List<PlannedActivity>();

            try
            {
                string json = File.ReadAllText(_fileName);
                List<PlannedActivity>? activities = JsonSerializer.Deserialize<List<PlannedActivity>>(json);

                if (activities == null)
                    return new List<PlannedActivity>();

                return activities;
            }
            catch (Exception)
            {
                // The file is damaged, so start with no activities
                return new List<PlannedActivity>();
            }
        }

        public void SaveActivities(List<PlannedActivity> activities)
        {
            try
            {
                string json = JsonSerializer.Serialize(activities);
                File.WriteAllText(_fileName, json);
            }
            catch (Exception)
            {
                // Couldn't save, but the app can still carry on
            }
        }
    }
}
