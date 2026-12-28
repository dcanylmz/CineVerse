using CineVerse.BusinessLayer.Abstract;
using CineVerse.DataAccessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminMovieActorController : Controller
    {
        private readonly IMovieActorService _movieActorService;
        private readonly IMovieService _movieService;

        public AdminMovieActorController(IMovieService movieService, IMovieActorService movieActorService)
        {
            _movieService = movieService;
            _movieActorService = movieActorService;
        }

        public IActionResult CastList(int id)      
        {
            var movie = _movieService.TGetById(id);
            if (movie == null)
            {
                return RedirectToAction("MovieList", "AdminMovie");
            }

            ViewBag.Movie = movie;
            return View(_movieActorService.TGetCastByMovieId(id));
        }

        public IActionResult DeleteCast(int id)    
        {
            var value = _movieService.TGetById(id);
            _movieService.TDelete(value);
            return RedirectToAction("CastList", new { id = value.MovieId });
        }
    }
}
