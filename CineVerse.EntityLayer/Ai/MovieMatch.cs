using CineVerse.EntityLayer.Entities;

namespace CineVerse.EntityLayer.Ai
{
    // İki kişiye birden önerilen film
    public class MovieMatch
    {
        public int MovieId { get; set; }
        public int Score { get; set; }
        public string FirstReason { get; set; } = "";
        public string SecondReason { get; set; } = "";
        public Movie? Movie { get; set; }
    }
}
