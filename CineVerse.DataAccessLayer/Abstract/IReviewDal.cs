using CineVerse.EntityLayer.Entities;

namespace CineVerse.DataAccessLayer.Abstract
{
    public interface IReviewDal : IGenericDal<Review>
    {
        List<Review> GetAllWithDetails();
        List<Review> GetApprovedReviewsByMovieId(int movieId);

    }
}
