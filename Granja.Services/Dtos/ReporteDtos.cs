using Granja.Domain.Enums;

namespace Granja.Services.Dtos;

// ---------- Reporte de ventas ----------
public class VentaReporteItem
{
    public int Id { get; set; }
    public DateOnly Fecha { get; set; }
    public TipoProducto TipoProducto { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Total { get; set; }
}

public class TotalPorProductoItem
{
    public TipoProducto TipoProducto { get; set; }
    public decimal Cantidad { get; set; }
    public decimal Total { get; set; }
}

public class ReporteVentasResponse
{
    public DateOnly? Desde { get; set; }
    public DateOnly? Hasta { get; set; }
    public TipoProducto? Tipo { get; set; }
    public List<VentaReporteItem> Ventas { get; set; } = new();
    public List<TotalPorProductoItem> TotalesPorProducto { get; set; } = new();
    public decimal TotalGeneral { get; set; }
}

// ---------- Leche por día ----------
public class LecheDiariaItem
{
    public DateOnly Fecha { get; set; }
    public int VacasRegistradas { get; set; }
    public decimal LitrosProducidos { get; set; }
    public decimal LitrosTransformados { get; set; }
    public decimal LitrosNoAprovechados { get; set; }
}

public class ReporteLecheDiariaResponse
{
    public DateOnly? Desde { get; set; }
    public DateOnly? Hasta { get; set; }
    public List<LecheDiariaItem> Dias { get; set; } = new();
    public decimal TotalProducido { get; set; }
    public decimal TotalTransformado { get; set; }
    public decimal TotalNoAprovechado { get; set; }
}

// ---------- Producto por día ----------
public class ProductoDiarioItem
{
    public DateOnly Fecha { get; set; }
    public TipoProducto TipoProducto { get; set; }
    public string Unidad { get; set; } = string.Empty;
    public decimal LitrosUsados { get; set; }
    public decimal Cantidad { get; set; }
    public int Lotes { get; set; }
}

// ---------- Producto total ----------
public class ProductoTotalItem
{
    public TipoProducto TipoProducto { get; set; }
    public string Unidad { get; set; } = string.Empty;
    public decimal Producido { get; set; }
    public decimal Vendido { get; set; }
    public decimal Disponible { get; set; }
    public decimal Danado { get; set; }
}

// ---------- Producto dañado ----------
public class ProductoDanadoItem
{
    public int LoteId { get; set; }
    public TipoProducto TipoProducto { get; set; }
    public string Unidad { get; set; } = string.Empty;
    public DateOnly FechaProduccion { get; set; }
    public DateOnly FechaVencimiento { get; set; }
    public decimal CantidadInicial { get; set; }
    public decimal CantidadDanada { get; set; }
}

public class ReporteProductoDanadoResponse
{
    public DateOnly? Desde { get; set; }
    public DateOnly? Hasta { get; set; }
    public List<ProductoDanadoItem> Lotes { get; set; } = new();
    public List<TotalPorProductoItem> TotalesPorProducto { get; set; } = new();
}

// ---------- Vacas ----------
public class ProduccionVacaItem
{
    public int VacaId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public int DiasRegistrados { get; set; }
    public decimal TotalLitros { get; set; }
    public decimal PromedioDiario { get; set; }
}

public class ReporteVacasResponse
{
    public DateOnly? Desde { get; set; }
    public DateOnly? Hasta { get; set; }

    /// <summary>Promedio de litros/día entre todas las vacas con registros.</summary>
    public decimal PromedioGeneral { get; set; }

    /// <summary>Vaca(s) que más produce(n) (lista por si hay empate).</summary>
    public List<ProduccionVacaItem> MayorProduccion { get; set; } = new();

    /// <summary>Vaca(s) que menos produce(n).</summary>
    public List<ProduccionVacaItem> MenorProduccion { get; set; } = new();

    public List<ProduccionVacaItem> DebajoDelPromedio { get; set; } = new();

    /// <summary>Todas las vacas, de mayor a menor producción promedio.</summary>
    public List<ProduccionVacaItem> Vacas { get; set; } = new();
}
