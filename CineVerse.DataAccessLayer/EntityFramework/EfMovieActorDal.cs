using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.Context;
using CineVerse.DataAccessLayer.Repositories;
using CineVerse.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineVerse.DataAccessLayer.EntityFramework
{
    public class EfMovieActorDal : GenericRepository<MovieActor>, IMovieActorDal
    {
        private readonly CineverseContext _context;
        public EfMovieActorDal(CineverseContext context) : base(context)
        {
            _context = context;
        }

        public List<MovieActor> GetCastByMovieId(int movieId)
        {
            return _context.MovieActors
                .Where(x => x.MovieId == movieId)
                .Include(x => x.Actor)
                .OrderBy(x => x.CastOrder)
                .ToList();
        }
    }
}
