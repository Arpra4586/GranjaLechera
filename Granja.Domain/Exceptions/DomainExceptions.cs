using Granja.Domain.Enums;

namespace Granja.Domain.Exceptions;

/// <summary>Excepción base de las reglas de negocio. La capa Web la traduce a ProblemDetails.</summary>
public abstract class DomainException : Exception
{
    protected DomainException(string mensaje) : base(mensaje) { }
}

/// <summary>Dato inválido o regla violada por la petición (HTTP 400).</summary>
public class ReglaNegocioException : DomainException
{
    public ReglaNegocioException(string mensaje) : base(mensaje) { }
}

/// <summary>El recurso pedido no existe (HTTP 404).</summary>
public class EntidadNoEncontradaException : DomainException
{
    public EntidadNoEncontradaException(string entidad, object id)
        : base($"No se encontró {entidad} con identificador '{id}'.") { }
}

/// <summary>La operación choca con el estado actual de los datos (HTTP 409).</summary>
public abstract class ConflictoException : DomainException
{
    protected ConflictoException(string mensaje) : base(mensaje) { }
}

/// <summary>RN-07: no hay existencias no vencidas suficientes para la venta.</summary>
public class InventarioInsuficienteException : ConflictoException
{
    public TipoProducto Tipo { get; }
    public decimal Solicitado { get; }
    public decimal Disponible { get; }

    public InventarioInsuficienteException(TipoProducto tipo, decimal solicitado, decimal disponible)
        : base($"Inventario insuficiente de {tipo}: se pidieron {solicitado} y solo hay {disponible} sin vencer.")
    {
        Tipo = tipo;
        Solicitado = solicitado;
        Disponible = disponible;
    }
}

/// <summary>RN-02: se intentan transformar más litros de los que quedan de ese día.</summary>
public class LecheInsuficienteException : ConflictoException
{
    public DateOnly Fecha { get; }
    public decimal Solicitados { get; }
    public decimal Disponibles { get; }

    public LecheInsuficienteException(DateOnly fecha, decimal solicitados, decimal disponibles)
        : base($"Leche insuficiente el {fecha:yyyy-MM-dd}: se pidieron {solicitados} L y solo quedan {disponibles} L sin transformar.")
    {
        Fecha = fecha;
        Solicitados = solicitados;
        Disponibles = disponibles;
    }
}

/// <summary>RN-01: la producción ya fue registrada para esa vaca en esa fecha.</summary>
public class ProduccionDuplicadaException : ConflictoException
{
    public ProduccionDuplicadaException(DateOnly fecha, int vacaId)
        : base($"La producción del {fecha:yyyy-MM-dd} ya fue registrada para la vaca {vacaId}.") { }
}
