using CineVerse.BusinessLayer.Abstract;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Text;

namespace CineVerse.BusinessLayer.Concrete
{
    public class ActorManager : IActorService
    {
        private readonly IActorDal _actorDal;
        private readonly IValidator<Actor> _validator;

        public ActorManager(IActorDal actorDal, IValidator<Actor> validator)
        {
            _actorDal = actorDal;
            _validator = validator;
        }

        public List<Actor> TGetListByFilter(Expression<Func<Actor, bool>> filter)
        {
            return _actorDal.GetListByFilter(filter);
        }

        public void TDelete(Actor entity)
        {
            if (entity != null)
            {
                _actorDal.Delete(entity);
            }
            else
            {
                //Uyari
            }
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
