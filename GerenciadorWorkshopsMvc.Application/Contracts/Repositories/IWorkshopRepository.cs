namespace GerenciadorWorkshopsMvc.Application.Contracts.Repositories;

using GerenciadorWorkshopsMvc.Domain;

public interface IWorkshopRepository
{
    Task AddAsync(WorkshopModels workshop, CancellationToken cancellationToken = default);
    Task<int> CountAsync(string? nome, DateTime? data, CancellationToken cancellationToken = default);
    Task<List<WorkshopModels>> ListAsync(string? nome, DateTime? data, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<WorkshopModels?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<WorkshopModels?> GetByIdWithColaboradoresAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CountAllAsync(CancellationToken cancellationToken = default);
    Task<int> CountByDateAsync(DateTime date, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
