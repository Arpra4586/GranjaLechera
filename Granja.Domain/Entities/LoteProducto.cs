using Granja.Domain.Enums;
using Granja.Domain.Exceptions;

namespace Granja.Domain.Entities;

/// <summary>
/// Lote del inventario I. Las reglas del lote (vencimiento, descuento, daño) viven aquí,
/// en el dominio, y no en los servicios.
/// </summary>
public class LoteProducto
{
    public int Id { get; private set; }
    public TipoProducto Tipo { get; private set; }
    public DateOnly FechaProduccion { get; private set; }
    public DateOnly FechaVencimiento { get; private set; }

    /// <summary>Litros de leche que se usaron para elaborar el lote.</summary>
    public decimal LitrosUsados { get; private set; }

    public decimal CantidadInicial { get; private set; }
    public decimal CantidadDisponible { get; private set; }
    public decimal CantidadDanada { get; private set; }

    /// <summary>Lo que salió por ventas.</summary>
    public decimal CantidadVendida => CantidadInicial - CantidadDisponible - CantidadDanada;

    private LoteProducto() { } // EF Core

    /// <summary>RN-03 y RN-04: crea el lote a partir de los litros transformados.</summary>
    public static LoteProducto Crear(ParametroProducto parametro, DateOnly fechaProduccion, decimal litrosUsados)
    {
        ArgumentNullException.ThrowIfNull(parametro);
        if (litrosUsados <= 0)
            throw new ReglaNegocioException("Los litros a transformar deben ser mayores que cero.");

        var cantidad = parametro.CalcularCantidad(litrosUsados);
        return new LoteProducto
        {
            Tipo = parametro.Tipo,
            FechaProduccion = fechaProduccion,
            FechaVencimiento = parametro.CalcularVencimiento(fechaProduccion),
            LitrosUsados = litrosUsados,
            CantidadInicial = cantidad,
            CantidadDisponible = cantidad,
            CantidadDanada = 0
        };
    }

    /// <summary>RN-08: un lote está vencido cuando la fecha de venta es mayor que la de vencimiento.</summary>
    public bool EstaVencido(DateOnly fecha) => fecha > FechaVencimiento;

    /// <summary>Se puede vender si tiene existencias y no está vencido.</summary>
    public bool EsVendible(DateOnly fecha) => CantidadDisponible > 0 && !EstaVencido(fecha);

    public EstadoLote ObtenerEstado(DateOnly fecha)
    {
        if (CantidadDisponible > 0)
            return EstaVencido(fecha) ? EstadoLote.Vencido : EstadoLote.Vigente;
        return CantidadDanada > 0 ? EstadoLote.Danado : EstadoLote.Agotado;
    }

    public void Descontar(decimal cantidad)
    {
        if (cantidad <= 0 || cantidad > CantidadDisponible)
            throw new ReglaNegocioException($"Cantidad inválida para el lote {Id}.");
        CantidadDisponible -= cantidad;
    }

    public decimal MarcarComoDanado()
    {
        var perdida = CantidadDisponible;
        CantidadDanada += perdida;
        CantidadDisponible = 0;
        return perdida;
    }

    /// <summary>RN-08: si el lote está vencido en esa fecha, lo disponible pasa a dañado.</summary>
    /// <returns>Cantidad que pasó a dañada (0 si no aplica).</returns>
    public decimal ProcesarVencimiento(DateOnly fecha)
    {
        if (!EstaVencido(fecha) || CantidadDisponible == 0)
            return 0;
        return MarcarComoDanado();
    }
}
