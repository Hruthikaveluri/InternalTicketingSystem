using AutoMapper;
using InternalTicketingSystem.DTOs.Team;
using InternalTicketingSystem.DTOs.Ticket;
using InternalTicketingSystem.DTOs.User;
using InternalTicketingSystem.Models;

namespace InternalTicketingSystem.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Ticket, TicketDTO>()
            .ForMember(dest => dest.Creator, opt => opt.MapFrom(src => src.Creator.Name))
            .ForMember(dest => dest.Assignee, opt => opt.MapFrom(src => src.Assignee.Name)).ReverseMap()

            .ForMember(dest => dest.Creator, opt => opt.Ignore())   // Prevents AutoMapper from trying to map a string to User
                .ForMember(dest => dest.Assignee, opt => opt.Ignore());

            //CreateMap<User, UserDTO>().ReverseMap();


            CreateMap<User, UserDTO>()
            .ForMember(dest => dest.TeamName, opt => opt.MapFrom(src => src.Team.TeamName));



        }
    }
}
