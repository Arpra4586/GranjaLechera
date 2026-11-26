using AutoMapper;
using Granja.Domain.Entities;
using Granja.Domain.Exceptions;
using Granja.Domain.Interfaces;
using Granja.Services.Dtos;
using Granja.Services.Interfaces;

namespace Granja.Services.Services;

public class ProduccionService : IProduccionService
{
    private readonly IGranjaRepository _granjas;
    private readonly IVacaRepository _vacas;
    private readonly IProduccionRepository _produccion;
    private readonly ILoteRepository _lotes;
    private readonly IUnitOfWork _uow;
    private readonly IClock _clock;
    private readonly IMapper _mapper;

    public ProduccionService(IGranjaRepository granjas, IVacaRepository vacas, IProduccionRepository produccion,
        ILoteRepository lotes, IUnitOfWork uow, IClock clock, IMapper mapper)
    {
        _granjas = granjas;
        _vacas = vacas;
        _produccion = produccion;
        _lotes = lotes;
        _uow = uow;
        _clock = clock;
        _mapper = mapper;
    }

    /// <summary>
    /// RN-01: registra la producción del día para cada vaca activa (n vacas × l litros).
    /// Si ya existe registro de alguna vaca en esa fecha, se rechaza todo con 409.
    /// </summary>
    public async Task<ProduccionDiaResponse> RegistrarAsync(RegistrarProduccionRequest request)
    {
        var fecha = request.Fecha ?? _clock.Today;
        var granja = await _granjas.ObtenerAsync()
                     ?? throw new EntidadNoEncontradaException("la granja", "configuración");

        var activas = await _vacas.ObtenerActivasAsync();
        if (activas.Count == 0)
            throw new ReglaNegocioException("La granja no tiene vacas activas.");

        // Por defecto cada vaca produce l litros; el detalle permite registrar valores reales.
        var litrosPorVaca = activas.ToDictionary(v => v.Id, _ => granja.LitrosPorVaca);
        foreach (var d in request.Detalle ?? new())
        {
            if (!litrosPorVaca.ContainsKey(d.VacaId))
                throw new EntidadNoEncontradaException("la vaca activa", d.VacaId);
            litrosPorVaca[d.VacaId] = d.Litros;
        }

        foreach (var vacaId in litrosPorVaca.Keys)
        {
            if (await _produccion.ExisteAsync(vacaId, fecha))
                throw new ProduccionDuplicadaException(fecha, vacaId);
        }

        foreach (var (vacaId, litros) in litrosPorVaca)
            await _produccion.AgregarAsync(new ProduccionLeche(vacaId, fecha, litros));

        await _uow.SaveChangesAsync();
        return await ObtenerPorFechaAsync(fecha);
    }

    public async Task<ProduccionDiaResponse> ObtenerPorFechaAsync(DateOnly fecha)
    {
        var registros = await _produccion.ObtenerPorFechaAsync(fecha);
        var transformados = (await _lotes.ObtenerPorFechaProduccionAsync(fecha)).Sum(l => l.LitrosUsados);
        var total = registros.Sum(r => r.Litros);

        return new ProduccionDiaResponse
        {
            Fecha = fecha,
            VacasRegistradas = registros.Count,
            TotalLitros = total,
            LitrosTransformados = transformados,
            LitrosDisponibles = total - transformados,
            Registros = _mapper.Map<List<ProduccionLecheDto>>(registros.OrderBy(r => r.VacaId).ToList())
        };
    }
}
