using CineVerse.BusinessLayer.Abstract;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace CineVerse.BusinessLayer.Concrete
{
    public class MovieActorManager : IMovieActorService
    {
        private readonly IMovieActorDal _movieActorDal;


        public MovieActorManager(IMovieActorDal movieActorDal, IValidator validator)
        {
            _movieActorDal = movieActorDal;

        }
        public List<MovieActor> TGetCastByMovieId()
        {
            throw new NotImplementedException();
        }

        public void TInsert(MovieActor entity)
        {
            throw new NotImplementedException();
        }

        public void TUpdate(MovieActor entity)
        {
            throw new NotImplementedException();
        }

        public void TDelete(MovieActor entity)
        {
            throw new NotImplementedException();
        }

        public List<MovieActor> TGetAll()
        {
            throw new NotImplementedException();
        }

        public MovieActor TGetById(int id)
        {
            throw new NotImplementedException();
        }

        public List<MovieActor> TGetListByFilter(Expression<Func<MovieActor, bool>> filter)
        {
            throw new NotImplementedException();
        }
    }
}
