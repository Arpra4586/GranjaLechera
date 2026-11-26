using AutoMapper;
using Granja.Domain.Entities;
using Granja.Domain.Exceptions;
using Granja.Domain.Interfaces;
using Granja.Services.Dtos;
using Granja.Services.Interfaces;

namespace Granja.Services.Services;

public class GranjaService : IGranjaService
{
    private readonly IGranjaRepository _granjas;
    private readonly IVacaRepository _vacas;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GranjaService(IGranjaRepository granjas, IVacaRepository vacas, IUnitOfWork uow, IMapper mapper)
    {
        _granjas = granjas;
        _vacas = vacas;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<GranjaResponse> ObtenerAsync() =>
        _mapper.Map<GranjaResponse>(await ObtenerGranjaAsync());

    public async Task<GranjaResponse> ActualizarAsync(ActualizarGranjaRequest request)
    {
        var granja = await ObtenerGranjaAsync();

        granja.Configurar(request.NumeroVacas, request.LitrosPorVaca);
        foreach (var p in request.Parametros ?? new())
            granja.DefinirParametro(p.Tipo, p.Unidad, p.LitrosPorUnidad, p.VidaUtilDias, p.PrecioUnitario);

        await SincronizarVacasAsync(granja.NumeroVacas);
        await _uow.SaveChangesAsync();

        return _mapper.Map<GranjaResponse>(granja);
    }

    public async Task<List<VacaDto>> ListarVacasAsync() =>
        _mapper.Map<List<VacaDto>>((await _vacas.ObtenerTodasAsync()).OrderBy(v => v.Id).ToList());

    /// <summary>Deja exactamente n vacas activas: crea las que falten y desactiva las sobrantes.</summary>
    private async Task SincronizarVacasAsync(int numeroVacas)
    {
        var todas = (await _vacas.ObtenerTodasAsync()).OrderBy(v => v.Id).ToList();

        for (var i = 0; i < todas.Count; i++)
        {
            if (i < numeroVacas) todas[i].Activar();
            else todas[i].Desactivar();
        }

        for (var i = todas.Count; i < numeroVacas; i++)
            await _vacas.AgregarAsync(new Vaca($"V-{i + 1:000}"));
    }

    private async Task<GranjaLechera> ObtenerGranjaAsync() =>
        await _granjas.ObtenerAsync() ?? throw new EntidadNoEncontradaException("la granja", "configuración");
}
