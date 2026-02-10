using AutoMapper;
using VehicleManagement.Application.DTOs.Responses;
using VehicleManagement.Domain.Entities;

namespace VehicleManagement.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Usuario, UsuarioResponse>();
        CreateMap<Veiculo, VeiculoResponse>()
            .ForMember(dest => dest.Marca, opt => opt.MapFrom(src => src.Marca.ToString()));
    }
}

