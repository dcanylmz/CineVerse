using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents._HomeHeroComponentPartial
{
    public class _HomeHeroComponentPartial : ViewComponent
    {
        private readonly IMovieService _movieService;

        public _HomeHeroComponentPartial(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public IViewComponentResult Invoke()
        {
            var movies = _movieService.TGetFeaturedMovies(6)
             .Where(x => !string.IsNullOrEmpty(x.MovieCoverImageUrl))
            .ToList();
            return View(movies);
        }
    }
}
