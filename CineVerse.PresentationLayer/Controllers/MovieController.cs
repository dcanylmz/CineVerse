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
            if (filter.PageNumber < 1)
            {
                filter.PageNumber = 1;
            }

            var model = new MovieListViewModel
            {
                Movies = _movieService.TGetFilteredMovies(filter),
                Genres = _genreService.TGetListByFilter(x => x.GenreStatus),
                Filter = filter,
                TotalCount = _movieService.TGetFilteredMovieCount(filter)
            };

            return View(model);
        }
        public IActionResult MovieDetail(int id)
        {
            var movie = _movieService.TGetMovieDetail(id);

            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }
    }
}