using CineVerse.BusinessLayer.Abstract;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.EntityFramework;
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


        public MovieActorManager(IMovieActorDal movieActorDal)
        {
            _movieActorDal = movieActorDal;

        }
        public List<MovieActor> TGetCastByMovieId(int movieId)
        {
            return _movieActorDal.GetCastByMovieId(movieId);
        }

        public void TInsert(MovieActor entity)
        {
            _movieActorDal.Insert(entity);
        }

        public void TUpdate(MovieActor entity)
        {
            _movieActorDal.Update(entity);
        }

        public void TDelete(MovieActor entity)
        {
            _movieActorDal.Delete(entity);
        }

        public List<MovieActor> TGetAll()
        {
            return _movieActorDal.GetAll();
        }

        public MovieActor TGetById(int id)
        {
            return _movieActorDal.GetById(id);
        }

        public List<MovieActor> TGetListByFilter(Expression<Func<MovieActor, bool>> filter)
        {
            return _movieActorDal.GetListByFilter(filter);
        }
    }
}
