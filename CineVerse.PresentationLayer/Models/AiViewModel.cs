using CineVerse.EntityLayer.Ai;

namespace CineVerse.PresentationLayer.Models
{
    public class AiViewModel
    {
        public string? Prompt { get; set; }
        public List<MovieRecommendation> Recommendations { get; set; } = [];
        public string? Message { get; set; }
    }
}