using CineVerse.BusinessLayer.Abstract;
using CineVerse.BusinessLayer.Messages;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.EntityFramework;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
using FluentValidation.Results;
using System.Linq.Expressions;

namespace CineVerse.BusinessLayer.Concrete
{
    public class ReviewManager : IReviewService
    {
        private readonly IReviewDal _reviewDal;
        private readonly IValidator<Review> _validator;

        public ReviewManager(IReviewDal reviewDal, IValidator<Review> validator)
        {
            _reviewDal = reviewDal;
            _validator = validator;
        }

        public List<Review> TGetListByFilter(Expression<Func<Review, bool>> filter)
        {
            return _reviewDal.GetListByFilter(filter);
        }

        public void TDelete(Review entity)
        {
            _reviewDal.Delete(entity);
        }

        public List<Review> TGetAll()
        {
            return _reviewDal.GetAll();
        }

        public Review TGetById(int id)
        {
            return _reviewDal.GetById(id);
        }

        public void TInsert(Review entity)
        {
            _validator.ValidateAndThrow(entity);
            CheckNotReviewed(entity);
            entity.ReviewDate = DateTime.Now;
            entity.ReviewIsApproved = false;
            entity.ReviewStatus = true;
            entity.ReviewLikeCount = 0;
            _reviewDal.Insert(entity);

        }

        public void TUpdate(Review entity)
        {
            _validator.ValidateAndThrow(entity);
            _reviewDal.Update(entity);
        }

        public List<Review> TGetAllWithDetails()
        {
            return _reviewDal.GetAllWithDetails();
        }

        public void TChangeApproval(int id)
        {
            var review = _reviewDal.GetById(id);
            if (review == null)
            {
                return;
            }

            review.ReviewIsApproved = !review.ReviewIsApproved;
            _reviewDal.Update(review);
        }

        public void TChangeSpoiler(int id)
        {
            var review = _reviewDal.GetById(id);
            if (review == null)
            {
                return;
            }

            review.ReviewContainsSpoiler = !review.ReviewContainsSpoiler;
            _reviewDal.Update(review);
        }

        public List<Review> TGetApprovedReviewsByMovieId(int movieId)
        {
            return _reviewDal.GetApprovedReviewsByMovieId(movieId);
        }
        private void CheckNotReviewed(Review entity)
        {
            bool exists = _reviewDal
                .GetListByFilter(x => x.MovieId == entity.MovieId
                                    && x.AppUserId == entity.AppUserId
                                    && x.ReviewId != entity.ReviewId)
                .Any();

            if (exists)
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(Review.AppUserId), ReviewMessages.AlreadyReviewed)
        });
            }
        }
    }
}

