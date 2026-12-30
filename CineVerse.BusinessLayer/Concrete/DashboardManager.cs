using CineVerse.BusinessLayer.Abstract;
using CineVerse.EntityLayer.Dashboard;
using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;

namespace CineVerse.BusinessLayer.Concrete
{

    public class DashboardManager : IDashboardService
    {
        private readonly DashboardManager _dashboardDal;

        public DashboardManager(DashboardManager dashboardDal)
        {
            _dashboardDal = dashboardDal;
        }

        public void TDelete(Movie entity)
        {
            throw new NotImplementedException();
        }

        public List<Movie> TGetAll()
        {
            throw new NotImplementedException();
        }

        public Movie TGetById(int id)
        {
            throw new NotImplementedException();
        }

        public List<Movie> TGetListByFilter(Expression<Func<Movie, bool>> filter)
        {
            throw new NotImplementedException();
        }

        public DashboardStats TGetStats()
        {
            return _dashboardDal.TGetStats();
        }

        public void TInsert(Movie entity)
        {
            throw new NotImplementedException();
        }

        public void TUpdate(Movie entity)
        {
            throw new NotImplementedException();
        }
    }
}
