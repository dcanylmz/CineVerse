using CineVerse.BusinessLayer.Abstract;
using CineVerse.EntityLayer.Filters;
using CineVerse.PresentationLayer.Models;
using Microsoft.AspNetCore.Mvc;
using CineVerse.EntityLayer.Entities;
using FluentValidation;

namespace CineVerse.PresentationLayer.Controllers
{
    public class MovieController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly IGenreService _genreService;
        private readonly IReviewService _reviewService;

        public MovieController(IMovieService movieService, IGenreService genreService, IReviewService reviewService)
        {
            _movieService = movieService;
            _genreService = genreService;
            _reviewService = reviewService;
        }

        
        public IActionResult MovieList(MovieFilter filter)
        {
            if (filter.PageNumber < 1)
            {
                filter.PageNumber = 1;
            }

            var model = new MovieListViewModel
            {
                Movies = _movieService.TGetFilteredMovies(filter),
                Genres = _genreService.TGetListByFilter(x => x.GenreStatus),
                Filter = filter,
                TotalCount = _movieService.TGetFilteredMovieCount(filter)
            };

            return View(model);
        }
        public IActionResult MovieDetail(int id)
        {
            var movie = _movieService.TGetMovieDetail(id);

            if (movie == null)
            {
                Response.StatusCode = 404;
                return View("MovieNotFound");
            }

            return View(movie);
        }

        [HttpPost]
        public IActionResult AddReview([Bind("MovieId,AppUserId,ReviewTitle,ReviewComment,ReviewRating,ReviewContainsSpoiler")] Review review)
        {
            var movie = _movieService.TGetMovieDetail(review.MovieId);

            if (movie == null)
            {
                Response.StatusCode = 404;
                return View("MovieNotFound");
            }

            try
            {
                _reviewService.TInsert(review);
            }
            catch (ValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }

                return View("MovieDetail", movie);
            }

            TempData["ReviewSuccess"] = "Yorumun alındı. Onaylandıktan sonra yayınlanacak.";
            return RedirectToAction("MovieDetail", "Movie", new { id = review.MovieId }, "review-form");
        }
    }
}