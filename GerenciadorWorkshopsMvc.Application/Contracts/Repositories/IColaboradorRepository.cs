namespace GerenciadorWorkshopsMvc.Application.Contracts.Repositories;

using GerenciadorWorkshopsMvc.Domain;

public interface IColaboradorRepository
{
    Task AddAsync(ColaboradorModels colaborador, CancellationToken cancellationToken = default);
    Task<ColaboradorModels?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ColaboradorModels?> GetByIdWithWorkshopsAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
    Task<List<ColaboradorModels>> ListAsync(bool orderByName, int page, int pageSize, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
