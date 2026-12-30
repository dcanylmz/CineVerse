using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents._UILayoutFooterComponentPartial
{
    public class _UILayoutFooterComponentPartial : ViewComponent
    {
        private readonly IGenreService _genreService;
        private readonly IMovieService _movieService;

        public _UILayoutFooterComponentPartial(IGenreService genreService, IMovieService movieService)
        {
            _genreService = genreService;
            _movieService = movieService;
        }

        public IViewComponentResult Invoke()
        {
            var model = new FooterViewModel
            {
                Genres = _genreService.TGetPopularGenres(6),
                Movies = _movieService.TGetTopRatedMovies(6)
            };

            return View(model);
        }
    }
}
