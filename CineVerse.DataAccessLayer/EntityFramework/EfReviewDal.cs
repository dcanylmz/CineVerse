using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.Context;
using CineVerse.DataAccessLayer.Repositories;
using CineVerse.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineVerse.DataAccessLayer.EntityFramework
{
    public class EfReviewDal : GenericRepository<Review>, IReviewDal
    {
        private readonly CineverseContext _context;
        public EfReviewDal(CineverseContext context) : base(context)
        {
            _context = context;
        }

        public List<Review> GetAllWithDetails()
        {
            return _context.Reviews
                .Include(x => x.Movie)
                .Include(x => x.AppUser)
                .OrderByDescending(x => x.ReviewDate)
                .ToList();
        }
        public List<Review> GetApprovedReviewsByMovieId(int movieId)
        {
            return _context.Reviews
                .Where(x => x.MovieId == movieId && x.ReviewIsApproved)
                .Include(x => x.AppUser)
                .OrderByDescending(x => x.ReviewDate)
                .ToList();
        }
    }
}
