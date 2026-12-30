using CineVerse.EntityLayer.Ai;

namespace CineVerse.PresentationLayer.Models
{
    public class TogetherViewModel
    {
        public string? FirstName { get; set; }
        public string? FirstRequest { get; set; }
        public string? SecondName { get; set; }
        public string? SecondRequest { get; set; }
        public List<MovieMatch> Matches { get; set; } = [];
        public string? Message { get; set; }
    }
}
