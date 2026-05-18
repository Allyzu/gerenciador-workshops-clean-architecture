namespace GerenciadorWorkshopsMvc.Application.Contracts.Repositories;

using GerenciadorWorkshopsMvc.Domain;

public interface IAtaRepository
{
    Task AddAsync(AtaModels ata, CancellationToken cancellationToken = default);
    Task<AtaModels?> GetByIdAsync(int ataId, CancellationToken cancellationToken = default);
    Task<AtaModels?> GetByIdReadOnlyAsync(int ataId, CancellationToken cancellationToken = default);
    Task<AtaModels?> GetByWorkshopIdAsync(int workshopId, CancellationToken cancellationToken = default);
    Task<AtaModels?> GetByWorkshopIdReadOnlyAsync(int workshopId, CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
    Task<List<AtaModels>> ListAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
