using AutoMapper;
using Granja.Domain.Entities;
using Granja.Services.Dtos;

namespace Granja.Services.Mapping;

/// <summary>Mapeos entidad → DTO. Las entidades nunca salen por la API.</summary>
public class GranjaProfile : Profile
{
    public GranjaProfile()
    {
        CreateMap<ParametroProducto, ParametroProductoDto>();
        CreateMap<GranjaLechera, GranjaResponse>();
        CreateMap<Vaca, VacaDto>();
        CreateMap<ProduccionLeche, ProduccionLecheDto>();

        // El estado depende de la fecha de consulta, por eso lo calcula el servicio.
        CreateMap<LoteProducto, LoteDto>()
            .ForMember(d => d.Estado, o => o.Ignore());

        CreateMap<VentaDetalle, VentaDetalleDto>();
        CreateMap<Venta, VentaResponse>()
            .ForMember(d => d.Detalle, o => o.MapFrom(s => s.Detalles));
    }
}
