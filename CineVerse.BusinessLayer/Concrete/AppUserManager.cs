using CineVerse.BusinessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;

namespace CineVerse.BusinessLayer.Concrete
{
    public class AppUserManager : IAppUserService
    {
        private readonly IAppUserService appUserService;

        public AppUserManager(IAppUserService userService)
        {
            _userService = userService;
        }

        public void TDelete(AppUser entity)
        {
            throw new NotImplementedException();
        }

        public List<AppUser> TGetAll()
        {
            throw new NotImplementedException();
        }

        public AppUser TGetById(int id)
        {
            throw new NotImplementedException();
        }

        public List<AppUser> TGetListByFilter(Expression<Func<AppUser, bool>> filter)
        {
            throw new NotImplementedException();
        }

        public void TInsert(AppUser entity)
        {
            throw new NotImplementedException();
        }

        public void TUpdate(AppUser entity)
        {
            throw new NotImplementedException();
        }
        public void TChangeStatus(int id)
        {
            var user = _appUserDal.GetById(id);
            if (user == null)
            {
                return;
            }

            user.Status = !user.Status;
            _appUserDal.Update(user);
        }
    }
}
