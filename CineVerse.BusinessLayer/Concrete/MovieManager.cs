using CineVerse.BusinessLayer.Abstract;
using CineVerse.BusinessLayer.Helpers;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using CineVerse.EntityLayer.Filters;
using FluentValidation;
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
            entity.MovieCreatedDate = DateTime.Now;
            _movieDal.Insert(entity);
        }

        public void TUpdate(Movie entity)
        {
            _validator.ValidateAndThrow(entity);
            _movieDal.Update(entity);
        }

        public List<Movie> TGetTrendingMovies(int count)
        {
            return _movieDal.GetTrendingMovies(count);
        }

        public List<Movie> TGetTopRatedMovies(int count)
        {
            return _movieDal.GetTopRatedMovies(count);
        }

        public List<Movie> TGetFeaturedMovies(int count)
        {
            return _movieDal.GetFeaturedMovies(count);
        }

        public List<Movie> TGetLatestMovies(int count)
        {
            return _movieDal.GetLatestMovies(count);
        }

        public List<Movie> TGetFilteredMovies(MovieFilter filter)
        {
            return _movieDal.GetFilteredMovies(filter);
        }

        public int TGetFilteredMovieCount(MovieFilter filter)
        {
            return _movieDal.GetFilteredMovieCount(filter);
        }

        public Movie? TGetMovieDetail(int id)
        {
            return _movieDal.GetMovieDetail(id);
        }

        public List<Movie> TGetSimilarMovies(int movieId, int? genreId, int count)
        {
            return _movieDal.GetSimilarMovies(movieId, genreId, count);
        }
    }
}
