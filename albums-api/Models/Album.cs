namespace albums_api.Models
{
    public record Album(int Id, string Title, Artist Artist, double Price, int Year, string Image_url)
    {
        private static List<Album> _albums = new List<Album>(){
            new Album(1, "You, Me and an App Id", new Artist("Daprize", new DateTime(1990,1,1), "Seattle"), 10.99, 2021, "https://aka.ms/albums-daprlogo"),
            new Album(2, "Seven Revision Army", new Artist("The Blue-Green Stripes", new DateTime(1985,5,5), "London"), 13.99, 2019, "https://aka.ms/albums-containerappslogo"),
            new Album(3, "Scale It Up", new Artist("KEDA Club", new DateTime(1992,3,15), "Berlin"), 13.99, 2020, "https://aka.ms/albums-kedalogo"),
            new Album(4, "Lost in Translation", new Artist("MegaDNS", new DateTime(1980,7,7), "Paris"), 12.99, 2018,"https://aka.ms/albums-envoylogo"),
            new Album(5, "Lock Down Your Love", new Artist("V is for VNET", new DateTime(1995,9,9), "New York"), 12.99, 2022, "https://aka.ms/albums-vnetlogo"),
            new Album(6, "Sweet Container O' Mine", new Artist("Guns N Probeses", new DateTime(1988,12,12), "Los Angeles"), 14.99, 2017, "https://aka.ms/albums-containerappslogo")
        };

        public static List<Album> GetAll() => _albums.ToList();

        public static Album? GetById(int id) => _albums.FirstOrDefault(a => a.Id == id);

        public static void Add(Album album) => _albums.Add(album);

        public static bool Update(int id, Album updated)
        {
            var idx = _albums.FindIndex(a => a.Id == id);
            if (idx == -1) return false;
            _albums[idx] = updated with { Id = id };
            return true;
        }

        public static bool Delete(int id)
        {
            var idx = _albums.FindIndex(a => a.Id == id);
            if (idx == -1) return false;
            _albums.RemoveAt(idx);
            return true;
        }

        public static List<Album> SearchByYear(int year) => _albums.Where(a => a.Year == year).ToList();
    }
}
