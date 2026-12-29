using CineVerse.EntityLayer.Entities;
using CineVerse.EntityLayer.Filters;

namespace CineVerse.DataAccessLayer.Abstract
{
    public interface IMovieDal : IGenericDal<Movie>
    {
        List<Movie> GetAllMoviesWithGenres();
        List<Movie> GetTrendingMovies(int count);
        List<Movie> GetTopRatedMovies(int count);
        List<Movie> GetFeaturedMovies(int count);
        List<Movie> GetLatestMovies(int count);
        List<Movie> GetFilteredMovies(MovieFilter filter);
        List<Movie> GetSimilarMovies(int movieId, int? genreId, int count);
        int GetFilteredMovieCount(MovieFilter filter);

        Movie? GetMovieDetail(int id);
    }
}
