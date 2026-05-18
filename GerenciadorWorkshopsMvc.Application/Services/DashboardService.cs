using GerenciadorWorkshopsMvc.Application.Contracts.Repositories;
using GerenciadorWorkshopsMvc.Application.Contracts.Services;
using GerenciadorWorkshopsMvc.Application.DTOs;

namespace GerenciadorWorkshopsMvc.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IWorkshopRepository _workshopRepository;
    private readonly IColaboradorRepository _colaboradorRepository;
    private readonly IAtaRepository _ataRepository;

    public DashboardService(
        IWorkshopRepository workshopRepository,
        IColaboradorRepository colaboradorRepository,
        IAtaRepository ataRepository)
    {
        _workshopRepository = workshopRepository;
        _colaboradorRepository = colaboradorRepository;
        _ataRepository = ataRepository;
    }

    public async Task<DashboardStatsDto> GetStatsAsync(CancellationToken cancellationToken = default)
    {
        var hoje = DateTime.Today;
        return new DashboardStatsDto
        {
            TotalWorkshops = await _workshopRepository.CountAllAsync(cancellationToken),
            TotalColaboradores = await _colaboradorRepository.CountAsync(cancellationToken),
            TotalAtas = await _ataRepository.CountAsync(cancellationToken),
            WorkshopsHoje = await _workshopRepository.CountByDateAsync(hoje, cancellationToken)
        };
    }
}
