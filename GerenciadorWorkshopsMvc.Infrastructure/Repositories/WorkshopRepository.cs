using GerenciadorWorkshopsMvc.Application.Contracts.Repositories;
using GerenciadorWorkshopsMvc.Domain;
using GerenciadorWorkshopsMvc.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorWorkshopsMvc.Infrastructure.Repositories;

public class WorkshopRepository : IWorkshopRepository
{
    private readonly AppDbContext _context;

    public WorkshopRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(WorkshopModels workshop, CancellationToken cancellationToken = default) =>
        await _context.Workshops.AddAsync(workshop, cancellationToken);

    public Task<int> CountAsync(string? nome, DateTime? data, CancellationToken cancellationToken = default) =>
        BuildFilteredQuery(nome, data).CountAsync(cancellationToken);

    public async Task<List<WorkshopModels>> ListAsync(string? nome, DateTime? data, int page, int pageSize, CancellationToken cancellationToken = default) =>
        await BuildFilteredQuery(nome, data)
            .OrderByDescending(w => w.DataRealizacao)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

    public Task<WorkshopModels?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _context.Workshops.FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

    public Task<WorkshopModels?> GetByIdWithColaboradoresAsync(int id, CancellationToken cancellationToken = default) =>
        _context.Workshops.Include(w => w.Colaboradores).FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

    public Task<int> CountAllAsync(CancellationToken cancellationToken = default) =>
        _context.Workshops.CountAsync(cancellationToken);

    public Task<int> CountByDateAsync(DateTime date, CancellationToken cancellationToken = default)
    {
        var start = date.Date;
        var end = start.AddDays(1);
        return _context.Workshops.CountAsync(w => w.DataRealizacao >= start && w.DataRealizacao < end, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);

    private IQueryable<WorkshopModels> BuildFilteredQuery(string? nome, DateTime? data)
    {
        var query = _context.Workshops.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(nome))
        {
            query = query.Where(w => EF.Functions.Like(w.Nome, $"%{nome}%"));
        }

        if (data.HasValue)
        {
            var startDate = data.Value.Date;
            var endDate = startDate.AddDays(1);
            query = query.Where(w => w.DataRealizacao >= startDate && w.DataRealizacao < endDate);
        }

        return query;
    }
}
