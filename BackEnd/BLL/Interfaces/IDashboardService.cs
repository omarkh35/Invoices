using BLL.DTOs;

namespace BLL.Interfaces
{
    public interface IDashboardService
    {
        // Monthly statistics for the "Dashboard" view
        Task<DashboardStatsDto> GetMonthlyStatsAsync(int year, int month);
    }
}
