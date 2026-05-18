using GerenciadorWorkshopsMvc.Application.Contracts.Repositories;
using GerenciadorWorkshopsMvc.Application.Contracts.Services;
using GerenciadorWorkshopsMvc.Application.Services;
using GerenciadorWorkshopsMvc.Infrastructure.Persistence;
using GerenciadorWorkshopsMvc.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GerenciadorWorkshopsMvc.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IWorkshopRepository, WorkshopRepository>();
        services.AddScoped<IColaboradorRepository, ColaboradorRepository>();
        services.AddScoped<IAtaRepository, AtaRepository>();

        services.AddScoped<IWorkshopService, WorkshopService>();
        services.AddScoped<IColaboradorService, ColaboradorService>();
        services.AddScoped<IAtaService, AtaService>();
        services.AddScoped<IDashboardService, DashboardService>();

        return services;
    }
}
