using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineVerse.BusinessLayer.Abstract
{
    public interface IReviewService:IGenericService<Review>
    {
        public List<Review> TGetAllWithDetails();
        void TChangeApproval(int id);
        void TChangeSpoiler(int id);
        List<Review> TGetApprovedReviewsByMovieId(int movieId);

    }
}
