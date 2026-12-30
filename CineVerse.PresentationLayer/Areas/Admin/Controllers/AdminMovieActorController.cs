using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CineVerse.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class AdminMovieActorController : Controller
    {
        private readonly IMovieActorService _movieActorService;
        private readonly IMovieService _movieService;
        private readonly IActorService _actorService;


        public AdminMovieActorController(IMovieService movieService, IMovieActorService movieActorService, IActorService actorService)
        {
            _movieService = movieService;
            _movieActorService = movieActorService;
            _actorService = actorService;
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
            var value = _movieActorService.TGetById(id);
            _movieActorService.TDelete(value);
            return RedirectToAction("CastList", new { id = value.MovieId });
        }
        [HttpGet]
        public IActionResult CreateCast(int id)
        {
            if (_movieService.TGetById(id) == null)
            {
                return RedirectToAction("MovieList", "AdminMovie");
            }
            LoadFormData(id);
            return View(new MovieActor { MovieId = id, CastOrder = 1 });
        }
        [HttpPost]
        public IActionResult CreateCast(MovieActor movieActor)
        {
            try
            {
                _movieActorService.TInsert(movieActor);
                return RedirectToAction("CastList", new { id = movieActor.MovieId });
            }
            catch (ValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                LoadFormData(movieActor.MovieId);
                return View(movieActor);
            }
        }

        private void LoadFormData(int movieId)
        {
            ViewBag.Movie = _movieService.TGetById(movieId);
            ViewBag.Actors = _actorService.TGetAll()
                .Select(x => new SelectListItem
                {
                    Text = x.ActorName + " " + x.ActorSurname,
                    Value = x.ActorId.ToString()
                }).ToList();
        }
    }
}
