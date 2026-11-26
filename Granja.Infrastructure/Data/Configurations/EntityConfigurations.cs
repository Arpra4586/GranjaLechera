using Granja.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Granja.Infrastructure.Data.Configurations;

public class GranjaConfiguration : IEntityTypeConfiguration<GranjaLechera>
{
    public void Configure(EntityTypeBuilder<GranjaLechera> b)
    {
        b.ToTable("Granjas");
        b.HasKey(g => g.Id);
        b.Property(g => g.Nombre).HasMaxLength(100).IsRequired();
        b.Ignore(g => g.ProduccionDiariaEsperada);

        b.HasMany(g => g.Parametros)
            .WithOne()
            .HasForeignKey(p => p.GranjaId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Navigation(g => g.Parametros).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class ParametroProductoConfiguration : IEntityTypeConfiguration<ParametroProducto>
{
    public void Configure(EntityTypeBuilder<ParametroProducto> b)
    {
        b.ToTable("ParametrosProducto");
        b.HasKey(p => p.Id);
        b.Property(p => p.Unidad).HasMaxLength(20).IsRequired();
        b.HasIndex(p => new { p.GranjaId, p.Tipo }).IsUnique();
    }
}

public class VacaConfiguration : IEntityTypeConfiguration<Vaca>
{
    public void Configure(EntityTypeBuilder<Vaca> b)
    {
        b.ToTable("Vacas");
        b.HasKey(v => v.Id);
        b.Property(v => v.Codigo).HasMaxLength(20).IsRequired();
        b.Property(v => v.Nombre).HasMaxLength(100).IsRequired();
        b.HasIndex(v => v.Codigo).IsUnique();
    }
}

public class ProduccionLecheConfiguration : IEntityTypeConfiguration<ProduccionLeche>
{
    public void Configure(EntityTypeBuilder<ProduccionLeche> b)
    {
        b.ToTable("ProduccionLeche");
        b.HasKey(p => p.Id);
        b.HasOne<Vaca>().WithMany().HasForeignKey(p => p.VacaId).OnDelete(DeleteBehavior.Restrict);

        // RN-01: una sola vez por fecha y por vaca.
        b.HasIndex(p => new { p.VacaId, p.Fecha }).IsUnique();
        b.HasIndex(p => p.Fecha);
    }
}

public class LoteProductoConfiguration : IEntityTypeConfiguration<LoteProducto>
{
    public void Configure(EntityTypeBuilder<LoteProducto> b)
    {
        b.ToTable("Lotes");
        b.HasKey(l => l.Id);
        b.Ignore(l => l.CantidadVendida);
        b.HasIndex(l => new { l.Tipo, l.FechaProduccion });
    }
}

public class VentaConfiguration : IEntityTypeConfiguration<Venta>
{
    public void Configure(EntityTypeBuilder<Venta> b)
    {
        b.ToTable("Ventas");
        b.HasKey(v => v.Id);
        b.HasIndex(v => v.Fecha);

        b.HasMany(v => v.Detalles)
            .WithOne()
            .HasForeignKey(d => d.VentaId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Navigation(v => v.Detalles).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class VentaDetalleConfiguration : IEntityTypeConfiguration<VentaDetalle>
{
    public void Configure(EntityTypeBuilder<VentaDetalle> b)
    {
        b.ToTable("VentaDetalles");
        b.HasKey(d => d.Id);
        b.HasOne<LoteProducto>().WithMany().HasForeignKey(d => d.LoteId).OnDelete(DeleteBehavior.Restrict);
    }
}
