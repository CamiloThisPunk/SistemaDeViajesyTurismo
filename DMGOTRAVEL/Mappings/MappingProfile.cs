using AutoMapper;
using DMGOTRAVEL.Domain.Entities;
using DMGOTRAVEL.Web.DTOs;

namespace DMGOTRAVEL.Web.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Mapeo de Destino
        CreateMap<Destino, DestinoDTO>().ReverseMap();

        // Mapeo de Reserva
        CreateMap<Reserva, ReservaDTO>()
            .ForMember(dest => dest.NombreUsuario, opt => opt.MapFrom(src => src.Usuario.NombreCompleto))
            .ForMember(dest => dest.NombreDestino, opt => opt.MapFrom(src => src.Destino.Nombre))
            .ForMember(dest => dest.PrecioTotal, opt => opt.MapFrom(src => src.Destino.Precio * src.NumeroPersonas));

        CreateMap<ReservaDTO, Reserva>()
            .ForMember(dest => dest.Usuario, opt => opt.Ignore())
            .ForMember(dest => dest.Destino, opt => opt.Ignore())
            .ForMember(dest => dest.Pago, opt => opt.Ignore());

        // Mapeo de Pago
        CreateMap<Pago, PagoDTO>()
            .ForMember(dest => dest.VoucherFile, opt => opt.Ignore())
            .ForMember(dest => dest.NombreDestino, opt => opt.MapFrom(src => src.Reserva.Destino.Nombre))
            .ForMember(dest => dest.NombreUsuario, opt => opt.MapFrom(src => src.Reserva.Usuario.NombreCompleto));

        CreateMap<PagoDTO, Pago>()
            .ForMember(dest => dest.Reserva, opt => opt.Ignore())
            .ForMember(dest => dest.VoucherUrl, opt => opt.Ignore());

        // Mapeo de Usuario
        CreateMap<Usuario, UsuarioDTO>().ReverseMap()
            .ForMember(dest => dest.Reservas, opt => opt.Ignore());
    }
}
