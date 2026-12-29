using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.Context;
using CineVerse.DataAccessLayer.Repositories;
using CineVerse.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineVerse.DataAccessLayer.EntityFramework
{
    public class EfMovieDal : GenericRepository<Movie>, IMovieDal
    {
        private readonly CineverseContext _context;
        public EfMovieDal(CineverseContext context) : base(context)
        {
            _context = context;
        }

        public List<Movie> GetAllMoviesWithGenres()
        {
            var values = _context.Movies.Include(x => x.Genre).ToList();
            return values;
        }
        public List<Movie> GetTrendingMovies(int count)
        {
            return _context.Movies
                .Where(x => x.MovieStatus && x.MovieIsTrending)
                .Include(x => x.Genre)
                .OrderByDescending(x => x.MovieViewCount)
                .Take(count)
                .ToList();
        }

        public List<Movie> GetTopRatedMovies(int count)
        {
            return _context.Movies
                .Where(x => x.MovieStatus)
                .Include(x => x.Genre)
                .OrderByDescending(x => x.MovieImdbRating)
                .Take(count)
                .ToList();
        }
        public List<Movie> GetFeaturedMovies(int count)
        {
            return _context.Movies
                .Where(x => x.MovieStatus && x.MovieIsFeatured)
                .Include(x => x.Genre)
                .OrderByDescending(x => x.MovieImdbRating)
                .Take(count)
                .ToList();
        }
        public List<Movie> GetLatestMovies(int count)
        {
            return _context.Movies
                .Where(x => x.MovieStatus)
                .Include(x => x.Genre)
                .OrderByDescending(x => x.MovieReleaseDate)
                .Take(count)
                .ToList();
        }
    }
}
