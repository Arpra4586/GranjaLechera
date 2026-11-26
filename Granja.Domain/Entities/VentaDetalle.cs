namespace Granja.Domain.Entities;

/// <summary>De qué lote salió cada parte de una venta (trazabilidad FIFO).</summary>
public class VentaDetalle
{
    public int Id { get; private set; }
    public int VentaId { get; private set; }
    public int LoteId { get; private set; }
    public DateOnly FechaProduccion { get; private set; }
    public decimal Cantidad { get; private set; }

    private VentaDetalle() { } // EF Core

    internal VentaDetalle(int loteId, DateOnly fechaProduccion, decimal cantidad)
    {
        LoteId = loteId;
        FechaProduccion = fechaProduccion;
        Cantidad = cantidad;
    }
}
