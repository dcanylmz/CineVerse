using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.Context;
using CineVerse.DataAccessLayer.Repositories;
using CineVerse.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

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
                .Include(x => x.Movies)
                .OrderByDescending(x => x.Movies.Count)
                .Take(count)
                .ToList();
        }
    }
}
