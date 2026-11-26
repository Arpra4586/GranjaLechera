using Granja.Domain.Entities;
using Granja.Domain.Enums;
using Granja.Domain.Exceptions;

namespace Granja.Tests;

/// <summary>Pruebas de las reglas que viven en el dominio.</summary>
public class LoteProductoTests
{
    private static readonly DateOnly Hoy = new(2026, 12, 1);

    private static LoteProducto NuevoLote(TipoProducto tipo, decimal litros)
    {
        var parametro = tipo == TipoProducto.Queso
            ? new ParametroProducto(TipoProducto.Queso, "kg", 10, 30, 28000)
            : new ParametroProducto(TipoProducto.Yogurt, "L", 1, 15, 8000);
        return LoteProducto.Crear(parametro, Hoy, litros);
    }

    [Fact]
    public void Crear_CalculaCantidadConElRendimiento_YLaFechaDeVencimiento()
    {
        var queso = NuevoLote(TipoProducto.Queso, 100);
        var yogurt = NuevoLote(TipoProducto.Yogurt, 50);

        Assert.Equal(10m, queso.CantidadInicial);           // 100 L ÷ 10 L/kg
        Assert.Equal(new DateOnly(2026, 12, 31), queso.FechaVencimiento);
        Assert.Equal(50m, yogurt.CantidadInicial);          // 50 L ÷ 1 L/L
        Assert.Equal(new DateOnly(2026, 12, 16), yogurt.FechaVencimiento);
    }

    [Fact]
    public void EstaVencido_SoloCuandoLaFechaEsMayorQueElVencimiento()
    {
        var yogurt = NuevoLote(TipoProducto.Yogurt, 50); // vence el 16

        Assert.False(yogurt.EstaVencido(new DateOnly(2026, 12, 16)));
        Assert.True(yogurt.EstaVencido(new DateOnly(2026, 12, 17)));
    }

    [Fact]
    public void Descontar_MasDeLoDisponible_Falla()
    {
        var queso = NuevoLote(TipoProducto.Queso, 100);

        Assert.Throws<ReglaNegocioException>(() => queso.Descontar(11));
        Assert.Throws<ReglaNegocioException>(() => queso.Descontar(0));
        Assert.Equal(10m, queso.CantidadDisponible);
    }

    [Fact]
    public void ProcesarVencimiento_PasaLoDisponibleADanado()
    {
        var yogurt = NuevoLote(TipoProducto.Yogurt, 50);
        yogurt.Descontar(20);

        var noVencido = yogurt.ProcesarVencimiento(new DateOnly(2026, 12, 10));
        var perdida = yogurt.ProcesarVencimiento(new DateOnly(2026, 12, 17));

        Assert.Equal(0m, noVencido);
        Assert.Equal(30m, perdida);
        Assert.Equal(0m, yogurt.CantidadDisponible);
        Assert.Equal(30m, yogurt.CantidadDanada);
        Assert.Equal(EstadoLote.Danado, yogurt.ObtenerEstado(new DateOnly(2026, 12, 17)));
    }
}
