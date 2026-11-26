using AutoMapper;
using Granja.Domain.Entities;
using Granja.Domain.Enums;
using Granja.Domain.Exceptions;
using Granja.Domain.Interfaces;
using Granja.Services.Dtos;
using Granja.Services.Interfaces;

namespace Granja.Services.Services;

public class InventarioService : IInventarioService
{
    private readonly IGranjaRepository _granjas;
    private readonly IProduccionRepository _produccion;
    private readonly ILoteRepository _lotes;
    private readonly IUnitOfWork _uow;
    private readonly IClock _clock;
    private readonly IMapper _mapper;

    public InventarioService(IGranjaRepository granjas, IProduccionRepository produccion, ILoteRepository lotes,
        IUnitOfWork uow, IClock clock, IMapper mapper)
    {
        _granjas = granjas;
        _produccion = produccion;
        _lotes = lotes;
        _uow = uow;
        _clock = clock;
        _mapper = mapper;
    }

    /// <summary>
    /// RN-02, RN-03, RN-04: transforma litros de una fecha en queso o yogurt y crea el lote.
    /// La suma de litros transformados no puede superar los producidos ese día.
    /// </summary>
    public async Task<LoteDto> TransformarAsync(TransformacionRequest request)
    {
        var fecha = request.Fecha ?? _clock.Today;
        var granja = await _granjas.ObtenerAsync()
                     ?? throw new EntidadNoEncontradaException("la granja", "configuración");
        var parametro = granja.ObtenerParametro(request.TipoProducto);

        var producidos = (await _produccion.ObtenerPorFechaAsync(fecha)).Sum(p => p.Litros);
        var transformados = (await _lotes.ObtenerPorFechaProduccionAsync(fecha)).Sum(l => l.LitrosUsados);
        var disponibles = producidos - transformados;

        if (request.Litros > disponibles)
            throw new LecheInsuficienteException(fecha, request.Litros, disponibles);

        var lote = LoteProducto.Crear(parametro, fecha, request.Litros);
        await _lotes.AgregarAsync(lote);
        await _uow.SaveChangesAsync();

        return ADto(lote, fecha);
    }

    public async Task<LoteDto> ObtenerLoteAsync(int id, DateOnly? fecha = null)
    {
        var lote = await _lotes.ObtenerPorIdAsync(id) ?? throw new EntidadNoEncontradaException("el lote", id);
        return ADto(lote, fecha ?? _clock.Today);
    }

    public async Task<List<LoteDto>> ListarLotesAsync(TipoProducto? tipo, bool soloConExistencias, DateOnly? fecha)
    {
        var hoy = fecha ?? _clock.Today;
        var lotes = await _lotes.ObtenerEnRangoAsync(null, null, tipo);
        return lotes
            .Where(l => !soloConExistencias || l.CantidadDisponible > 0)
            .OrderBy(l => l.FechaProduccion).ThenBy(l => l.Id)
            .Select(l => ADto(l, hoy))
            .ToList();
    }

    public async Task<List<InventarioResumenItem>> ResumenAsync(DateOnly? fecha)
    {
        var hoy = fecha ?? _clock.Today;
        var granja = await _granjas.ObtenerAsync();
        var lotes = await _lotes.ObtenerConExistenciasAsync();

        return Enum.GetValues<TipoProducto>().Select(tipo =>
        {
            var delTipo = lotes.Where(l => l.Tipo == tipo).ToList();
            var vendibles = delTipo.Where(l => l.EsVendible(hoy)).ToList();
            return new InventarioResumenItem
            {
                TipoProducto = tipo,
                Unidad = granja?.Parametros.FirstOrDefault(p => p.Tipo == tipo)?.Unidad ?? string.Empty,
                CantidadVendible = vendibles.Sum(l => l.CantidadDisponible),
                CantidadVencidaSinProcesar = delTipo.Where(l => l.EstaVencido(hoy)).Sum(l => l.CantidadDisponible),
                LotesVigentes = vendibles.Count
            };
        }).ToList();
    }

    /// <summary>RN-08: pasa a dañado lo disponible de los lotes vencidos a la fecha.</summary>
    public async Task<ProcesarVencimientosResponse> ProcesarVencimientosAsync(DateOnly? fecha)
    {
        var hoy = fecha ?? _clock.Today;
        var lotes = await _lotes.ObtenerConExistenciasAsync();

        var afectados = new List<LoteProducto>();
        decimal totalDanado = 0;
        foreach (var lote in lotes)
        {
            var perdida = lote.ProcesarVencimiento(hoy);
            if (perdida > 0)
            {
                afectados.Add(lote);
                totalDanado += perdida;
            }
        }

        if (afectados.Count > 0)
            await _uow.SaveChangesAsync();

        return new ProcesarVencimientosResponse
        {
            Fecha = hoy,
            LotesAfectados = afectados.Count,
            TotalDanado = totalDanado,
            Lotes = afectados.Select(l => ADto(l, hoy)).ToList()
        };
    }

    /// <summary>Extensión opcional: lotes vendibles que vencen dentro de <paramref name="dias"/> días.</summary>
    public async Task<List<LoteDto>> ProximosAVencerAsync(int dias, DateOnly? fecha)
    {
        if (dias < 0)
            throw new ReglaNegocioException("Los días deben ser cero o más.");

        var hoy = fecha ?? _clock.Today;
        var limite = hoy.AddDays(dias);
        var lotes = await _lotes.ObtenerConExistenciasAsync();

        return lotes
            .Where(l => l.EsVendible(hoy) && l.FechaVencimiento <= limite)
            .OrderBy(l => l.FechaVencimiento).ThenBy(l => l.Id)
            .Select(l => ADto(l, hoy))
            .ToList();
    }

    private LoteDto ADto(LoteProducto lote, DateOnly fecha)
    {
        var dto = _mapper.Map<LoteDto>(lote);
        dto.Estado = lote.ObtenerEstado(fecha);
        return dto;
    }
}
