using CineVerse.BusinessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using FluentValidation;

namespace CineVerse.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminMovieController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly IGenreService _genreService;

        public AdminMovieController(IMovieService movieService, IGenreService genreService)
        {
            _movieService = movieService;
            _genreService = genreService;
        }

        public IActionResult MovieList()
        {
            var values = _movieService.TGetAll();
            return View(values);
        }
        [HttpGet]
        public IActionResult CreateMovie()
        {
            LoadGenres();
            return View();
        }
        [HttpPost]
        public IActionResult CreateMovie(Movie movie)
        {
            try
            {
                _movieService.TInsert(movie);
                return RedirectToAction("MovieList");
            }
            catch (ValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                LoadGenres();          
                return View(movie);
            }
        }

        public IActionResult DeleteMovie(int id)
        {
            var value = _movieService.TGetById(id);
            _movieService.TDelete(value);
            return RedirectToAction("MovieList");
        }
        [HttpGet]
        public IActionResult UpdateMovie(int id)
        {
            LoadGenres();
            var values = _movieService.TGetById(id);
            return View(values);
        }
        [HttpPost]
        public IActionResult UpdateMovie(Movie movie)
        {
            try
            {
                _movieService.TUpdate(movie);
                return RedirectToAction("MovieList");
            }
            catch (ValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                LoadGenres();
                return View(movie);
            }
        }

        public IActionResult MovieListWithGenres()
        {
            return View(_movieService.TGetAllMoviesWithGenres());
        }
        public IActionResult MovieListWithFilter()
        {
            var values = _movieService.TGetListByFilter(x => x.MovieStatus == true).ToList();
            var values2 = _movieService.TGetListByFilter(x => x.MovieTitle.Length >= 20).ToList();
            return View(values);
        }
        private void LoadGenres()
        {
            List<SelectListItem> genre = (from x in _genreService.TGetAll()
                                          select new SelectListItem
                                          {
                                              Text = x.GenreTitle,
                                              Value = x.GenreId.ToString()
                                          }).ToList();
            ViewBag.Genres = genre;
        }
    }
}
