using LogiTrack.Application.DTOs.Dashboard;

namespace LogiTrack.Application.Interfaces;

public interface IDashboardService
{
    Task<OperationalDashboardDto> GetOperationalAsync();
    Task<FinancialDashboardDto> GetFinancialAsync(DateTime from, DateTime to);
}