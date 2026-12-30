namespace CineVerse.BusinessLayer.Abstract
{
    public interface IRecommendationService
    {
        Task<string> TRecommendAsync(string request);
    }
}