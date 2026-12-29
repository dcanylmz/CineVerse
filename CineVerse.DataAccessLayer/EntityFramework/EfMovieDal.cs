using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.Context;
using CineVerse.DataAccessLayer.Repositories;
using CineVerse.EntityLayer.Entities;
using CineVerse.EntityLayer.Filters;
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
        public List<Movie> GetFilteredMovies(MovieFilter filter)
        {
            IQueryable<Movie> query = _context.Movies
                .Where(x => x.MovieStatus)
                .Include(x => x.Genre);

            if (!string.IsNullOrEmpty(filter.Search))
            {
                query = query.Where(x => x.MovieTitle.Contains(filter.Search)
                    || (x.MovieOriginalTitle != null && x.MovieOriginalTitle.Contains(filter.Search)));
            }

            if (filter.GenreId.HasValue)
            {
                query = query.Where(x => x.GenreId == filter.GenreId.Value);
            }
            if (filter.MinImdb.HasValue)
            {
                query = query.Where(x => x.MovieImdbRating >= filter.MinImdb.Value);
            }

            if (filter.MinYear.HasValue)
            {
                query = query.Where(x => x.MovieReleaseDate.Year >= filter.MinYear.Value);
            }
            if (filter.MaxYear.HasValue)
            {
                query = query.Where(x => x.MovieReleaseDate.Year <= filter.MaxYear.Value);
            }
            query = filter.SortBy switch
            {
                "oldest" => query.OrderBy(x => x.MovieReleaseDate),
                "rating" => query.OrderByDescending(x => x.MovieImdbRating),
                "popular" => query.OrderBy(x => x.MovieImdbRating),
                "title" => query.OrderBy(x => x.MovieTitle),
                // "popular" ve "title" satırlarını sen yaz
                _ => query.OrderByDescending(x => x.MovieReleaseDate)
            };

            return query.ToList();
        }
    }
}
