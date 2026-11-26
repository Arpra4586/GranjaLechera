using Granja.Domain.Enums;
using Granja.Domain.Exceptions;

namespace Granja.Domain.Entities;

/// <summary>
/// Entidad "Granja" del enunciado. Se llama GranjaLechera porque el nombre "Granja"
/// choca con el namespace raíz de la solución (Granja.Domain, Granja.Services...).
/// Guarda n (número de vacas), l (litros por vaca por día) y los parámetros por producto.
/// </summary>
public class GranjaLechera
{
    private readonly List<ParametroProducto> _parametros = new();

    public int Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;

    /// <summary>n: número de vacas.</summary>
    public int NumeroVacas { get; private set; }

    /// <summary>l: litros que produce cada vaca por día.</summary>
    public decimal LitrosPorVaca { get; private set; }

    public IReadOnlyCollection<ParametroProducto> Parametros => _parametros.AsReadOnly();

    /// <summary>RN-01: producción diaria esperada = n × l.</summary>
    public decimal ProduccionDiariaEsperada => NumeroVacas * LitrosPorVaca;

    private GranjaLechera() { } // EF Core

    public GranjaLechera(string nombre, int numeroVacas, decimal litrosPorVaca)
    {
        Nombre = string.IsNullOrWhiteSpace(nombre) ? "Granja" : nombre.Trim();
        Configurar(numeroVacas, litrosPorVaca);
    }

    public void Configurar(int numeroVacas, decimal litrosPorVaca)
    {
        if (numeroVacas <= 0)
            throw new ReglaNegocioException("El número de vacas (n) debe ser mayor que cero.");
        if (litrosPorVaca <= 0)
            throw new ReglaNegocioException("Los litros por vaca (l) deben ser mayores que cero.");

        NumeroVacas = numeroVacas;
        LitrosPorVaca = litrosPorVaca;
    }

    /// <summary>Crea o actualiza los parámetros de un producto.</summary>
    public void DefinirParametro(TipoProducto tipo, string? unidad, decimal litrosPorUnidad, int vidaUtilDias, decimal precioUnitario)
    {
        var existente = _parametros.FirstOrDefault(p => p.Tipo == tipo);
        if (existente is null)
            _parametros.Add(new ParametroProducto(tipo, unidad ?? "unidad", litrosPorUnidad, vidaUtilDias, precioUnitario));
        else
            existente.Actualizar(unidad ?? existente.Unidad, litrosPorUnidad, vidaUtilDias, precioUnitario);
    }

    public ParametroProducto ObtenerParametro(TipoProducto tipo) =>
        _parametros.FirstOrDefault(p => p.Tipo == tipo)
        ?? throw new EntidadNoEncontradaException("la configuración del producto", tipo);
}
