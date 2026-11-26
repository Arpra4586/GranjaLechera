using Granja.Domain.Enums;
using Granja.Domain.Exceptions;
using Granja.Services.Dtos;
using Granja.Tests.Fakes;

namespace Granja.Tests;

public class ProduccionYTransformacionTests
{
    [Fact]
    public async Task ProduccionDiaria_EsNPorL()
    {
        var e = new Escenario(numeroVacas: 10, litrosPorVaca: 15);

        var dia = await e.ProducirAsync(1);

        Assert.Equal(10, dia.VacasRegistradas);
        Assert.Equal(150m, dia.TotalLitros);
        Assert.Equal(1, e.Uow.VecesGuardado);
    }

    [Fact]
    public async Task ProduccionDiaria_NoSePuedeRegistrarDosVecesLaMismaFecha()
    {
        var e = new Escenario();
        await e.ProducirAsync(1);

        await Assert.ThrowsAsync<ProduccionDuplicadaException>(() => e.ProducirAsync(1));
        Assert.Equal(10, e.Produccion.Items.Count); // no se duplicó nada
    }

    [Fact]
    public async Task ProduccionDiaria_ConDetallePorVaca_UsaLosLitrosReales()
    {
        var e = new Escenario(numeroVacas: 3, litrosPorVaca: 15);

        var dia = await e.ProduccionService.RegistrarAsync(new RegistrarProduccionRequest
        {
            Fecha = Escenario.Dia(1),
            Detalle = new() { new ProduccionVacaRequest { VacaId = 1, Litros = 20 } }
        });

        Assert.Equal(50m, dia.TotalLitros); // 20 + 15 + 15
    }

    [Fact]
    public async Task Transformar_NoPermiteMasLitrosQueLosDelDia()
    {
        var e = new Escenario();
        await e.ProducirAsync(1);                              // 150 L
        await e.TransformarAsync(1, TipoProducto.Queso, 100);  // quedan 50 L

        var ex = await Assert.ThrowsAsync<LecheInsuficienteException>(
            () => e.TransformarAsync(1, TipoProducto.Yogurt, 51));

        Assert.Equal(50m, ex.Disponibles);
        Assert.Single(e.Lotes.Items);
    }

    [Fact]
    public async Task Transformar_SinProduccionEseDia_Falla()
    {
        var e = new Escenario();
        await e.ProducirAsync(1);

        await Assert.ThrowsAsync<LecheInsuficienteException>(
            () => e.TransformarAsync(2, TipoProducto.Queso, 10)); // el día 2 no hay leche
    }
}
