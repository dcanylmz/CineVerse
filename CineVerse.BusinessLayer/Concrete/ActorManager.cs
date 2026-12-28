using CineVerse.BusinessLayer.Abstract;
using CineVerse.BusinessLayer.Messages;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
using FluentValidation.Results;
using System.Linq.Expressions;

namespace CineVerse.BusinessLayer.Concrete
{
    public class ActorManager : IActorService
    {
        private readonly IActorDal _actorDal;
        private readonly IMovieActorDal _movieActorDal;

        private readonly IValidator<Actor> _validator;

        public ActorManager(IActorDal actorDal, IValidator<Actor> validator, IMovieActorDal movieActorDal)
        {
            _actorDal = actorDal;
            _validator = validator;
            _movieActorDal = movieActorDal;
        }

        public List<Actor> TGetListByFilter(Expression<Func<Actor, bool>> filter)
        {
            return _actorDal.GetListByFilter(filter);
        }

        public void TDelete(Actor entity)
        {
            bool hasMovies = _movieActorDal
                .GetListByFilter(x => x.ActorId == entity.ActorId)
                .Any();

            if (hasMovies)
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure("", ActorMessages.HasMovies)
                });
            }
            _actorDal.Delete(entity);
        }

        public List<Actor> TGetAll()
        {
            return _actorDal.GetAll();
        }

        public Actor TGetById(int id)
        {
            return _actorDal.GetById(id);
        }

        public void TInsert(Actor entity)
        {
            _validator.ValidateAndThrow(entity);
            _actorDal.Insert(entity);
        }

        public void TUpdate(Actor entity)
        {
            _validator.ValidateAndThrow(entity);
            _actorDal.Update(entity);
        }


    }
}
