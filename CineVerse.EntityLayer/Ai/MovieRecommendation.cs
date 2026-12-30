using CineVerse.EntityLayer.Entities;

namespace CineVerse.EntityLayer.Ai
{
    public class MovieRecommendation
    {
        public int MovieId { get; set; }
        public string Reason { get; set; } = "";
        public Movie? Movie { get; set; }
    }
}