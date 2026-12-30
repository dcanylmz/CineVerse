using CineVerse.BusinessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using FluentValidation;

namespace CineVerse.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class AdminMovieController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly IGenreService _genreService;
        private readonly IReportService _reportService;

        public AdminMovieController(IMovieService movieService, IGenreService genreService, IReportService reportService)
        {
            _movieService = movieService;
            _genreService = genreService;
            _reportService = reportService;
        }

        public IActionResult ExportPdf()
        {
            var pdf = _reportService.TCreateMovieReport();
            return File(pdf, "application/pdf", $"film-raporu-{DateTime.Now:yyyy-MM-dd}.pdf");
        }

        public IActionResult MovieList()
        {
            var values = _movieService.TGetAllMoviesWithGenres();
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
