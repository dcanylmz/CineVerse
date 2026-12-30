namespace CineVerse.EntityLayer.Ai
{
    public class ReviewAnalysis
    {
        public int ReviewId { get; set; }
        public string Sentiment { get; set; } = "";
        public bool IsSpoiler { get; set; }
    }
}
