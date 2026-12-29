using CineVerse.BusinessLayer.Abstract;
using CineVerse.EntityLayer.Filters;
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

        public IActionResult MovieList(MovieFilter filter)
        {
            var movies = _movieService.TGetFilteredMovies(filter);
            ViewBag.Search = filter.Search;
            return View(movies);
        }
    }
}