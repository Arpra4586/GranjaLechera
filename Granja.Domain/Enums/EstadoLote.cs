namespace Granja.Domain.Enums;

/// <summary>Estado de un lote del inventario en una fecha dada.</summary>
public enum EstadoLote
{
    /// <summary>Tiene existencias y no está vencido: se puede vender.</summary>
    Vigente = 1,

    /// <summary>Se vendió todo.</summary>
    Agotado = 2,

    /// <summary>Está vencido y aún tiene existencias (falta procesar vencimientos).</summary>
    Vencido = 3,

    /// <summary>Se procesó el vencimiento: lo que quedaba pasó a producto dañado.</summary>
    Danado = 4
}
