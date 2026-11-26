using Granja.Domain.Entities;
using Granja.Domain.Enums;
using Granja.Domain.Interfaces;
using Granja.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Granja.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly GranjaDbContext Db;

    public Repository(GranjaDbContext db) => Db = db;

    public virtual async Task<T?> ObtenerPorIdAsync(int id) => await Db.Set<T>().FindAsync(id);

    public async Task AgregarAsync(T entidad) => await Db.Set<T>().AddAsync(entidad);
}

public class GranjaRepository : Repository<GranjaLechera>, IGranjaRepository
{
    public GranjaRepository(GranjaDbContext db) : base(db) { }

    public Task<GranjaLechera?> ObtenerAsync() =>
        Db.Granjas.Include(g => g.Parametros).OrderBy(g => g.Id).FirstOrDefaultAsync();
}

public class VacaRepository : Repository<Vaca>, IVacaRepository
{
    public VacaRepository(GranjaDbContext db) : base(db) { }

    public Task<List<Vaca>> ObtenerTodasAsync() => Db.Vacas.OrderBy(v => v.Id).ToListAsync();

    public Task<List<Vaca>> ObtenerActivasAsync() => Db.Vacas.Where(v => v.Activa).OrderBy(v => v.Id).ToListAsync();
}

public class ProduccionRepository : Repository<ProduccionLeche>, IProduccionRepository
{
    public ProduccionRepository(GranjaDbContext db) : base(db) { }

    public Task<bool> ExisteAsync(int vacaId, DateOnly fecha) =>
        Db.Producciones.AnyAsync(p => p.VacaId == vacaId && p.Fecha == fecha);

    public Task<List<ProduccionLeche>> ObtenerPorFechaAsync(DateOnly fecha) =>
        Db.Producciones.Where(p => p.Fecha == fecha).ToListAsync();

    public Task<List<ProduccionLeche>> ObtenerEnRangoAsync(DateOnly? desde, DateOnly? hasta)
    {
        var q = Db.Producciones.AsQueryable();
        if (desde.HasValue) q = q.Where(p => p.Fecha >= desde.Value);
        if (hasta.HasValue) q = q.Where(p => p.Fecha <= hasta.Value);
        return q.OrderBy(p => p.Fecha).ThenBy(p => p.VacaId).ToListAsync();
    }
}

public class LoteRepository : Repository<LoteProducto>, ILoteRepository
{
    public LoteRepository(GranjaDbContext db) : base(db) { }

    /// <summary>FIFO: con existencias, NO vencidos (vencimiento &gt;= fecha) y del más antiguo al más nuevo.</summary>
    public Task<List<LoteProducto>> ObtenerVendiblesAsync(TipoProducto tipo, DateOnly fecha) =>
        Db.Lotes
            .Where(l => l.Tipo == tipo && l.CantidadDisponible > 0 && l.FechaVencimiento >= fecha)
            .OrderBy(l => l.FechaProduccion).ThenBy(l => l.Id)
            .ToListAsync();

    public Task<List<LoteProducto>> ObtenerConExistenciasAsync() =>
        Db.Lotes.Where(l => l.CantidadDisponible > 0).OrderBy(l => l.FechaProduccion).ThenBy(l => l.Id).ToListAsync();

    public Task<List<LoteProducto>> ObtenerPorFechaProduccionAsync(DateOnly fecha) =>
        Db.Lotes.Where(l => l.FechaProduccion == fecha).ToListAsync();

    public Task<List<LoteProducto>> ObtenerEnRangoAsync(DateOnly? desde, DateOnly? hasta, TipoProducto? tipo)
    {
        var q = Db.Lotes.AsQueryable();
        if (desde.HasValue) q = q.Where(l => l.FechaProduccion >= desde.Value);
        if (hasta.HasValue) q = q.Where(l => l.FechaProduccion <= hasta.Value);
        if (tipo.HasValue) q = q.Where(l => l.Tipo == tipo.Value);
        return q.OrderBy(l => l.FechaProduccion).ThenBy(l => l.Id).ToListAsync();
    }

    public Task<List<LoteProducto>> ObtenerDanadosAsync(DateOnly? desde, DateOnly? hasta)
    {
        var q = Db.Lotes.Where(l => l.CantidadDanada > 0);
        if (desde.HasValue) q = q.Where(l => l.FechaVencimiento >= desde.Value);
        if (hasta.HasValue) q = q.Where(l => l.FechaVencimiento <= hasta.Value);
        return q.OrderBy(l => l.FechaVencimiento).ThenBy(l => l.Id).ToListAsync();
    }
}

public class VentaRepository : Repository<Venta>, IVentaRepository
{
    public VentaRepository(GranjaDbContext db) : base(db) { }

    public override Task<Venta?> ObtenerPorIdAsync(int id) =>
        Db.Ventas.Include(v => v.Detalles).FirstOrDefaultAsync(v => v.Id == id);

    public Task<List<Venta>> ObtenerEnRangoAsync(DateOnly? desde, DateOnly? hasta, TipoProducto? tipo)
    {
        var q = Db.Ventas.Include(v => v.Detalles).AsQueryable();
        if (desde.HasValue) q = q.Where(v => v.Fecha >= desde.Value);
        if (hasta.HasValue) q = q.Where(v => v.Fecha <= hasta.Value);
        if (tipo.HasValue) q = q.Where(v => v.TipoProducto == tipo.Value);
        return q.OrderBy(v => v.Fecha).ThenBy(v => v.Id).ToListAsync();
    }
}
