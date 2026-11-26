using Granja.Domain.Entities;
using Granja.Domain.Enums;
using Granja.Domain.Interfaces;

namespace Granja.Tests.Fakes;

/// <summary>
/// Repositorios en memoria para probar los servicios sin base de datos.
/// Asignan el Id al agregar, como lo haría la base de datos.
/// </summary>
public abstract class FakeRepository<T> : IRepository<T> where T : class
{
    public List<T> Items { get; } = new();
    private int _siguienteId = 1;

    public Task<T?> ObtenerPorIdAsync(int id) =>
        Task.FromResult(Items.FirstOrDefault(e => ObtenerId(e) == id));

    public Task AgregarAsync(T entidad)
    {
        typeof(T).GetProperty("Id")!.SetValue(entidad, _siguienteId++);
        Items.Add(entidad);
        return Task.CompletedTask;
    }

    private static int ObtenerId(T e) => (int)typeof(T).GetProperty("Id")!.GetValue(e)!;
}

public class FakeGranjaRepository : FakeRepository<GranjaLechera>, IGranjaRepository
{
    public Task<GranjaLechera?> ObtenerAsync() => Task.FromResult(Items.FirstOrDefault());
}

public class FakeVacaRepository : FakeRepository<Vaca>, IVacaRepository
{
    public Task<List<Vaca>> ObtenerTodasAsync() => Task.FromResult(Items.ToList());
    public Task<List<Vaca>> ObtenerActivasAsync() => Task.FromResult(Items.Where(v => v.Activa).ToList());
}

public class FakeProduccionRepository : FakeRepository<ProduccionLeche>, IProduccionRepository
{
    public Task<bool> ExisteAsync(int vacaId, DateOnly fecha) =>
        Task.FromResult(Items.Any(p => p.VacaId == vacaId && p.Fecha == fecha));

    public Task<List<ProduccionLeche>> ObtenerPorFechaAsync(DateOnly fecha) =>
        Task.FromResult(Items.Where(p => p.Fecha == fecha).ToList());

    public Task<List<ProduccionLeche>> ObtenerEnRangoAsync(DateOnly? desde, DateOnly? hasta) =>
        Task.FromResult(Items
            .Where(p => (!desde.HasValue || p.Fecha >= desde) && (!hasta.HasValue || p.Fecha <= hasta))
            .OrderBy(p => p.Fecha).ToList());
}

public class FakeLoteRepository : FakeRepository<LoteProducto>, ILoteRepository
{
    public Task<List<LoteProducto>> ObtenerVendiblesAsync(TipoProducto tipo, DateOnly fecha) =>
        Task.FromResult(Items
            .Where(l => l.Tipo == tipo && l.CantidadDisponible > 0 && l.FechaVencimiento >= fecha)
            .OrderBy(l => l.FechaProduccion).ThenBy(l => l.Id).ToList());

    public Task<List<LoteProducto>> ObtenerConExistenciasAsync() =>
        Task.FromResult(Items.Where(l => l.CantidadDisponible > 0).OrderBy(l => l.FechaProduccion).ToList());

    public Task<List<LoteProducto>> ObtenerPorFechaProduccionAsync(DateOnly fecha) =>
        Task.FromResult(Items.Where(l => l.FechaProduccion == fecha).ToList());

    public Task<List<LoteProducto>> ObtenerEnRangoAsync(DateOnly? desde, DateOnly? hasta, TipoProducto? tipo) =>
        Task.FromResult(Items
            .Where(l => (!desde.HasValue || l.FechaProduccion >= desde)
                        && (!hasta.HasValue || l.FechaProduccion <= hasta)
                        && (!tipo.HasValue || l.Tipo == tipo))
            .OrderBy(l => l.FechaProduccion).ThenBy(l => l.Id).ToList());

    public Task<List<LoteProducto>> ObtenerDanadosAsync(DateOnly? desde, DateOnly? hasta) =>
        Task.FromResult(Items
            .Where(l => l.CantidadDanada > 0
                        && (!desde.HasValue || l.FechaVencimiento >= desde)
                        && (!hasta.HasValue || l.FechaVencimiento <= hasta))
            .ToList());
}

public class FakeVentaRepository : FakeRepository<Venta>, IVentaRepository
{
    public Task<List<Venta>> ObtenerEnRangoAsync(DateOnly? desde, DateOnly? hasta, TipoProducto? tipo) =>
        Task.FromResult(Items
            .Where(v => (!desde.HasValue || v.Fecha >= desde)
                        && (!hasta.HasValue || v.Fecha <= hasta)
                        && (!tipo.HasValue || v.TipoProducto == tipo))
            .ToList());
}

public class FakeUnitOfWork : IUnitOfWork
{
    public int VecesGuardado { get; private set; }

    public Task<int> SaveChangesAsync()
    {
        VecesGuardado++;
        return Task.FromResult(1);
    }
}

public class FakeClock : IClock
{
    public DateOnly Today { get; set; }
    public FakeClock(DateOnly hoy) => Today = hoy;
}
