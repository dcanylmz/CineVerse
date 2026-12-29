using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents._SimilarMoviesComponentPartial
{
    public class _SimilarMoviesComponentPartial : ViewComponent

    {
        private readonly IMovieService _movieService;

        public _SimilarMoviesComponentPartial(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public IViewComponentResult Invoke(int movieId, int? genreId)
        {
            var similar = _movieService.TGetSimilarMovies(movieId, genreId, 6);
            return View(similar);
        }
    }
}
