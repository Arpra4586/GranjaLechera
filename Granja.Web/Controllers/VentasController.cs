using Granja.Domain.Enums;
using Granja.Services.Dtos;
using Granja.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Granja.Web.Controllers;

[ApiController]
[Route("api/ventas")]
[Produces("application/json")]
public class VentasController : ControllerBase
{
    private readonly IVentaService _ventas;

    public VentasController(IVentaService ventas) => _ventas = ventas;

    /// <summary>Registra una venta FIFO. 409 si no hay existencias no vencidas suficientes.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(VentaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<VentaResponse>> Registrar([FromBody] VentaRequest request)
    {
        var venta = await _ventas.RegistrarVentaAsync(request);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = venta.Id }, venta);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(VentaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VentaResponse>> ObtenerPorId(int id) => Ok(await _ventas.ObtenerPorIdAsync(id));

    [HttpGet]
    [ProducesResponseType(typeof(List<VentaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<VentaResponse>>> Listar(
        [FromQuery] DateOnly? desde, [FromQuery] DateOnly? hasta, [FromQuery] TipoProducto? tipo) =>
        Ok(await _ventas.ListarAsync(desde, hasta, tipo));
}
