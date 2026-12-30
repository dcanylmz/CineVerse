using CineVerse.EntityLayer.Ai;

namespace CineVerse.BusinessLayer.Abstract
{
    public interface IRecommendationService
    {
        Task<List<MovieRecommendation>> TRecommendAsync(string request);
        Task<List<MovieMatch>> TMatchAsync(string firstRequest, string secondRequest);
    }
}