using AutoMapper;
using Granja.Domain.Entities;
using Granja.Domain.Enums;
using Granja.Services.Dtos;
using Granja.Services.Mapping;
using Granja.Services.Services;

namespace Granja.Tests.Fakes;

/// <summary>
/// Arma todos los servicios con repositorios en memoria y la configuración del enunciado:
/// n = 10 vacas, l = 15 L, queso 10 L/kg y 30 días, yogurt 1 L/L y 15 días.
/// El "día 1" es 2026-12-01.
/// </summary>
public class Escenario
{
    public static readonly DateOnly Dia1 = new(2026, 12, 1);
    public static DateOnly Dia(int n) => Dia1.AddDays(n - 1);

    public FakeGranjaRepository Granjas { get; } = new();
    public FakeVacaRepository Vacas { get; } = new();
    public FakeProduccionRepository Produccion { get; } = new();
    public FakeLoteRepository Lotes { get; } = new();
    public FakeVentaRepository Ventas { get; } = new();
    public FakeUnitOfWork Uow { get; } = new();
    public FakeClock Clock { get; } = new(Dia1);

    public GranjaService GranjaService { get; }
    public ProduccionService ProduccionService { get; }
    public InventarioService InventarioService { get; }
    public VentaService VentaService { get; }
    public ReporteService ReporteService { get; }

    public Escenario(int numeroVacas = 10, decimal litrosPorVaca = 15)
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<GranjaProfile>()).CreateMapper();

        var granja = new GranjaLechera("Granja de prueba", numeroVacas, litrosPorVaca);
        granja.DefinirParametro(TipoProducto.Queso, "kg", 10, 30, 28000);
        granja.DefinirParametro(TipoProducto.Yogurt, "L", 1, 15, 8000);
        Granjas.AgregarAsync(granja).Wait();
        for (var i = 1; i <= numeroVacas; i++)
            Vacas.AgregarAsync(new Vaca($"V-{i:000}")).Wait();

        GranjaService = new GranjaService(Granjas, Vacas, Uow, mapper);
        ProduccionService = new ProduccionService(Granjas, Vacas, Produccion, Lotes, Uow, Clock, mapper);
        InventarioService = new InventarioService(Granjas, Produccion, Lotes, Uow, Clock, mapper);
        VentaService = new VentaService(Granjas, Lotes, Ventas, Uow, Clock, mapper);
        ReporteService = new ReporteService(Granjas, Vacas, Produccion, Lotes, Ventas);
    }

    // Atajos para escribir las pruebas más cortas
    public Task<ProduccionDiaResponse> ProducirAsync(int dia) =>
        ProduccionService.RegistrarAsync(new RegistrarProduccionRequest { Fecha = Dia(dia) });

    public Task<LoteDto> TransformarAsync(int dia, TipoProducto tipo, decimal litros) =>
        InventarioService.TransformarAsync(new TransformacionRequest { Fecha = Dia(dia), TipoProducto = tipo, Litros = litros });

    public Task<VentaResponse> VenderAsync(int dia, TipoProducto tipo, decimal cantidad) =>
        VentaService.RegistrarVentaAsync(new VentaRequest { Fecha = Dia(dia), TipoProducto = tipo, Cantidad = cantidad });
}
