namespace WeatherStation.Models
{
    // The places the app knows about. Every page gets them from here
    public static class PlaceList
    {
        public static List<Place> GetAll()
        {
            List<Place> places = new List<Place>();

            places.Add(new Place { Name = "Galway", Latitude = 53.27, Longitude = -9.05 });
            places.Add(new Place { Name = "Dublin", Latitude = 53.35, Longitude = -6.26 });
            places.Add(new Place { Name = "Athlone", Latitude = 53.42, Longitude = -7.94 });
            places.Add(new Place { Name = "Cork", Latitude = 51.90, Longitude = -8.47 });
            places.Add(new Place { Name = "London", Latitude = 51.51, Longitude = -0.13 });

            return places;
        }
    }
}
