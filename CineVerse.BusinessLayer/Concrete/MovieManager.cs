using CineVerse.BusinessLayer.Abstract;
using CineVerse.BusinessLayer.Helpers;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.EntityFramework;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;

namespace CineVerse.BusinessLayer.Concrete
{
    public class MovieManager : IMovieService
    {
        private readonly IMovieDal _movieDal;
        private readonly IValidator<Movie> _validator;

        

        public MovieManager(IMovieDal movieDal, IValidator<Movie> validator)
        {
            _movieDal = movieDal;
            _validator = validator;
        }

        public List<Movie> TGetListByFilter(Expression<Func<Movie, bool>> filter)
        {
            return _movieDal.GetListByFilter(filter);
        }

        public void TDelete(Movie entity)
        {
            _movieDal.Delete(entity);
        }

        public List<Movie> TGetAll()
        {
            return _movieDal.GetAll();
        }

        public List<Movie> TGetAllMoviesWithGenres()
        {
            return _movieDal.GetAllMoviesWithGenres();
        }

        public Movie TGetById(int id)
        {
            return _movieDal.GetById(id);
        }

        public void TInsert(Movie entity)
        {
            _validator.ValidateAndThrow(entity);
            entity.MovieSlug = SlugHelper.GenerateSlug(entity.MovieTitle);
            _movieDal.Insert(entity);
        }

        public void TUpdate(Movie entity)
        {
            _movieDal.Update(entity);
        }
    }
}
