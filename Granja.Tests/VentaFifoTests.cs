using Granja.Domain.Enums;
using Granja.Domain.Exceptions;
using Granja.Tests.Fakes;

namespace Granja.Tests;

public class VentaFifoTests
{
    /// <summary>Días 1 y 2 del escenario de referencia: Q1 = 10 kg, Y1 = 50 L, Q2 = 15 kg.</summary>
    private static async Task<Escenario> EscenarioBaseAsync()
    {
        var e = new Escenario();
        await e.ProducirAsync(1);
        await e.TransformarAsync(1, TipoProducto.Queso, 100);  // Q1: 10 kg
        await e.TransformarAsync(1, TipoProducto.Yogurt, 50);  // Y1: 50 L
        await e.ProducirAsync(2);
        await e.TransformarAsync(2, TipoProducto.Queso, 150);  // Q2: 15 kg
        return e;
    }

    [Fact]
    public async Task Venta_TomaPrimeroDelLoteMasAntiguo()
    {
        var e = await EscenarioBaseAsync();

        var venta = await e.VenderAsync(3, TipoProducto.Queso, 4);

        var detalle = Assert.Single(venta.Detalle);
        Assert.Equal(Escenario.Dia(1), detalle.FechaProduccion);
        Assert.Equal(6m, e.Lotes.Items.Single(l => l.FechaProduccion == Escenario.Dia(1) && l.Tipo == TipoProducto.Queso).CantidadDisponible);
        Assert.Equal(15m, e.Lotes.Items.Single(l => l.FechaProduccion == Escenario.Dia(2)).CantidadDisponible);
    }

    [Fact]
    public async Task Venta_QueExcedeUnLote_ConsumeElSiguiente_YGeneraVariosDetalles()
    {
        var e = await EscenarioBaseAsync();

        var venta = await e.VenderAsync(3, TipoProducto.Queso, 12);

        Assert.Equal(2, venta.Detalle.Count);
        Assert.Equal(10m, venta.Detalle[0].Cantidad);   // todo Q1
        Assert.Equal(2m, venta.Detalle[1].Cantidad);    // 2 kg de Q2
        Assert.Equal(28000m, venta.PrecioUnitario);
        Assert.Equal(336000m, venta.Total);

        var q1 = e.Lotes.Items.Single(l => l.Id == venta.Detalle[0].LoteId);
        var q2 = e.Lotes.Items.Single(l => l.Id == venta.Detalle[1].LoteId);
        Assert.Equal(0m, q1.CantidadDisponible);
        Assert.Equal(13m, q2.CantidadDisponible);
    }

    [Fact]
    public async Task Venta_NuncaUsaUnLoteVencido_AunqueSeaElMasAntiguo()
    {
        var e = new Escenario();
        await e.ProducirAsync(1);
        await e.TransformarAsync(1, TipoProducto.Yogurt, 50);   // vence el día 16
        await e.ProducirAsync(10);
        await e.TransformarAsync(10, TipoProducto.Yogurt, 40);  // vence el día 25

        var venta = await e.VenderAsync(17, TipoProducto.Yogurt, 5);

        var detalle = Assert.Single(venta.Detalle);
        Assert.Equal(Escenario.Dia(10), detalle.FechaProduccion);
        Assert.Equal(50m, e.Lotes.Items.Single(l => l.FechaProduccion == Escenario.Dia(1)).CantidadDisponible);
    }

    [Fact]
    public async Task Venta_ConExistenciasInsuficientes_NoModificaElInventario()
    {
        var e = await EscenarioBaseAsync();
        var guardadosAntes = e.Uow.VecesGuardado;

        var ex = await Assert.ThrowsAsync<InventarioInsuficienteException>(
            () => e.VenderAsync(3, TipoProducto.Queso, 26)); // solo hay 25 kg

        Assert.Equal(25m, ex.Disponible);
        Assert.Equal(10m, e.Lotes.Items[0].CantidadDisponible);
        Assert.Equal(15m, e.Lotes.Items.Single(l => l.FechaProduccion == Escenario.Dia(2)).CantidadDisponible);
        Assert.Empty(e.Ventas.Items);
        Assert.Equal(guardadosAntes, e.Uow.VecesGuardado);
    }

    [Fact]
    public async Task Venta_ConCantidadCero_EsInvalida()
    {
        var e = await EscenarioBaseAsync();

        await Assert.ThrowsAsync<ReglaNegocioException>(() => e.VenderAsync(3, TipoProducto.Queso, 0));
    }
}
