using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineVerse.BusinessLayer.Abstract
{
    public interface IGenreService : IGenericService<Genre>
    {
        List<Genre> TGetPopularGenres(int count);
        void TChangeStatus(int id);
    }
}
