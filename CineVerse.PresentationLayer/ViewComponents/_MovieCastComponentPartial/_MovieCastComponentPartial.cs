using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents._MovieCastComponentPartial
{
    public class _MovieCastComponentPartial : ViewComponent
    {
        private readonly IMovieActorService _movieActorService;

        public _MovieCastComponentPartial(IMovieActorService movieActorService)
        {
            _movieActorService = movieActorService;
        }

        public IViewComponentResult Invoke(int movieId)
        {
            var cast = _movieActorService.TGetCastByMovieId(movieId);
            return View(cast);
        }
    }
}
