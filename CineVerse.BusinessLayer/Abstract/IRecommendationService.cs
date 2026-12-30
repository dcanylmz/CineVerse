using CineVerse.EntityLayer.Ai;

namespace CineVerse.BusinessLayer.Abstract
{
    public interface IRecommendationService
    {
        Task<List<MovieRecommendation>> TRecommendAsync(string request);
    }
}