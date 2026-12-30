using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.Context;
using CineVerse.EntityLayer.Dashboard;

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
            return new DashboardStats
            {
                MovieCount = _context.Movies.Count(),
                GenreCount = _context.Genres.Count(),
                ReviewCount = _context.Reviews.Count(),
                PendingReviewCount = _context.Reviews.Count(x => !x.ReviewIsApproved),
                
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
                    .ToList()
            };
        }
    }
}