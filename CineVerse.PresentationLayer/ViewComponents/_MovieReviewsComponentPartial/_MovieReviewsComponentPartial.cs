using CineVerse.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.ViewComponents._MovieReviewsComponentPartial
{
    public class _MovieReviewsComponentPartial : ViewComponent
    {
        private readonly IReviewService _reviewService;

        public _MovieReviewsComponentPartial(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public IViewComponentResult Invoke(int movieId)
        {
            var review = _reviewService.TGetApprovedReviewsByMovieId(movieId);
            ViewBag.MovieId = movieId;
            return View(review);
        }
    }
}
