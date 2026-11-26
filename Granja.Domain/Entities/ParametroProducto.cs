using Granja.Domain.Enums;
using Granja.Domain.Exceptions;

namespace Granja.Domain.Entities;

/// <summary>
/// Parámetros configurables de cada producto: rendimiento, vida útil y precio.
/// Ningún valor queda fijo en el código (se cargan desde appsettings y se editan con PUT /api/granja).
/// </summary>
public class ParametroProducto
{
    public int Id { get; private set; }
    public int GranjaId { get; private set; }
    public TipoProducto Tipo { get; private set; }
    public string Unidad { get; private set; } = string.Empty;

    /// <summary>Litros de leche necesarios para 1 unidad (queso: 10 L = 1 kg; yogurt: 1 L = 1 L).</summary>
    public decimal LitrosPorUnidad { get; private set; }

    /// <summary>Días entre la producción y el vencimiento.</summary>
    public int VidaUtilDias { get; private set; }

    public decimal PrecioUnitario { get; private set; }

    private ParametroProducto() { } // EF Core

    public ParametroProducto(TipoProducto tipo, string unidad, decimal litrosPorUnidad, int vidaUtilDias, decimal precioUnitario)
    {
        if (!Enum.IsDefined(tipo))
            throw new ReglaNegocioException($"Tipo de producto inválido: {tipo}.");
        Tipo = tipo;
        Actualizar(unidad, litrosPorUnidad, vidaUtilDias, precioUnitario);
    }

    public void Actualizar(string unidad, decimal litrosPorUnidad, int vidaUtilDias, decimal precioUnitario)
    {
        if (string.IsNullOrWhiteSpace(unidad))
            throw new ReglaNegocioException("La unidad del producto es obligatoria.");
        if (litrosPorUnidad <= 0)
            throw new ReglaNegocioException("El rendimiento (litros por unidad) debe ser mayor que cero.");
        if (vidaUtilDias <= 0)
            throw new ReglaNegocioException("La vida útil debe ser de al menos un día.");
        if (precioUnitario < 0)
            throw new ReglaNegocioException("El precio no puede ser negativo.");

        Unidad = unidad.Trim();
        LitrosPorUnidad = litrosPorUnidad;
        VidaUtilDias = vidaUtilDias;
        PrecioUnitario = precioUnitario;
    }

    /// <summary>RN-03: cantidad de producto = litros usados ÷ rendimiento.</summary>
    public decimal CalcularCantidad(decimal litros) => Math.Round(litros / LitrosPorUnidad, 3);

    /// <summary>RN-04: vencimiento = fecha de producción + vida útil.</summary>
    public DateOnly CalcularVencimiento(DateOnly fechaProduccion) => fechaProduccion.AddDays(VidaUtilDias);
}
