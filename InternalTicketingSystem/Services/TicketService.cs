using AutoMapper;
using InternalTicketingSystem.Controllers;
using InternalTicketingSystem.Data;
using InternalTicketingSystem.Mappers;
using InternalTicketingSystem.Models;
using InternalTicketingSystem.Repositories;
using InternalTicketingSystem.Exceptions;
using Microsoft.EntityFrameworkCore;
using System.Net.Sockets;
using InternalTicketingSystem.DTOs.Ticket;

namespace InternalTicketingSystem.Services
{
    public class TicketService:ITicketService
    {
        private readonly IGenericRepository<Ticket> _genericRepository;
        private readonly IMapper _mappers;
        private readonly IUserService _userService;
        private ILogger<TicketService> _logger;
        private readonly ITeamService _teamService;

        public TicketService(IGenericRepository<Ticket> repository,  IMapper mappers, IUserService userService,ITeamService teamService, ILogger<TicketService> logger)  
        {
            _genericRepository = repository;
            _mappers = mappers;
            _userService = userService;
            _logger = logger;
            _teamService = teamService;
        }

        public TicketCreateResponseDTO AddTicket(TicketDTO ticketDto)
        {
            var assigne = _userService.GetUserByName(ticketDto.Assignee);
            var creator=_userService.GetUserByName(ticketDto.Creator);
            if (assigne == null || creator == null)
            {
                _logger.LogWarning("Assignee or Creator not found. Assignee: {Assignee}, Creator: {Creator}", ticketDto.Assignee, ticketDto.Creator);
                throw new Exception("Invalid user(s) provided.");
            }

            var team = _teamService.GetAllTeams().FirstOrDefault(t => t.TeamName.ToLower() == ticketDto.TeamName.ToLower());

            if (team == null)
            {
                throw new Exception("Invalid team name provided.");
            }

            bool isDuplicate = _genericRepository.GetAllRecords().Any(t =>
                t.Title == ticketDto.Title &&
                t.Description == ticketDto.Description &&
                t.CreatorId == creator.UserId &&
                t.AssigneeId == assigne.UserId &&
                t.TeamName.Equals(ticketDto.TeamName, StringComparison.OrdinalIgnoreCase) &&
                t.Priority == ticketDto.Priority &&
                t.Category == ticketDto.Category &&
                t.Status == ticketDto.Status
            );

            if (isDuplicate)
            {
                _logger.LogWarning("Duplicate ticket detected for title '{Title}' by creator ID {CreatorId}", ticketDto.Title, creator.UserId);
                throw new Exception("A similar ticket already exists.");
            }


            var ticket_entity = _mappers.Map<Ticket>(ticketDto);
            ticket_entity.CreatorId = creator.UserId;
            ticket_entity.AssigneeId = assigne.UserId;
            _genericRepository.AddRecord(ticket_entity);

            _logger.LogInformation("Ticket created with ID {TicketId}", ticket_entity.TicketId);

            return new TicketCreateResponseDTO
            {
                TicketId = ticket_entity.TicketId,
                Message = "Ticket created successfully"
            };
        }

        public List<TicketDTO> GetTicketsByUserID(int id)
        {
            // Check if user exists
            var user = _userService.GetByUserID(id);
            if (user == null)
            {
                _logger.LogWarning("User with ID {UserId} not found", id);
                throw new EntityNotFoundException($"User with ID {id} not found.");
            }

            // Get tickets where the user is either the creator 
            var tickets = _genericRepository.GetAllRecords()
                .Where(t => t.CreatorId == id).ToList();

            _logger.LogInformation("Found {Count} tickets for UserID {UserId}", tickets.Count, id);
            foreach (var ticket in tickets)
            {
                // Fetch related users
                var assignee = _userService.GetByUserID(ticket.AssigneeId);
                var creator = _userService.GetByUserID(ticket.CreatorId);
            }
            var response = _mappers.Map<List<TicketDTO>>(tickets);
            return response;
        }


        public TicketDTO GetTicketByTicketID(int id)
        {
            var ticket = _genericRepository.GetRecordByID(id);

            if (ticket == null)
            {
                _logger.LogWarning("Ticket with ID {Id} not found", id);
                throw new EntityNotFoundException($"Ticket with ID {id} not found.");
            }

            _logger.LogInformation("Ticket with ID {Id} retrieved successfully", id);

            var Assignee = _userService.GetByUserID(ticket.AssigneeId);
            var Creator = _userService.GetByUserID(ticket.CreatorId);
            
            var response = _mappers.Map<TicketDTO>(ticket);

            response.Creator = Creator.Name;
            response.Assignee = Assignee.Name;
            return response;
        }



        public TicketDTO UpdateTicket(TicketDTO ticket, int id)
        {

            // Check if the ticket exists first
            var existingTicket = _genericRepository.GetRecordByID(id);

            if (existingTicket == null)
            {
                throw new EntityNotFoundException($"Ticket with ID {id} not found.");
            }

            var creatorUser = _userService.GetUserByName(ticket.Creator);
            var assigneeUser = _userService.GetUserByName(ticket.Assignee);

            if (creatorUser == null || assigneeUser == null)
            {
                _logger.LogError("Invalid user(s) provided. Creator: {Creator}, Assignee: {Assignee}", ticket.Creator, ticket.Assignee);
                throw new Exception("Invalid user(s) provided.");
            }


            var req_entity = _mappers.Map<Ticket>(ticket);
            req_entity.CreatorId = creatorUser.UserId;
            req_entity.AssigneeId = assigneeUser.UserId;
            req_entity.TicketId = id; 

            var result = _genericRepository.UpdateRecord(req_entity);
            _logger.LogInformation("Ticket with ID {Id} updated successfully", id);
            return _mappers.Map<TicketDTO>(result);
        }

        public int DeleteTicket(int id)
        {
            var existingTicket = _genericRepository.GetRecordByID(id);
            if (existingTicket == null)
            {
                throw new EntityNotFoundException($"User with ID {id} not found.");
            }
            return _genericRepository.DeleteRecord(id);
        }

        public TicketDashboardDTO GetUserTicketOverview(int userId)
        {
            var tickets = _genericRepository
                .GetAllRecords()
                .Where(t => t.CreatorId == userId)
                .ToList();

            var today = DateTime.Today;

            var overview = new TicketDashboardDTO
            {
                OverdueTasks = tickets.Count(t => t.CreatedDate < today && t.Status != "Closed"),
                TicketsDueToday = tickets.Count(t => t.CreatedDate.Date == today),
                OpenTickets = tickets.Count(t => t.Status == "Open"),
                TicketsOnHold = tickets.Count(t => t.Status == "On Hold"),
                UnassignedTickets = tickets.Count(t => t.AssigneeId == 0),
                AllTickets = tickets.Count(),

                PriorityBreakdown = tickets
                    .Where(t => t.Status != "Closed")
                    .GroupBy(t => t.Priority)
                    .ToDictionary(g => g.Key, g => g.Count()),

                StatusBreakdown = tickets
                    .GroupBy(t => t.Status)
                    .ToDictionary(g => g.Key, g => g.Count()),

                CategoryBreakdown = tickets
                    .Where(t => t.Status == "Open" || t.Status == "Pending")
                    .GroupBy(t => t.Category)
                    .ToDictionary(g => g.Key, g => g.Count())
            };

            return overview;
        }


    }
}
