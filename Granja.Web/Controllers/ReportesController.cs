using Granja.Domain.Enums;
using Granja.Services.Dtos;
using Granja.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Granja.Web.Controllers;

[ApiController]
[Route("api/reportes")]
[Produces("application/json")]
public class ReportesController : ControllerBase
{
    private readonly IReporteService _reportes;

    public ReportesController(IReporteService reportes) => _reportes = reportes;

    /// <summary>Ventas del período: fecha, producto, cantidad, precio, total y total general.</summary>
    [HttpGet("ventas")]
    [ProducesResponseType(typeof(ReporteVentasResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ReporteVentasResponse>> Ventas(
        [FromQuery] DateOnly? desde, [FromQuery] DateOnly? hasta, [FromQuery] TipoProducto? tipo) =>
        Ok(await _reportes.VentasAsync(desde, hasta, tipo));

    /// <summary>Leche producida por día, litros transformados y no aprovechados.</summary>
    [HttpGet("leche-diaria")]
    [ProducesResponseType(typeof(ReporteLecheDiariaResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ReporteLecheDiariaResponse>> LecheDiaria([FromQuery] DateOnly? desde, [FromQuery] DateOnly? hasta) =>
        Ok(await _reportes.LecheDiariaAsync(desde, hasta));

    /// <summary>Producto elaborado por día y por tipo.</summary>
    [HttpGet("producto-diario")]
    [ProducesResponseType(typeof(List<ProductoDiarioItem>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProductoDiarioItem>>> ProductoDiario([FromQuery] DateOnly? desde, [FromQuery] DateOnly? hasta) =>
        Ok(await _reportes.ProductoDiarioAsync(desde, hasta));

    /// <summary>Por producto: producido, vendido, disponible y dañado.</summary>
    [HttpGet("producto-total")]
    [ProducesResponseType(typeof(List<ProductoTotalItem>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProductoTotalItem>>> ProductoTotal() =>
        Ok(await _reportes.ProductoTotalAsync());

    /// <summary>Producto dañado por lote y por tipo, con fecha de vencimiento.</summary>
    [HttpGet("producto-danado")]
    [ProducesResponseType(typeof(ReporteProductoDanadoResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ReporteProductoDanadoResponse>> ProductoDanado([FromQuery] DateOnly? desde, [FromQuery] DateOnly? hasta) =>
        Ok(await _reportes.ProductoDanadoAsync(desde, hasta));

    /// <summary>Vacas: promedio, la que más produce, la que menos y las que están por debajo del promedio.</summary>
    [HttpGet("vacas")]
    [ProducesResponseType(typeof(ReporteVacasResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ReporteVacasResponse>> Vacas([FromQuery] DateOnly? desde, [FromQuery] DateOnly? hasta) =>
        Ok(await _reportes.VacasAsync(desde, hasta));
}
