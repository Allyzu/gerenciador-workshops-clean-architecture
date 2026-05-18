using GerenciadorWorkshopsMvc.Application.Contracts.Repositories;
using GerenciadorWorkshopsMvc.Domain;
using GerenciadorWorkshopsMvc.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorWorkshopsMvc.Infrastructure.Repositories;

public class ColaboradorRepository : IColaboradorRepository
{
    private readonly AppDbContext _context;

    public ColaboradorRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(ColaboradorModels colaborador, CancellationToken cancellationToken = default) =>
        await _context.Colaboradores.AddAsync(colaborador, cancellationToken);

    public Task<ColaboradorModels?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _context.Colaboradores.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public Task<ColaboradorModels?> GetByIdWithWorkshopsAsync(int id, CancellationToken cancellationToken = default) =>
        _context.Colaboradores.Include(c => c.Workshops).FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        _context.Colaboradores.CountAsync(cancellationToken);

    public async Task<List<ColaboradorModels>> ListAsync(bool orderByName, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _context.Colaboradores.AsNoTracking().Include(c => c.Workshops).AsQueryable();
        if (orderByName)
        {
            query = query.OrderBy(c => c.Nome);
        }

        return await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
