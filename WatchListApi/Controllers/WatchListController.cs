using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WatchListApi.Models;

namespace WatchListApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WatchListController : ControllerBase
    {
        private readonly ILogger<WatchListController> _logger;
        private readonly WatchListContext _context;

        public WatchListController(WatchListContext context, ILogger<WatchListController> logger)
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet("AnimeList/{id}")]
        public async Task<IActionResult> GetAnimeListOfUser(int id)
        { 
            var animeWatchList = await _context.AnimeLists
                .Where(al => al.UserId == id) // filter by user
                .ToListAsync();

            return Ok(animeWatchList);
        }

        [HttpGet("MoviesList/{id}")]
        public async Task<IActionResult> GetMoviesListOfUser(int id)
        {
            var moviesLists = await _context.MoviesLists
                .Where(ml => ml.Movie != null && ml.UserId == id)
                .ToListAsync();

            return Ok(moviesLists);
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetWatchListOfUser(int id)
        {
            var watchList = await _context.WatchListUsers
                .Where(wl => wl.UserId == id)
                .Select(wl => new WatchListUserDTO
                {
                    UserId = wl.UserId,
                    Username = wl.Username,
                    FirstName = wl.FirstName,
                    LastName = wl.LastName,
                    AnimeLists = wl.AnimeLists.Select(al => new AnimeListDTO
                    {
                        WatchListId = al.WatchListId,
                        UserId = al.UserId,
                        AnimeId = al.AnimeId,
                        Status = al.Status,
                        Anime = new AnimeDTO
                        {
                            AnimeId = al.Anime.AnimeId,
                            Title = al.Anime.Title,
                            Description = al.Anime.Description,
                            ReleaseYear = al.Anime.ReleaseYear,
                            Episodes = al.Anime.Episodes,
                            DurationMinutes = al.Anime.DurationMinutes,
                            Studio = al.Anime.Studio,
                            Rating = al.Anime.Rating,
                            Language = al.Anime.Language,
                            Genres = al.Anime.Genres.Select(g => new GenreDTO
                            {
                                GenreId = g.GenreId,
                                GenreName = g.GenreName
                            }).ToList()
                        }
                    }).ToList(),
                    MoviesLists = wl.MoviesLists.Select(ml => new MoviesListDTO
                    {
                        MoviesListId = ml.MoviesListId,
                        UserId = ml.UserId,
                        MovieId = ml.MovieId,
                        Status = ml.Status,
                        Movie = new MovieDTO
                        {
                            MovieId = ml.Movie.MovieId,
                            Title = ml.Movie.Title,
                            Description = ml.Movie.Description,
                            ReleaseYear = ml.Movie.ReleaseYear,
                            DurationMinutes = ml.Movie.DurationMinutes,
                            Rating = ml.Movie.Rating,
                            Language = ml.Movie.Language,
                            Genres = ml.Movie.Genres.Select(g => new GenreDTO
                            {
                                GenreId = g.GenreId,
                                GenreName = g.GenreName
                            }).ToList()
                        }
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (watchList == null)
            {
                return NotFound();
            }

            return Ok(watchList);
        }

        [HttpGet("Users")]
        public async Task<IActionResult> GetWatchListUsers()
        {
            var watchList = await _context.WatchListUsers.ToListAsync();

            return Ok(watchList);
        }
    }
}
