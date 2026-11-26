using Granja.Domain.Entities;
using Granja.Domain.Enums;

namespace Granja.Domain.Interfaces;

/// <summary>Repositorio genérico. Las implementaciones están en Infrastructure.</summary>
public interface IRepository<T> where T : class
{
    Task<T?> ObtenerPorIdAsync(int id);
    Task AgregarAsync(T entidad);
}

public interface IGranjaRepository : IRepository<GranjaLechera>
{
    /// <summary>Devuelve la granja configurada con sus parámetros por producto.</summary>
    Task<GranjaLechera?> ObtenerAsync();
}

public interface IVacaRepository : IRepository<Vaca>
{
    Task<List<Vaca>> ObtenerTodasAsync();
    Task<List<Vaca>> ObtenerActivasAsync();
}

public interface IProduccionRepository : IRepository<ProduccionLeche>
{
    Task<bool> ExisteAsync(int vacaId, DateOnly fecha);
    Task<List<ProduccionLeche>> ObtenerPorFechaAsync(DateOnly fecha);
    Task<List<ProduccionLeche>> ObtenerEnRangoAsync(DateOnly? desde, DateOnly? hasta);
}

public interface ILoteRepository : IRepository<LoteProducto>
{
    /// <summary>Lotes con existencias y no vencidos a la fecha, ordenados por FechaProduccion ASC (FIFO).</summary>
    Task<List<LoteProducto>> ObtenerVendiblesAsync(TipoProducto tipo, DateOnly fecha);

    Task<List<LoteProducto>> ObtenerConExistenciasAsync();
    Task<List<LoteProducto>> ObtenerPorFechaProduccionAsync(DateOnly fecha);
    Task<List<LoteProducto>> ObtenerEnRangoAsync(DateOnly? desde, DateOnly? hasta, TipoProducto? tipo);

    /// <summary>Lotes con producto dañado cuya fecha de vencimiento está en el rango.</summary>
    Task<List<LoteProducto>> ObtenerDanadosAsync(DateOnly? desde, DateOnly? hasta);
}

public interface IVentaRepository : IRepository<Venta>
{
    Task<List<Venta>> ObtenerEnRangoAsync(DateOnly? desde, DateOnly? hasta, TipoProducto? tipo);
}
