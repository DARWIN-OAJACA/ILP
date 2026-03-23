using SistemaILP.Finanzas.CentroCostoXPorcentajeCuenta.Models.Entities;
using System.Data.Entity;

namespace SistemaILP.Finanzas.CentroCostoXPorcentajeCuenta.Models;

public class FinanzasDbContext : DbContext
{
    public FinanzasDbContext(DbContextOptions<FinanzasDbContext> options) : base(options) { }

    public DbSet<CentroCosto> CentroCosto => Set<CentroCosto>();
    public DbSet<GrupoCuenta> GrupoCuenta => Set<GrupoCuenta>();
    public DbSet<CentroCostoPorcentajeCuenta> CentroCostoPorcentajeCuenta => Set<CentroCostoPorcentajeCuenta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Tabla CentroCosto
        modelBuilder.Entity<CentroCosto>(e =>
        {
            e.ToTable("CentroCosto");
            e.HasKey(x => x.CentroCostoId);
            e.Property(x => x.CentroCostoCodigo).HasColumnName("CentroCosto");
        });

        // Tabla GrupoCuenta
        modelBuilder.Entity<GrupoCuenta>(e =>
        {
            e.ToTable("GrupoCuenta");
            e.HasKey(x => x.GrupoId);
        });

        // Tabla CentroCostoPorcentajeCuenta
        modelBuilder.Entity<CentroCostoPorcentajeCuenta>(e =>
        {
            e.ToTable("CentroCostoPorcentajeCuenta");
            e.HasKey(x => x.CtrCtoPctId);
        });
    }
}
