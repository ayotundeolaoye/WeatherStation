using System.Text.Json;

namespace WeatherStation.Services
{
    // Saves and loads the names of the user's favourite places
    public class FavouritesService
    {
        private string _fileName = Path.Combine(FileSystem.Current.AppDataDirectory, "favourites.json");

        public List<string> LoadFavourites()
        {
            // First time running: there's no file yet
            if (!File.Exists(_fileName))
                return new List<string>();

            try
            {
                string json = File.ReadAllText(_fileName);
                List<string>? favourites = JsonSerializer.Deserialize<List<string>>(json);

                if (favourites == null)
                    return new List<string>();

                return favourites;
            }
            catch (Exception)
            {
                // The file is damaged, so start with no favourites
                return new List<string>();
            }
        }

        public void SaveFavourites(List<string> favourites)
        {
            try
            {
                string json = JsonSerializer.Serialize(favourites);
                File.WriteAllText(_fileName, json);
            }
            catch (Exception)
            {
                // Couldn't save, but the app can still carry on
            }
        }
    }
}
