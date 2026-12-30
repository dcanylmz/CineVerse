namespace CineVerse.EntityLayer.Dashboard
{
    public class DashboardStats
    {
        public int MovieCount { get; set; }
        public int GenreCount { get; set; }
        public int ReviewCount { get; set; }
        public int PendingReviewCount { get; set; }
        public List<ChartItem> MoviesByGenre { get; set; }
        public List<ChartItem> MoviesByDecade { get; set; }
    }
}