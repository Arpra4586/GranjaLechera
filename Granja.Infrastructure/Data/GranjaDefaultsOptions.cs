using Granja.Domain.Enums;

namespace Granja.Infrastructure.Data;

/// <summary>Valores iniciales de la granja (sección "GranjaDefaults" de appsettings.json).</summary>
public class GranjaDefaultsOptions
{
    public const string Seccion = "GranjaDefaults";

    public string Nombre { get; set; } = "Granja lechera";
    public int NumeroVacas { get; set; } = 10;
    public decimal LitrosPorVaca { get; set; } = 15;
    public List<ProductoDefault> Productos { get; set; } = new();

    public class ProductoDefault
    {
        public TipoProducto Tipo { get; set; }
        public string Unidad { get; set; } = string.Empty;
        public decimal LitrosPorUnidad { get; set; }
        public int VidaUtilDias { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
}
