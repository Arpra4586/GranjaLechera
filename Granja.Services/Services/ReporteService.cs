using Granja.Domain.Enums;
using Granja.Domain.Exceptions;
using Granja.Domain.Interfaces;
using Granja.Services.Dtos;
using Granja.Services.Interfaces;

namespace Granja.Services.Services;

public class ReporteService : IReporteService
{
    private readonly IGranjaRepository _granjas;
    private readonly IVacaRepository _vacas;
    private readonly IProduccionRepository _produccion;
    private readonly ILoteRepository _lotes;
    private readonly IVentaRepository _ventas;

    public ReporteService(IGranjaRepository granjas, IVacaRepository vacas, IProduccionRepository produccion,
        ILoteRepository lotes, IVentaRepository ventas)
    {
        _granjas = granjas;
        _vacas = vacas;
        _produccion = produccion;
        _lotes = lotes;
        _ventas = ventas;
    }

    public async Task<ReporteVentasResponse> VentasAsync(DateOnly? desde, DateOnly? hasta, TipoProducto? tipo)
    {
        ValidarRango(desde, hasta);
        var ventas = await _ventas.ObtenerEnRangoAsync(desde, hasta, tipo);

        var items = ventas
            .OrderBy(v => v.Fecha).ThenBy(v => v.Id)
            .Select(v => new VentaReporteItem
            {
                Id = v.Id,
                Fecha = v.Fecha,
                TipoProducto = v.TipoProducto,
                Cantidad = v.Cantidad,
                PrecioUnitario = v.PrecioUnitario,
                Total = v.Total
            })
            .ToList();

        return new ReporteVentasResponse
        {
            Desde = desde,
            Hasta = hasta,
            Tipo = tipo,
            Ventas = items,
            TotalesPorProducto = items
                .GroupBy(i => i.TipoProducto)
                .Select(g => new TotalPorProductoItem
                {
                    TipoProducto = g.Key,
                    Cantidad = g.Sum(i => i.Cantidad),
                    Total = g.Sum(i => i.Total)
                })
                .OrderBy(t => t.TipoProducto)
                .ToList(),
            TotalGeneral = items.Sum(i => i.Total)
        };
    }

    public async Task<ReporteLecheDiariaResponse> LecheDiariaAsync(DateOnly? desde, DateOnly? hasta)
    {
        ValidarRango(desde, hasta);
        var produccion = await _produccion.ObtenerEnRangoAsync(desde, hasta);
        var lotes = await _lotes.ObtenerEnRangoAsync(desde, hasta, null);

        var transformadoPorDia = lotes
            .GroupBy(l => l.FechaProduccion)
            .ToDictionary(g => g.Key, g => g.Sum(l => l.LitrosUsados));

        var dias = produccion
            .GroupBy(p => p.Fecha)
            .OrderBy(g => g.Key)
            .Select(g =>
            {
                var producidos = g.Sum(p => p.Litros);
                var transformados = transformadoPorDia.GetValueOrDefault(g.Key);
                return new LecheDiariaItem
                {
                    Fecha = g.Key,
                    VacasRegistradas = g.Count(),
                    LitrosProducidos = producidos,
                    LitrosTransformados = transformados,
                    LitrosNoAprovechados = producidos - transformados
                };
            })
            .ToList();

        return new ReporteLecheDiariaResponse
        {
            Desde = desde,
            Hasta = hasta,
            Dias = dias,
            TotalProducido = dias.Sum(d => d.LitrosProducidos),
            TotalTransformado = dias.Sum(d => d.LitrosTransformados),
            TotalNoAprovechado = dias.Sum(d => d.LitrosNoAprovechados)
        };
    }

    public async Task<List<ProductoDiarioItem>> ProductoDiarioAsync(DateOnly? desde, DateOnly? hasta)
    {
        ValidarRango(desde, hasta);
        var unidades = await UnidadesAsync();
        var lotes = await _lotes.ObtenerEnRangoAsync(desde, hasta, null);

        return lotes
            .GroupBy(l => new { l.FechaProduccion, l.Tipo })
            .OrderBy(g => g.Key.FechaProduccion).ThenBy(g => g.Key.Tipo)
            .Select(g => new ProductoDiarioItem
            {
                Fecha = g.Key.FechaProduccion,
                TipoProducto = g.Key.Tipo,
                Unidad = unidades.GetValueOrDefault(g.Key.Tipo, string.Empty),
                LitrosUsados = g.Sum(l => l.LitrosUsados),
                Cantidad = g.Sum(l => l.CantidadInicial),
                Lotes = g.Count()
            })
            .ToList();
    }

    public async Task<List<ProductoTotalItem>> ProductoTotalAsync()
    {
        var unidades = await UnidadesAsync();
        var lotes = await _lotes.ObtenerEnRangoAsync(null, null, null);
        var ventas = await _ventas.ObtenerEnRangoAsync(null, null, null);

        return Enum.GetValues<TipoProducto>()
            .Select(tipo =>
            {
                var delTipo = lotes.Where(l => l.Tipo == tipo).ToList();
                return new ProductoTotalItem
                {
                    TipoProducto = tipo,
                    Unidad = unidades.GetValueOrDefault(tipo, string.Empty),
                    Producido = delTipo.Sum(l => l.CantidadInicial),
                    Vendido = ventas.Where(v => v.TipoProducto == tipo).Sum(v => v.Cantidad),
                    Disponible = delTipo.Sum(l => l.CantidadDisponible),
                    Danado = delTipo.Sum(l => l.CantidadDanada)
                };
            })
            .ToList();
    }

    public async Task<ReporteProductoDanadoResponse> ProductoDanadoAsync(DateOnly? desde, DateOnly? hasta)
    {
        ValidarRango(desde, hasta);
        var unidades = await UnidadesAsync();
        var lotes = await _lotes.ObtenerDanadosAsync(desde, hasta);

        var items = lotes
            .OrderBy(l => l.FechaVencimiento).ThenBy(l => l.Id)
            .Select(l => new ProductoDanadoItem
            {
                LoteId = l.Id,
                TipoProducto = l.Tipo,
                Unidad = unidades.GetValueOrDefault(l.Tipo, string.Empty),
                FechaProduccion = l.FechaProduccion,
                FechaVencimiento = l.FechaVencimiento,
                CantidadInicial = l.CantidadInicial,
                CantidadDanada = l.CantidadDanada
            })
            .ToList();

        return new ReporteProductoDanadoResponse
        {
            Desde = desde,
            Hasta = hasta,
            Lotes = items,
            TotalesPorProducto = items
                .GroupBy(i => i.TipoProducto)
                .Select(g => new TotalPorProductoItem { TipoProducto = g.Key, Cantidad = g.Sum(i => i.CantidadDanada) })
                .OrderBy(t => t.TipoProducto)
                .ToList()
        };
    }

    /// <summary>
    /// Reporte de vacas: producción promedio, la que más produce, la que menos produce
    /// y las que están por debajo del promedio. Se compara el promedio diario de cada vaca.
    /// </summary>
    public async Task<ReporteVacasResponse> VacasAsync(DateOnly? desde, DateOnly? hasta)
    {
        ValidarRango(desde, hasta);
        var producciones = await _produccion.ObtenerEnRangoAsync(desde, hasta);
        var vacas = (await _vacas.ObtenerTodasAsync()).ToDictionary(v => v.Id);

        var porVaca = producciones
            .GroupBy(p => p.VacaId)
            .Select(g =>
            {
                vacas.TryGetValue(g.Key, out var vaca);
                var dias = g.Select(p => p.Fecha).Distinct().Count();
                var total = g.Sum(p => p.Litros);
                return new { Item = new ProduccionVacaItem
                {
                    VacaId = g.Key,
                    Codigo = vaca?.Codigo ?? string.Empty,
                    Nombre = vaca?.Nombre ?? string.Empty,
                    DiasRegistrados = dias,
                    TotalLitros = total,
                    PromedioDiario = Math.Round(total / dias, 2)
                }, Promedio = total / dias };
            })
            .OrderByDescending(x => x.Promedio).ThenBy(x => x.Item.VacaId)
            .ToList();

        var respuesta = new ReporteVacasResponse { Desde = desde, Hasta = hasta };
        if (porVaca.Count == 0)
            return respuesta;

        var promedioGeneral = porVaca.Average(x => x.Promedio);
        var maximo = porVaca.Max(x => x.Promedio);
        var minimo = porVaca.Min(x => x.Promedio);

        respuesta.PromedioGeneral = Math.Round(promedioGeneral, 2);
        respuesta.MayorProduccion = porVaca.Where(x => x.Promedio == maximo).Select(x => x.Item).ToList();
        respuesta.MenorProduccion = porVaca.Where(x => x.Promedio == minimo).Select(x => x.Item).ToList();
        respuesta.DebajoDelPromedio = porVaca.Where(x => x.Promedio < promedioGeneral).Select(x => x.Item).ToList();
        respuesta.Vacas = porVaca.Select(x => x.Item).ToList();
        return respuesta;
    }

    private async Task<Dictionary<TipoProducto, string>> UnidadesAsync()
    {
        var granja = await _granjas.ObtenerAsync();
        return granja?.Parametros.ToDictionary(p => p.Tipo, p => p.Unidad) ?? new();
    }

    private static void ValidarRango(DateOnly? desde, DateOnly? hasta)
    {
        if (desde.HasValue && hasta.HasValue && desde > hasta)
            throw new ReglaNegocioException("La fecha 'desde' no puede ser mayor que 'hasta'.");
    }
}
