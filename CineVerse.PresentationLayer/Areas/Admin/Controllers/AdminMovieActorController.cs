using CineVerse.BusinessLayer.Abstract;
using CineVerse.DataAccessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.Areas.Admin.Controllers
{
    public class AdminMovieActorController : Controller
    {
        private readonly IMovieActorService _movieActorService;
        private readonly IMovieService _movieService;

        public AdminMovieActorController(IMovieService movieService, IMovieActorService movieActorService)
        {
            _movieService = movieService;
            _movieActorService = movieActorService;
        }

        public IActionResult MovieActorList()
        {
            return View();
        }
    }
}
