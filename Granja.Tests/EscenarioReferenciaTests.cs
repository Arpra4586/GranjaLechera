using Granja.Domain.Enums;
using Granja.Domain.Exceptions;
using Granja.Services.Dtos;
using Granja.Tests.Fakes;

namespace Granja.Tests;

/// <summary>Escenario de referencia del punto 8 del taller, de principio a fin.</summary>
public class EscenarioReferenciaTests
{
    private static async Task<Escenario> EjecutarEscenarioAsync()
    {
        var e = new Escenario(numeroVacas: 10, litrosPorVaca: 15);

        // Día 1: 150 L → 100 L a queso (Q1 = 10 kg) y 50 L a yogurt (Y1 = 50 L, vence el día 16)
        await e.ProducirAsync(1);
        await e.TransformarAsync(1, TipoProducto.Queso, 100);
        await e.TransformarAsync(1, TipoProducto.Yogurt, 50);

        // Día 2: 150 L a queso (Q2 = 15 kg)
        await e.ProducirAsync(2);
        await e.TransformarAsync(2, TipoProducto.Queso, 150);

        // Día 3: venta de 12 kg de queso y 20 L de yogurt
        await e.VenderAsync(3, TipoProducto.Queso, 12);
        await e.VenderAsync(3, TipoProducto.Yogurt, 20);

        // Día 17: procesar vencimientos
        await e.InventarioService.ProcesarVencimientosAsync(Escenario.Dia(17));
        return e;
    }

    [Fact]
    public async Task Dia17_VentaDeYogurt_SeRechazaPorqueNoHayExistenciasNoVencidas()
    {
        var e = await EjecutarEscenarioAsync();

        await Assert.ThrowsAsync<InventarioInsuficienteException>(() => e.VenderAsync(17, TipoProducto.Yogurt, 5));
    }

    [Fact]
    public async Task ProcesarVencimientos_PasaADanado_YElReporteLoRefleja()
    {
        var e = new Escenario();
        await e.ProducirAsync(1);
        await e.TransformarAsync(1, TipoProducto.Yogurt, 50);
        await e.VenderAsync(3, TipoProducto.Yogurt, 20);

        var resultado = await e.InventarioService.ProcesarVencimientosAsync(Escenario.Dia(17));
        var reporte = await e.ReporteService.ProductoDanadoAsync(null, null);

        Assert.Equal(1, resultado.LotesAfectados);
        Assert.Equal(30m, resultado.TotalDanado);
        var lote = Assert.Single(reporte.Lotes);
        Assert.Equal(30m, lote.CantidadDanada);
        Assert.Equal(Escenario.Dia(16), lote.FechaVencimiento);
    }

    [Fact]
    public async Task ReporteProductoTotal_CoincideConLaTablaDelTaller()
    {
        var e = await EjecutarEscenarioAsync();

        var reporte = await e.ReporteService.ProductoTotalAsync();

        var queso = reporte.Single(r => r.TipoProducto == TipoProducto.Queso);
        Assert.Equal(25m, queso.Producido);
        Assert.Equal(12m, queso.Vendido);
        Assert.Equal(13m, queso.Disponible);
        Assert.Equal(0m, queso.Danado);

        var yogurt = reporte.Single(r => r.TipoProducto == TipoProducto.Yogurt);
        Assert.Equal(50m, yogurt.Producido);
        Assert.Equal(20m, yogurt.Vendido);
        Assert.Equal(0m, yogurt.Disponible);
        Assert.Equal(30m, yogurt.Danado);
    }

    [Fact]
    public async Task ReporteLecheDiaria_Muestra150LitrosLosDias1Y2()
    {
        var e = await EjecutarEscenarioAsync();

        var reporte = await e.ReporteService.LecheDiariaAsync(null, null);

        Assert.Equal(2, reporte.Dias.Count);
        Assert.All(reporte.Dias, d => Assert.Equal(150m, d.LitrosProducidos));
        Assert.All(reporte.Dias, d => Assert.Equal(0m, d.LitrosNoAprovechados));
    }

    [Fact]
    public async Task ReporteVentas_TieneTotalGeneral()
    {
        var e = await EjecutarEscenarioAsync();

        var reporte = await e.ReporteService.VentasAsync(Escenario.Dia(1), Escenario.Dia(30), null);

        Assert.Equal(2, reporte.Ventas.Count);
        Assert.Equal(336000m + 160000m, reporte.TotalGeneral); // 12 × 28.000 + 20 × 8.000
    }

    [Fact]
    public async Task ReporteVacas_EncuentraMayorMenorYDebajoDelPromedio()
    {
        var e = new Escenario(numeroVacas: 3, litrosPorVaca: 15);
        await e.ProduccionService.RegistrarAsync(new RegistrarProduccionRequest
        {
            Fecha = Escenario.Dia(1),
            Detalle = new()
            {
                new ProduccionVacaRequest { VacaId = 1, Litros = 20 },
                new ProduccionVacaRequest { VacaId = 2, Litros = 15 },
                new ProduccionVacaRequest { VacaId = 3, Litros = 10 }
            }
        });

        var reporte = await e.ReporteService.VacasAsync(null, null);

        Assert.Equal(15m, reporte.PromedioGeneral);
        Assert.Equal(1, Assert.Single(reporte.MayorProduccion).VacaId);
        Assert.Equal(3, Assert.Single(reporte.MenorProduccion).VacaId);
        Assert.Equal(3, Assert.Single(reporte.DebajoDelPromedio).VacaId);
    }
}
