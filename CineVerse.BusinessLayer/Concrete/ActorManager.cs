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
        private readonly ITmdbService _tmdbService;

        private readonly IValidator<Actor> _validator;

        public ActorManager(IActorDal actorDal, IValidator<Actor> validator, IMovieActorDal movieActorDal, ITmdbService tmdbService)
        {
            _actorDal = actorDal;
            _validator = validator;
            _movieActorDal = movieActorDal;
            _tmdbService = tmdbService;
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

        // Fotoğrafı olmayan oyuncuları TMDB'de arar, kaç fotoğraf eklendiğini döner
        public async Task<int> TFillPhotosAsync()
        {
            var actors = _actorDal.GetListByFilter(x => string.IsNullOrEmpty(x.ActorImageUrl));
            var count = 0;

            foreach (var actor in actors)
            {
                var photoUrl = await _tmdbService.TGetPersonPhotoUrlAsync(actor.ActorName + " " + actor.ActorSurname);

                if (photoUrl == null)
                {
                    continue;
                }

                actor.ActorImageUrl = photoUrl;
                _actorDal.Update(actor);
                count++;
            }

            return count;
        }

    }
}
