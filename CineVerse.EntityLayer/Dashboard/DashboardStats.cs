using CineVerse.EntityLayer.Entities;

namespace CineVerse.EntityLayer.Dashboard
{
    public class DashboardStats
    {
        public int MovieCount { get; set; }
        public int GenreCount { get; set; }
        public int ReviewCount { get; set; }
        public int PendingReviewCount { get; set; }
        public int ActorCount { get; set; }
        public int UserCount { get; set; }
        public decimal AverageImdb { get; set; }
        public int TotalViewCount { get; set; }
        public int IncompleteMovieCount { get; set; }

        public List<ChartItem> MoviesByGenre { get; set; }
        public List<ChartItem> MoviesByDecade { get; set; }
        public List<ChartItem> ReviewsByRating { get; set; }

        public List<Movie> MostViewedMovies { get; set; }
        public List<Movie> IncompleteMovies { get; set; }
        public List<Review> LatestReviews { get; set; }
    }
}