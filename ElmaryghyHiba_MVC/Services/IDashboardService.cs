using ElmaryghyHiba_MVC.ViewModels;

namespace ElmaryghyHiba_MVC.Services
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> CalculerAsync();
    }
}
