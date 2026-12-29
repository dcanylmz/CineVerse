namespace CineVerse.EntityLayer.Filters
{
    public class MovieFilter
    {
        public string? Search { get; set; }
        public int? GenreId { get; set; }
        public decimal? MinImdb { get; set; }
        public int? MinYear { get; set; }
        public int? MaxYear { get; set; }
        public string? SortBy { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; } = 12;
    }
}