using GerenciadorWorkshopsMvc.Domain;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorWorkshopsMvc.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<ColaboradorModels> Colaboradores => Set<ColaboradorModels>();
    public DbSet<WorkshopModels> Workshops => Set<WorkshopModels>();
    public DbSet<AtaModels> Atas => Set<AtaModels>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<WorkshopModels>(entity =>
        {
            entity.Property(e => e.Nome).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Descricao).HasMaxLength(500).IsRequired();
        });

        modelBuilder.Entity<ColaboradorModels>(entity =>
        {
            entity.Property(e => e.Nome).HasMaxLength(120).IsRequired();
        });

        modelBuilder.Entity<AtaModels>()
            .HasIndex(a => a.WorkshopId)
            .IsUnique();

        modelBuilder.Entity<ColaboradorModels>()
            .HasMany(c => c.Workshops)
            .WithMany(w => w.Colaboradores)
            .UsingEntity<Dictionary<string, object>>(
                "ColaboradorWorkshop",
                j => j.HasOne<WorkshopModels>().WithMany().HasForeignKey("WorkshopId").OnDelete(DeleteBehavior.Restrict),
                j => j.HasOne<ColaboradorModels>().WithMany().HasForeignKey("ColaboradorId").OnDelete(DeleteBehavior.Restrict),
                j =>
                {
                    j.HasKey("ColaboradorId", "WorkshopId");
                    j.ToTable("ColaboradorWorkshops");
                });

        modelBuilder.Entity<AtaModels>()
            .HasOne(a => a.Workshop)
            .WithMany(w => w.Atas)
            .HasForeignKey(a => a.WorkshopId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AtaModels>()
            .HasMany(a => a.ColaboradoresList)
            .WithMany(c => c.Atas)
            .UsingEntity<Dictionary<string, object>>(
                "AtaColaborador",
                j => j.HasOne<ColaboradorModels>().WithMany().HasForeignKey("ColaboradorId").OnDelete(DeleteBehavior.Restrict),
                j => j.HasOne<AtaModels>().WithMany().HasForeignKey("AtaId").OnDelete(DeleteBehavior.Cascade),
                j =>
                {
                    j.HasKey("AtaId", "ColaboradorId");
                    j.ToTable("AtaColaboradores");
                });
    }
}
