using Granja.Domain.Exceptions;

namespace Granja.Domain.Entities;

/// <summary>Vaca de la granja (Cow en el diagrama). Permite el reporte de producción por vaca.</summary>
public class Vaca
{
    public int Id { get; private set; }
    public string Codigo { get; private set; } = string.Empty;
    public string Nombre { get; private set; } = string.Empty;

    /// <summary>Las vacas inactivas no producen (por ejemplo si se reduce n).</summary>
    public bool Activa { get; private set; }

    private Vaca() { } // EF Core

    public Vaca(string codigo, string? nombre = null)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ReglaNegocioException("El código de la vaca es obligatorio.");

        Codigo = codigo.Trim();
        Nombre = string.IsNullOrWhiteSpace(nombre) ? Codigo : nombre.Trim();
        Activa = true;
    }

    public void Activar() => Activa = true;
    public void Desactivar() => Activa = false;
}
