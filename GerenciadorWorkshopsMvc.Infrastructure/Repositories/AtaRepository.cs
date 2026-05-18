using GerenciadorWorkshopsMvc.Application.Contracts.Repositories;
using GerenciadorWorkshopsMvc.Domain;
using GerenciadorWorkshopsMvc.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorWorkshopsMvc.Infrastructure.Repositories;

public class AtaRepository : IAtaRepository
{
    private readonly AppDbContext _context;

    public AtaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(AtaModels ata, CancellationToken cancellationToken = default) =>
        await _context.Atas.AddAsync(ata, cancellationToken);

    public Task<AtaModels?> GetByIdAsync(int ataId, CancellationToken cancellationToken = default) =>
        _context.Atas.Include(a => a.Workshop).Include(a => a.ColaboradoresList).FirstOrDefaultAsync(a => a.Id == ataId, cancellationToken);

    public Task<AtaModels?> GetByIdReadOnlyAsync(int ataId, CancellationToken cancellationToken = default) =>
        _context.Atas.AsNoTracking().Include(a => a.Workshop).Include(a => a.ColaboradoresList).FirstOrDefaultAsync(a => a.Id == ataId, cancellationToken);

    public Task<AtaModels?> GetByWorkshopIdAsync(int workshopId, CancellationToken cancellationToken = default) =>
        _context.Atas.Include(a => a.Workshop).Include(a => a.ColaboradoresList).FirstOrDefaultAsync(a => a.WorkshopId == workshopId, cancellationToken);

    public Task<AtaModels?> GetByWorkshopIdReadOnlyAsync(int workshopId, CancellationToken cancellationToken = default) =>
        _context.Atas.AsNoTracking().Include(a => a.Workshop).Include(a => a.ColaboradoresList).FirstOrDefaultAsync(a => a.WorkshopId == workshopId, cancellationToken);

    public Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        _context.Atas.CountAsync(cancellationToken);

    public Task<List<AtaModels>> ListAsync(int page, int pageSize, CancellationToken cancellationToken = default) =>
        _context.Atas.AsNoTracking()
            .Include(a => a.Workshop)
            .Include(a => a.ColaboradoresList)
            .OrderByDescending(a => a.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
