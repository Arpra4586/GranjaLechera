using Granja.Domain.Entities;
using Granja.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Granja.Infrastructure.Data;

public class GranjaDbContext : DbContext
{
    public GranjaDbContext(DbContextOptions<GranjaDbContext> options) : base(options) { }

    public DbSet<GranjaLechera> Granjas => Set<GranjaLechera>();
    public DbSet<ParametroProducto> ParametrosProducto => Set<ParametroProducto>();
    public DbSet<Vaca> Vacas => Set<Vaca>();
    public DbSet<ProduccionLeche> Producciones => Set<ProduccionLeche>();
    public DbSet<LoteProducto> Lotes => Set<LoteProducto>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<VentaDetalle> VentaDetalles => Set<VentaDetalle>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GranjaDbContext).Assembly);

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        // SQLite no tiene tipo decimal nativo: se guarda como REAL para poder comparar y ordenar en SQL.
        builder.Properties<decimal>().HaveConversion<double>();
        // Los enums se guardan como texto ("Queso", "Yogurt") para que la BD sea legible.
        builder.Properties<TipoProducto>().HaveConversion<string>().HaveMaxLength(20);
    }
}
