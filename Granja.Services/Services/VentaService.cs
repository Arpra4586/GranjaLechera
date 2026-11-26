using AutoMapper;
using Granja.Domain.Entities;
using Granja.Domain.Enums;
using Granja.Domain.Exceptions;
using Granja.Domain.Interfaces;
using Granja.Services.Dtos;
using Granja.Services.Interfaces;

namespace Granja.Services.Services;

public class VentaService : IVentaService
{
    private readonly IGranjaRepository _granjas;
    private readonly ILoteRepository _lotes;
    private readonly IVentaRepository _ventas;
    private readonly IUnitOfWork _uow;
    private readonly IClock _clock;
    private readonly IMapper _mapper;

    public VentaService(IGranjaRepository granjas, ILoteRepository lotes, IVentaRepository ventas,
        IUnitOfWork uow, IClock clock, IMapper mapper)
    {
        _granjas = granjas;
        _lotes = lotes;
        _ventas = ventas;
        _uow = uow;
        _clock = clock;
        _mapper = mapper;
    }

    /// <summary>
    /// Venta FIFO (RN-05 a RN-09):
    /// 1. Fecha = la recibida o la del IClock.
    /// 2. Lotes con existencias y no vencidos, del más antiguo al más nuevo.
    /// 3. Si no alcanza, 409 sin tocar nada (venta atómica).
    /// 4. Se toma min(disponible del lote, restante) de cada lote.
    /// 5. Se guarda la venta y los lotes en una sola transacción.
    /// </summary>
    public async Task<VentaResponse> RegistrarVentaAsync(VentaRequest request)
    {
        if (request.Cantidad <= 0)
            throw new ReglaNegocioException("La cantidad a vender debe ser mayor que cero.");

        var fecha = request.Fecha ?? _clock.Today;
        var granja = await _granjas.ObtenerAsync()
                     ?? throw new EntidadNoEncontradaException("la granja", "configuración");
        var precio = granja.ObtenerParametro(request.TipoProducto).PrecioUnitario;

        var lotes = await _lotes.ObtenerVendiblesAsync(request.TipoProducto, fecha); // FechaProduccion ASC

        var existencias = lotes.Sum(l => l.CantidadDisponible);
        if (existencias < request.Cantidad)
            throw new InventarioInsuficienteException(request.TipoProducto, request.Cantidad, existencias);

        var venta = new Venta(fecha, request.TipoProducto, precio);
        var restante = request.Cantidad;

        foreach (var lote in lotes)
        {
            if (restante == 0) break;
            var tomar = Math.Min(lote.CantidadDisponible, restante);
            venta.AgregarDetalle(lote, tomar); // descuenta del lote y guarda la trazabilidad
            restante -= tomar;
        }

        await _ventas.AgregarAsync(venta);
        await _uow.SaveChangesAsync(); // una sola transacción
        return _mapper.Map<VentaResponse>(venta);
    }

    public async Task<VentaResponse> ObtenerPorIdAsync(int id)
    {
        var venta = await _ventas.ObtenerPorIdAsync(id) ?? throw new EntidadNoEncontradaException("la venta", id);
        return _mapper.Map<VentaResponse>(venta);
    }

    public async Task<List<VentaResponse>> ListarAsync(DateOnly? desde, DateOnly? hasta, TipoProducto? tipo)
    {
        var ventas = await _ventas.ObtenerEnRangoAsync(desde, hasta, tipo);
        return _mapper.Map<List<VentaResponse>>(ventas.OrderBy(v => v.Fecha).ThenBy(v => v.Id).ToList());
    }
}
