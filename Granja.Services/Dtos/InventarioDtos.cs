using System.ComponentModel.DataAnnotations;
using Granja.Domain.Enums;

namespace Granja.Services.Dtos;

public class TransformacionRequest
{
    /// <summary>Fecha de la leche que se transforma (por defecto, hoy).</summary>
    public DateOnly? Fecha { get; set; }

    [Required]
    public TipoProducto TipoProducto { get; set; }

    [Range(0.001, 1000000)]
    public decimal Litros { get; set; }
}

public class LoteDto
{
    public int Id { get; set; }
    public TipoProducto Tipo { get; set; }
    public DateOnly FechaProduccion { get; set; }
    public DateOnly FechaVencimiento { get; set; }
    public decimal LitrosUsados { get; set; }
    public decimal CantidadInicial { get; set; }
    public decimal CantidadDisponible { get; set; }
    public decimal CantidadVendida { get; set; }
    public decimal CantidadDanada { get; set; }
    public EstadoLote Estado { get; set; }
}

public class InventarioResumenItem
{
    public TipoProducto TipoProducto { get; set; }
    public string Unidad { get; set; } = string.Empty;
    public decimal CantidadVendible { get; set; }
    public decimal CantidadVencidaSinProcesar { get; set; }
    public int LotesVigentes { get; set; }
}

public class ProcesarVencimientosRequest
{
    public DateOnly? Fecha { get; set; }
}

public class ProcesarVencimientosResponse
{
    public DateOnly Fecha { get; set; }
    public int LotesAfectados { get; set; }
    public decimal TotalDanado { get; set; }
    public List<LoteDto> Lotes { get; set; } = new();
}
