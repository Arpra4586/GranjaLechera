using System.ComponentModel.DataAnnotations;
using Granja.Domain.Enums;

namespace Granja.Services.Dtos;

public class ParametroProductoDto
{
    public TipoProducto Tipo { get; set; }
    public string Unidad { get; set; } = string.Empty;
    public decimal LitrosPorUnidad { get; set; }
    public int VidaUtilDias { get; set; }
    public decimal PrecioUnitario { get; set; }
}

public class GranjaResponse
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int NumeroVacas { get; set; }
    public decimal LitrosPorVaca { get; set; }
    public decimal ProduccionDiariaEsperada { get; set; }
    public List<ParametroProductoDto> Parametros { get; set; } = new();
}

public class ParametroProductoRequest
{
    [Required]
    public TipoProducto Tipo { get; set; }

    /// <summary>Opcional: si no se envía se conserva la unidad actual.</summary>
    [StringLength(20)]
    public string? Unidad { get; set; }

    [Range(0.001, 100000)]
    public decimal LitrosPorUnidad { get; set; }

    [Range(1, 3650)]
    public int VidaUtilDias { get; set; }

    [Range(0, 1000000000)]
    public decimal PrecioUnitario { get; set; }
}

public class ActualizarGranjaRequest
{
    [Range(1, 100000)]
    public int NumeroVacas { get; set; }

    [Range(0.001, 1000)]
    public decimal LitrosPorVaca { get; set; }

    public List<ParametroProductoRequest>? Parametros { get; set; }
}

public class VacaDto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activa { get; set; }
}
