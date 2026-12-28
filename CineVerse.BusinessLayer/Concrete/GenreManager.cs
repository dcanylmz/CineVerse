using CineVerse.BusinessLayer.Abstract;
using CineVerse.BusinessLayer.Messages;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace CineVerse.BusinessLayer.Concrete
{
    public class GenreManager : IGenreService
    {
        private readonly IGenreDal _genreDal;
        private readonly IValidator<Genre> _validator;

        public GenreManager(IGenreDal genreDal, IValidator<Genre> validator)
        {
            _genreDal = genreDal;
            _validator = validator;
        }

        public List<Genre> TGetListByFilter(Expression<Func<Genre, bool>> filter)
        {
            throw new NotImplementedException();
        }

        public void TDelete(Genre entity)
        {
            _genreDal.Delete(entity);
        }

        public List<Genre> TGetAll()
        {
            return _genreDal.GetAll();
        }

        public Genre TGetById(int id)
        {
            return _genreDal.GetById(id);
        }

        public void TInsert(Genre entity)
        {
            _validator.ValidateAndThrow(entity);
            bool exists = _genreDal
                    .GetListByFilter(x => x.GenreTitle == entity.GenreTitle)
                    .Any();

            if (exists)
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(Genre.GenreTitle), GenreMessages.AlreadyExists)
                });
            }
            _genreDal.Insert(entity);
        }

        public void TUpdate(Genre entity)
        {
            _validator.ValidateAndThrow(entity);
            bool exists = _genreDal
                    .GetListByFilter(x => x.GenreTitle == entity.GenreTitle && x.GenreId != entity.GenreId)
                    .Any();

            if (exists)
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(Genre.GenreTitle), GenreMessages.AlreadyExists)
                });
            }

            _genreDal.Update(entity);
        }
    }
}
