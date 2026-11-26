using System.ComponentModel.DataAnnotations;

namespace Granja.Services.Dtos;

public class ProduccionVacaRequest
{
    [Range(1, int.MaxValue)]
    public int VacaId { get; set; }

    [Range(0, 1000)]
    public decimal Litros { get; set; }
}

public class RegistrarProduccionRequest
{
    /// <summary>RN-10: opcional. Si no se envía se usa la fecha del IClock.</summary>
    public DateOnly? Fecha { get; set; }

    /// <summary>
    /// Opcional: litros reales de algunas vacas. Las vacas que no aparezcan producen l litros
    /// (valor configurado), así que sin detalle el total del día es n × l.
    /// </summary>
    public List<ProduccionVacaRequest>? Detalle { get; set; }
}

public class ProduccionLecheDto
{
    public int Id { get; set; }
    public int VacaId { get; set; }
    public DateOnly Fecha { get; set; }
    public decimal Litros { get; set; }
}

public class ProduccionDiaResponse
{
    public DateOnly Fecha { get; set; }
    public int VacasRegistradas { get; set; }
    public decimal TotalLitros { get; set; }
    public decimal LitrosTransformados { get; set; }
    public decimal LitrosDisponibles { get; set; }
    public List<ProduccionLecheDto> Registros { get; set; } = new();
}
