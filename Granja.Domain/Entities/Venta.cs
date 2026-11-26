using Granja.Domain.Enums;
using Granja.Domain.Exceptions;

namespace Granja.Domain.Entities;

/// <summary>
/// Venta de un producto. RN-09: guarda precio unitario, cantidad, total y el detalle de lotes (trazabilidad).
/// </summary>
public class Venta
{
    private readonly List<VentaDetalle> _detalles = new();

    public int Id { get; private set; }
    public DateOnly Fecha { get; private set; }
    public TipoProducto TipoProducto { get; private set; }
    public decimal Cantidad { get; private set; }
    public decimal PrecioUnitario { get; private set; }
    public decimal Total { get; private set; }

    public IReadOnlyCollection<VentaDetalle> Detalles => _detalles.AsReadOnly();

    private Venta() { } // EF Core

    public Venta(DateOnly fecha, TipoProducto tipoProducto, decimal precioUnitario)
    {
        if (precioUnitario < 0)
            throw new ReglaNegocioException("El precio no puede ser negativo.");

        Fecha = fecha;
        TipoProducto = tipoProducto;
        PrecioUnitario = precioUnitario;
    }

    /// <summary>
    /// Toma <paramref name="cantidad"/> del lote: descuenta las existencias del lote y deja
    /// registrado el detalle. Así la venta y el lote siempre quedan consistentes.
    /// </summary>
    public void AgregarDetalle(LoteProducto lote, decimal cantidad)
    {
        ArgumentNullException.ThrowIfNull(lote);
        if (lote.Tipo != TipoProducto)
            throw new ReglaNegocioException($"El lote {lote.Id} es de {lote.Tipo}, no de {TipoProducto}.");
        if (!lote.EsVendible(Fecha))
            throw new ReglaNegocioException($"El lote {lote.Id} no se puede vender el {Fecha:yyyy-MM-dd} (vencido o sin existencias).");

        lote.Descontar(cantidad);
        _detalles.Add(new VentaDetalle(lote.Id, lote.FechaProduccion, cantidad));
        Cantidad += cantidad;
        Total = Cantidad * PrecioUnitario;
    }
}
