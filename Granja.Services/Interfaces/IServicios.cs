using Granja.Domain.Enums;
using Granja.Services.Dtos;

namespace Granja.Services.Interfaces;

public interface IGranjaService
{
    Task<GranjaResponse> ObtenerAsync();
    Task<GranjaResponse> ActualizarAsync(ActualizarGranjaRequest request);
    Task<List<VacaDto>> ListarVacasAsync();
}

public interface IProduccionService
{
    Task<ProduccionDiaResponse> RegistrarAsync(RegistrarProduccionRequest request);
    Task<ProduccionDiaResponse> ObtenerPorFechaAsync(DateOnly fecha);
}

public interface IInventarioService
{
    Task<LoteDto> TransformarAsync(TransformacionRequest request);
    Task<LoteDto> ObtenerLoteAsync(int id, DateOnly? fecha = null);
    Task<List<LoteDto>> ListarLotesAsync(TipoProducto? tipo, bool soloConExistencias, DateOnly? fecha);
    Task<List<InventarioResumenItem>> ResumenAsync(DateOnly? fecha);
    Task<ProcesarVencimientosResponse> ProcesarVencimientosAsync(DateOnly? fecha);
    Task<List<LoteDto>> ProximosAVencerAsync(int dias, DateOnly? fecha);
}

public interface IVentaService
{
    Task<VentaResponse> RegistrarVentaAsync(VentaRequest request);
    Task<VentaResponse> ObtenerPorIdAsync(int id);
    Task<List<VentaResponse>> ListarAsync(DateOnly? desde, DateOnly? hasta, TipoProducto? tipo);
}

public interface IReporteService
{
    Task<ReporteVentasResponse> VentasAsync(DateOnly? desde, DateOnly? hasta, TipoProducto? tipo);
    Task<ReporteLecheDiariaResponse> LecheDiariaAsync(DateOnly? desde, DateOnly? hasta);
    Task<List<ProductoDiarioItem>> ProductoDiarioAsync(DateOnly? desde, DateOnly? hasta);
    Task<List<ProductoTotalItem>> ProductoTotalAsync();
    Task<ReporteProductoDanadoResponse> ProductoDanadoAsync(DateOnly? desde, DateOnly? hasta);
    Task<ReporteVacasResponse> VacasAsync(DateOnly? desde, DateOnly? hasta);
}
