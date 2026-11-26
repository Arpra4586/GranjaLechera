using Granja.Domain.Exceptions;

namespace Granja.Domain.Entities;

/// <summary>
/// Leche que produjo una vaca en una fecha (Milk en el diagrama).
/// RN-01: hay un único registro por vaca y por fecha (índice único en la base de datos).
/// </summary>
public class ProduccionLeche
{
    public int Id { get; private set; }
    public int VacaId { get; private set; }
    public DateOnly Fecha { get; private set; }
    public decimal Litros { get; private set; }

    private ProduccionLeche() { } // EF Core

    public ProduccionLeche(int vacaId, DateOnly fecha, decimal litros)
    {
        if (vacaId <= 0)
            throw new ReglaNegocioException("La vaca es obligatoria.");
        if (litros < 0)
            throw new ReglaNegocioException("Los litros producidos no pueden ser negativos.");

        VacaId = vacaId;
        Fecha = fecha;
        Litros = litros;
    }
}
