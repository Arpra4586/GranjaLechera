using Granja.Domain.Enums;
using Granja.Services.Dtos;
using Granja.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Granja.Web.Controllers;

[ApiController]
[Route("api/inventario")]
[Produces("application/json")]
public class InventarioController : ControllerBase
{
    private readonly IInventarioService _inventario;

    public InventarioController(IInventarioService inventario) => _inventario = inventario;

    /// <summary>Lista los lotes del inventario con su estado a la fecha indicada.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<LoteDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<LoteDto>>> Listar(
        [FromQuery] TipoProducto? tipo, [FromQuery] bool soloConExistencias = false, [FromQuery] DateOnly? fecha = null) =>
        Ok(await _inventario.ListarLotesAsync(tipo, soloConExistencias, fecha));

    /// <summary>Existencias vendibles por producto.</summary>
    [HttpGet("resumen")]
    [ProducesResponseType(typeof(List<InventarioResumenItem>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<InventarioResumenItem>>> Resumen([FromQuery] DateOnly? fecha) =>
        Ok(await _inventario.ResumenAsync(fecha));

    [HttpGet("lotes/{id:int}")]
    [ProducesResponseType(typeof(LoteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LoteDto>> ObtenerLote(int id, [FromQuery] DateOnly? fecha) =>
        Ok(await _inventario.ObtenerLoteAsync(id, fecha));

    /// <summary>Transforma leche de una fecha en queso o yogurt; crea un lote en el inventario.</summary>
    [HttpPost("transformaciones")]
    [ProducesResponseType(typeof(LoteDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoteDto>> Transformar([FromBody] TransformacionRequest request)
    {
        var lote = await _inventario.TransformarAsync(request);
        return CreatedAtAction(nameof(ObtenerLote), new { id = lote.Id }, lote);
    }

    /// <summary>Pasa a producto dañado lo disponible de los lotes vencidos.</summary>
    [HttpPost("vencimientos")]
    [ProducesResponseType(typeof(ProcesarVencimientosResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ProcesarVencimientosResponse>> ProcesarVencimientos(
        [FromBody] ProcesarVencimientosRequest? request) =>
        Ok(await _inventario.ProcesarVencimientosAsync(request?.Fecha));

    /// <summary>Alerta: lotes vendibles que vencen en los próximos días (por defecto 3).</summary>
    [HttpGet("proximos-a-vencer")]
    [ProducesResponseType(typeof(List<LoteDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<LoteDto>>> ProximosAVencer([FromQuery] int dias = 3, [FromQuery] DateOnly? fecha = null) =>
        Ok(await _inventario.ProximosAVencerAsync(dias, fecha));
}
