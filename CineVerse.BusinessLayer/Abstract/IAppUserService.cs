using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineVerse.BusinessLayer.Abstract
{
    public interface IAppUserService : IGenericService<AppUser>
    {
        void TChangeStatus(int id);
    }
}
