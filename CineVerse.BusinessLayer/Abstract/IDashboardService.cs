using CineVerse.EntityLayer.Dashboard;

namespace CineVerse.BusinessLayer.Abstract
{
    public interface IDashboardService
    {
        DashboardStats TGetStats();
    }
}