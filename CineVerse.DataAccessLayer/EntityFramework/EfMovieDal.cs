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
        private IQueryable<Movie> ApplyFilters(MovieFilter filter)
        {
            IQueryable<Movie> query = _context.Movies
                .Where(x => x.MovieStatus)
                .Include(x => x.Genre);

            if (!string.IsNullOrEmpty(filter.Search))
            {
                query = query.Where(x => x.MovieTitle.Contains(filter.Search)
                    || (x.MovieOriginalTitle != null
                        && EF.Functions.Collate(x.MovieOriginalTitle, "Latin1_General_CI_AI").Contains(filter.Search)));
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

            return query;
        }
        public List<Movie> GetFilteredMovies(MovieFilter filter)
        {
            var query = ApplyFilters(filter); 

            var ordered = filter.SortBy switch
            {
                "oldest" => query.OrderBy(x => x.MovieReleaseDate),
                "rating" => query.OrderByDescending(x => x.MovieImdbRating),
                "popular" => query.OrderByDescending(x => x.MovieViewCount),
                "title" => query.OrderBy(x => x.MovieTitle),
                _ => query.OrderByDescending(x => x.MovieReleaseDate)
            };

            return ordered
                .ThenBy(x => x.MovieId)                            
                .Skip((filter.PageNumber - 1) * filter.PageSize)  
                .Take(filter.PageSize)                            
                .ToList();                                        
        }
        public int GetFilteredMovieCount(MovieFilter filter)
        {
            return ApplyFilters(filter).Count();
        }

        public Movie? GetMovieDetail(int id)
        {
            return _context.Movies
                .Include(x => x.Genre)
                .FirstOrDefault(x => x.MovieId == id && x.MovieStatus);
        }

        public List<Movie> GetSimilarMovies(int movieId, int? genreId, int count)
        {
            return _context.Movies
                .Where(x => x.MovieStatus && x.GenreId == genreId && x.MovieId != movieId)
                .Include(x => x.Genre)
                .OrderByDescending(x => x.MovieImdbRating)
                .Take(count)
                .ToList();
        }
    }
}
