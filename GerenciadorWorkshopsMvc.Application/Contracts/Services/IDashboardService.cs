using GerenciadorWorkshopsMvc.Application.DTOs;

namespace GerenciadorWorkshopsMvc.Application.Contracts.Services;

public interface IDashboardService
{
    Task<DashboardStatsDto> GetStatsAsync(CancellationToken cancellationToken = default);
}
