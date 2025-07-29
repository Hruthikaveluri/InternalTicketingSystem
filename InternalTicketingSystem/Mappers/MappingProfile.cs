using AutoMapper;
using InternalTicketingSystem.DTOs;
using InternalTicketingSystem.Models;

namespace InternalTicketingSystem.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<TicketDTO, Ticket>()
                .ForMember(dest => dest.Creator, opt => opt.Ignore())
                .ForMember(dest => dest.Assignee, opt => opt.Ignore());

            //CreateMap<Ticket, TicketDTO>()
            //    .ForMember(dest => dest.Assignee, opt => opt.MapFrom(src => src.Assignee.Name));


            CreateMap<Ticket, TicketDTO>()
                .ForMember(dest => dest.Assignee, opt => opt.MapFrom(src => src.Assignee.Name))
                .ForMember(dest => dest.Assignee, opt => opt.MapFrom(src => src.Assignee.Name));

            CreateMap<User, UserDTO>().ReverseMap();


        }
    }
}
