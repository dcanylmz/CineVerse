using CineVerse.BusinessLayer.Abstract;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.EntityFramework;
using CineVerse.EntityLayer.Entities;
using System.Linq.Expressions;

namespace CineVerse.BusinessLayer.Concrete
{
    public class AppUserManager : IAppUserService
    {
        private readonly IAppUserDal _appUserDal;

        public AppUserManager(IAppUserDal appUserDal)
        {
            _appUserDal = appUserDal;
        }

        public void TDelete(AppUser entity)
        {
            _appUserDal.Delete(entity);
        }

        public List<AppUser> TGetAll()
        {
            return _appUserDal.GetAll();
        }

        public AppUser TGetById(int id)
        {
            return _appUserDal.GetById(id);
        }

        public List<AppUser> TGetListByFilter(Expression<Func<AppUser, bool>> filter)
        {
            return _appUserDal.GetListByFilter(filter);
        }

        public void TInsert(AppUser entity)
        {
            entity.CreatedDate = DateTime.Now;
            _appUserDal.Insert(entity);
        }

        public void TUpdate(AppUser entity)
        {
            _appUserDal.Update(entity);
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
