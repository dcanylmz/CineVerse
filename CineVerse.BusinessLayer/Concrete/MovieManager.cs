using CineVerse.BusinessLayer.Abstract;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.EntityFramework;
using CineVerse.EntityLayer.Entities;
using System.Linq.Expressions;

namespace CineVerse.BusinessLayer.Concrete
{
    public class MovieManager : IMovieService
    {
        private readonly IMovieDal _movieDal;

        public MovieManager(IMovieDal movieDal)
        {
            _movieDal = movieDal;
        }

        public List<Movie> GetListByFilter(Expression<Func<Movie, bool>> filter)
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
            _movieDal.Insert(entity);
        }

        public void TUpdate(Movie entity)
        {
            _movieDal.Update(entity);
        }
    }
}
