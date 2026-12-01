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
            places.Add(new Place { Name = "Limerick", Latitude = 52.66, Longitude = -8.63 });
            places.Add(new Place { Name = "Sligo", Latitude = 54.27, Longitude = -8.47 });
            places.Add(new Place { Name = "London", Latitude = 51.51, Longitude = -0.13 });
            places.Add(new Place { Name = "Paris", Latitude = 48.85, Longitude = 2.35 });
            places.Add(new Place { Name = "New York", Latitude = 40.71, Longitude = -74.01 });
            places.Add(new Place { Name = "Tokyo", Latitude = 35.68, Longitude = 139.69 });

            return places;
        }
    }
}
