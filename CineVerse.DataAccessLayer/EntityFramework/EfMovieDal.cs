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
        public List<Movie> GetFilteredMovies(string? search, int? genreId)
        {
            IQueryable<Movie> query = _context.Movies
                .Where(x => x.MovieStatus)
                .Include(x => x.Genre);

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x => x.MovieTitle.Contains(search)
                    || (x.MovieOriginalTitle != null && x.MovieOriginalTitle.Contains(search)));
            }

            if (genreId.HasValue)
            {
                query = query.Where(x => x.GenreId == genreId.Value);
            }

            return query.OrderByDescending(x => x.MovieReleaseDate).ToList();
        }
    }
}
