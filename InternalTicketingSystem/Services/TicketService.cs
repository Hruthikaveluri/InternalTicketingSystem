using Microsoft.EntityFrameworkCore;
using InternalTicketingSystem.DTOs;
using InternalTicketingSystem.Models;
using InternalTicketingSystem.Repositories;
using InternalTicketingSystem.Data;
using InternalTicketingSystem.Mappers;
using AutoMapper;

namespace InternalTicketingSystem.Services
{
    public class TicketService:ITicketService
    {
        private readonly AppDbContext _appDbContext;
        private readonly IGenericRepository<Ticket> _genericRepository;
        private readonly IMapper _mappers;
        private readonly IUserService _userService;

        public TicketService(IGenericRepository<Ticket> repository, AppDbContext appDbContext, IMapper mappers, IUserService userService)
        {
            _appDbContext = appDbContext;
            _genericRepository = repository;
            _mappers = mappers;
            _userService = userService;
        }

        public TicketCreateResponseDTO AddTicket(TicketDTO ticketDto)
        {
            var assgine = _appDbContext.users.FirstOrDefault(u => u.Name == ticketDto.Assignee);
            var creator=_appDbContext.users.FirstOrDefault(u=>u.Name==ticketDto.Creator);
            if (assgine == null)
                throw new Exception("Assignee not found.");
            if (creator == null)
                throw new Exception("creator not found.");

            var ticket = new Ticket
            {
                Title = ticketDto.Title,
                Description = ticketDto.Description,
                Status = ticketDto.Status,
                Priority = ticketDto.Priority,
                CreatedDate = ticketDto.CreatedDate,
                AssigneeId = assgine.UserId,
                CreatorId = creator.UserId,
                Category = ticketDto.Category,
                TeamName = ticketDto.TeamName,
                Creator = creator,
                Assignee = assgine,
            };
            try
            {
                _genericRepository.AddRecord(ticket);
            }
            catch (Exception ex)
            {
                // Log inner exception details
                Console.WriteLine("ERROR: " + ex.Message);
                if (ex.InnerException != null)
                    Console.WriteLine("INNER: " + ex.InnerException.Message);
                throw;
            }


            return new TicketCreateResponseDTO
            {
                TicketId = ticket.TicketId,
                Message = "Ticket created successfully"
            };
        }

        public List<TicketDTO> GetTicketByUserID(int id)
        {
            // Get tickets where the user is either the creator 
            var tickets = _genericRepository.GetAllRecords()
                .Where(t => t.CreatorId == id).ToList();

            var result = new List<TicketDTO>();

            foreach (var ticket in tickets)
            {
                // Fetch related users
                var assignee = _userService.GetByUserID(ticket.AssigneeId);
                var creator = _userService.GetByUserID(ticket.CreatorId);

                var dto = new TicketDTO
                {
                    Title = ticket.Title,
                    Description = ticket.Description,
                    Status = ticket.Status,
                    Priority = ticket.Priority,
                    CreatedDate = ticket.CreatedDate,
                    Creator = creator.Name,
                    Assignee = assignee.Name,
                    Category = ticket.Category,
                    TeamName = ticket.TeamName
                };

                result.Add(dto);
            }

            return result;
        }


        public TicketDTO GetTicketByTicketID(int id)
        {
            var ticket = _genericRepository.GetRecordByID(id);

            if (ticket == null) return null;

            var Assignee=_userService.GetByUserID(ticket.AssigneeId);
            var Creator=_userService.GetByUserID(ticket.CreatorId);

            var dto = new TicketDTO
            {
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.Status,
                Priority = ticket.Priority,
                CreatedDate = ticket.CreatedDate,
                Creator=ticket.Creator.Name,
                Assignee = ticket.Assignee.Name, // converting User object to Name string
                Category = ticket.Category,
                TeamName = ticket.TeamName
            };

            return dto;
        }



        public TicketDTO UpdateTicket(TicketDTO ticket, int id)
        {
            var creatorUser = _userService.GetUserByName(ticket.Creator);
            var assigneeUser = _userService.GetUserByName(ticket.Assignee);

            if (creatorUser == null || assigneeUser == null)
                throw new Exception("Invalid user(s) provided.");

            var req_entity = _mappers.Map<Ticket>(ticket);
            req_entity.CreatorId = creatorUser.UserId;
            req_entity.AssigneeId = assigneeUser.UserId;
            req_entity.TicketId = id;

            var result = _genericRepository.UpdateRecord(req_entity);
            return _mappers.Map<TicketDTO>(result);
        }

        public int DeleteTicket(int id)
        {
            return _genericRepository.DeleteRecord(id);
        }

    }
}
