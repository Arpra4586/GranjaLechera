using Granja.Services.Dtos;
using Granja.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Granja.Web.Controllers;

[ApiController]
[Route("api/granja")]
[Produces("application/json")]
public class GranjaController : ControllerBase
{
    private readonly IGranjaService _granja;

    public GranjaController(IGranjaService granja) => _granja = granja;

    /// <summary>Consulta la configuración (n, l) y los parámetros por producto.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(GranjaResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<GranjaResponse>> Obtener() => Ok(await _granja.ObtenerAsync());

    /// <summary>Actualiza n, l y el rendimiento, vida útil y precio de cada producto.</summary>
    [HttpPut]
    [ProducesResponseType(typeof(GranjaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<GranjaResponse>> Actualizar([FromBody] ActualizarGranjaRequest request) =>
        Ok(await _granja.ActualizarAsync(request));

    /// <summary>Lista las vacas de la granja.</summary>
    [HttpGet("vacas")]
    [ProducesResponseType(typeof(List<VacaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<VacaDto>>> Vacas() => Ok(await _granja.ListarVacasAsync());
}
