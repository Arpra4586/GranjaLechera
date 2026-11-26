using System.ComponentModel.DataAnnotations;
using Granja.Domain.Enums;

namespace Granja.Services.Dtos;

public class VentaRequest
{
    [Required]
    public TipoProducto TipoProducto { get; set; }

    [Range(0.001, 1000000)]
    public decimal Cantidad { get; set; }

    /// <summary>RN-10: opcional, por defecto la fecha del IClock.</summary>
    public DateOnly? Fecha { get; set; }
}

public class VentaDetalleDto
{
    public int LoteId { get; set; }
    public DateOnly FechaProduccion { get; set; }
    public decimal Cantidad { get; set; }
}

public class VentaResponse
{
    public int Id { get; set; }
    public DateOnly Fecha { get; set; }
    public TipoProducto TipoProducto { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Total { get; set; }
    public List<VentaDetalleDto> Detalle { get; set; } = new();
}
