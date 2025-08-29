namespace WatchListApp.Models
{
    public class WatchListViewModel
    {
        public required WatchListUserDTO User { get; set; }

        public AnimeListDTO? AnimeList { get; set; }

        public MoviesListDTO? MovieList { get; set; }
    }
}
