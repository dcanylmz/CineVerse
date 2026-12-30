using CineVerse.EntityLayer.Dashboard;

namespace CineVerse.DataAccessLayer.Abstract
{
    public interface IDashboardDal
    {
        DashboardStats GetStats();
    }
}