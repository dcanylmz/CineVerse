using CineVerse.BusinessLayer.Abstract;
using CineVerse.EntityLayer.Filters;
using CineVerse.PresentationLayer.Models;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.Controllers
{
    public class MovieController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly IGenreService _genreService;

        public MovieController(IMovieService movieService, IGenreService genreService)
        {
            _movieService = movieService;
            _genreService = genreService;
        }

        
        public IActionResult MovieList(MovieFilter filter)
        {
            var model = new MovieListViewModel
            {
                Movies = _movieService.TGetFilteredMovies(filter),
                Genres = _genreService.TGetListByFilter(x => x.GenreStatus),
                Filter = filter
            };

            return View(model);
        }
    }
}