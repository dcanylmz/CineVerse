namespace CineVerse.BusinessLayer.Abstract
{
    public interface IReviewAnalysisService
    {
        Task<int> TAnalyzeReviewsAsync();
        Task<string?> TSummarizeAsync(int movieId);
    }
}
