using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.Controllers
{
    public class MovieController : Controller
    {
        private readonly IMovieService _movieService;

        public MovieController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public IActionResult MovieList(string? search, int? genreId)
        {
            var movies = _movieService.TGetFilteredMovies(search, genreId);
            ViewBag.Search = search;
            return View(movies);
        }
    }
}