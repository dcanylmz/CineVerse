using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.Context;
using CineVerse.EntityLayer.Dashboard;
using Microsoft.EntityFrameworkCore;

namespace CineVerse.DataAccessLayer.EntityFramework
{
    public class EfDashboardDal : IDashboardDal
    {
        private readonly CineverseContext _context;

        public EfDashboardDal(CineverseContext context)
        {
            _context = context;
        }

        public DashboardStats GetStats()
        {
            // Kapağı veya fragmanı olmayan filmler
            var incompleteMovies = _context.Movies
                .Where(x => string.IsNullOrEmpty(x.MovieCoverImageUrl) || string.IsNullOrEmpty(x.MovieTrailerUrl));

            return new DashboardStats
            {
                MovieCount = _context.Movies.Count(),
                GenreCount = _context.Genres.Count(),
                ReviewCount = _context.Reviews.Count(),
                PendingReviewCount = _context.Reviews.Count(x => !x.ReviewIsApproved),
                ActorCount = _context.Actors.Count(),
                UserCount = _context.AppUsers.Count(),
                AverageImdb = _context.Movies.Average(x => (decimal?)x.MovieImdbRating) ?? 0,
                TotalViewCount = _context.Movies.Sum(x => x.MovieViewCount),
                IncompleteMovieCount = incompleteMovies.Count(),
                
                MoviesByGenre = _context.Genres
                    .OrderByDescending(x => x.Movies.Count)
                    .Select(x => new ChartItem
                    {
                        Label = x.GenreTitle,
                        Count = x.Movies.Count
                    })
                    .ToList(),
                
                MoviesByDecade = _context.Movies
                    .GroupBy(x => x.MovieReleaseDate.Year / 10 * 10)
                    .OrderBy(g => g.Key)
                    .Select(g => new ChartItem
                    {
                        Label = g.Key.ToString(),
                        Count = g.Count()
                    })
                    .ToList(),

                ReviewsByRating = _context.Reviews
                    .GroupBy(x => x.ReviewRating)
                    .OrderBy(g => g.Key)
                    .Select(g => new ChartItem
                    {
                        Label = g.Key.ToString(),
                        Count = g.Count()
                    })
                    .ToList(),

                MostViewedMovies = _context.Movies
                    .Include(x => x.Genre)
                    .OrderByDescending(x => x.MovieViewCount)
                    .Take(5)
                    .ToList(),

                IncompleteMovies = incompleteMovies
                    .OrderBy(x => x.MovieTitle)
                    .Take(5)
                    .ToList(),

                LatestReviews = _context.Reviews
                    .Include(x => x.Movie)
                    .Include(x => x.AppUser)
                    .OrderByDescending(x => x.ReviewDate)
                    .Take(5)
                    .ToList()
            };
        }
    }
}