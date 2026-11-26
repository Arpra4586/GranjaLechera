using Granja.Services.Dtos;
using Granja.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Granja.Web.Controllers;

[ApiController]
[Route("api/produccion")]
[Produces("application/json")]
public class ProduccionController : ControllerBase
{
    private readonly IProduccionService _produccion;

    public ProduccionController(IProduccionService produccion) => _produccion = produccion;

    /// <summary>Registra la producción del día (n × l). Una sola vez por fecha y por vaca.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProduccionDiaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProduccionDiaResponse>> Registrar([FromBody] RegistrarProduccionRequest request)
    {
        var resultado = await _produccion.RegistrarAsync(request);
        return CreatedAtAction(nameof(ObtenerPorFecha), new { fecha = resultado.Fecha.ToString("yyyy-MM-dd") }, resultado);
    }

    /// <summary>Consulta la leche producida en una fecha y cuánta queda por transformar.</summary>
    [HttpGet("{fecha}")]
    [ProducesResponseType(typeof(ProduccionDiaResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ProduccionDiaResponse>> ObtenerPorFecha(DateOnly fecha) =>
        Ok(await _produccion.ObtenerPorFechaAsync(fecha));
}
