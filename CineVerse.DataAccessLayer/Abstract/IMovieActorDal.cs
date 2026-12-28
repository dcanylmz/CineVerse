using CineVerse.EntityLayer.Entities;

namespace CineVerse.DataAccessLayer.Abstract
{
    public interface IMovieActorDal : IGenericDal<MovieActor>
    {
        List<MovieActor> GetCastByMovieId(int movieId);
    }
}
