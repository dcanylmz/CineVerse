using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.Context;
using CineVerse.DataAccessLayer.Repositories;
using CineVerse.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineVerse.DataAccessLayer.EntityFramework
{
    public class EfGenreDal : GenericRepository<Genre>, IGenreDal
    {
        private readonly CineverseContext _context;
        public EfGenreDal(CineverseContext context) : base(context)
        {
            _context = context;
        }

        public List<Genre> GetPopularGenres(int count)
        {
            return _context.Genres
                .Where(x => x.GenreStatus)
                .Include(x => x.Movies.Where(m => m.MovieStatus))
                .OrderByDescending(x => x.Movies.Count(m => m.MovieStatus))
                .Take(count)
                .ToList();
        }
    }
}
