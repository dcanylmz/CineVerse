using CineVerse.BusinessLayer.Abstract;
using CineVerse.BusinessLayer.Messages;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.EntityFramework;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace CineVerse.BusinessLayer.Concrete
{
    public class MovieActorManager : IMovieActorService
    {
        private readonly IMovieActorDal _movieActorDal;
        private readonly IValidator<MovieActor> _validator;

        public MovieActorManager(IMovieActorDal movieActorDal, IValidator<MovieActor> validator)
        {
            _movieActorDal = movieActorDal;
            _validator = validator;
        }
        public List<MovieActor> TGetCastByMovieId(int movieId)
        {
            return _movieActorDal.GetCastByMovieId(movieId);
        }

        public void TInsert(MovieActor entity)
        {
            _validator.ValidateAndThrow(entity);
            CheckNotInCast(entity);
            _movieActorDal.Insert(entity);
        }

        public void TUpdate(MovieActor entity)
        {
            _validator.ValidateAndThrow(entity);
            CheckNotInCast(entity);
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

        private void CheckNotInCast(MovieActor entity)
        {
            bool exists = _movieActorDal
                .GetListByFilter(x => x.MovieId == entity.MovieId
                                    && x.ActorId == entity.ActorId
                                    && x.MovieActorId != entity.MovieActorId)
                .Any();

            if (exists)
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(MovieActor.ActorId), MovieActorMessages.AlreadyInCast)
        });
            }
        }
    }
}
