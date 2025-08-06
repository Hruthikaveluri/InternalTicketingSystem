using InternalTicketingSystem.Data;
using InternalTicketingSystem.DTOs;
using InternalTicketingSystem.DTOs.Ticket;
using InternalTicketingSystem.Exceptions;
using InternalTicketingSystem.Models;
using InternalTicketingSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace InternalTicketingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : Controller
    {
        private readonly ITicketService _ticketService;
        private ILogger<TicketController> _logger;

        public TicketController(ITicketService ticketService, ILogger<TicketController> logger)
        {
            _ticketService = ticketService;
            _logger = logger;
        }

        [HttpPost]
        public ActionResult<TicketCreateResponseDTO> CreateTicket([FromBody] TicketDTO ticketDTO)
        {
            try
            {
                var result = _ticketService.AddTicket(ticketDTO);
                _logger.LogInformation("Ticket Added Successfully: {result}", JsonSerializer.Serialize(result));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public ActionResult<TicketDTO> GetTicketByID(int id)
        {
            var ticket = _ticketService.GetTicketByTicketID(id);

            if (ticket == null)
            {
                _logger.LogWarning("Ticket not found with ID: {id}", id);
                return NotFound(new { Message = $"Ticket with ID {id} not found." });
            }

            _logger.LogInformation("Ticket found with ID: {id}", id);
            return Ok(ticket);
        }



        [HttpGet("user/{id}")]
        public ActionResult<List<TicketDTO>> GetAllTickets(int id)
        {
            try
            {
                var tickets = _ticketService.GetTicketsByUserID(id);
                _logger.LogInformation("Found {count} tickets for UserID: {id}", tickets.Count, id);
                return Ok(tickets);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning("User not found: {id}", id);
                return NotFound(new ErrorResponseDTO { Message = ex.Message });
            }

        }


        [HttpPut("{id}")]
        public ActionResult<TicketDTO> UpdateTicket([FromBody] TicketDTO ticketDto, int id)
        {
            var updatedTicket = _ticketService.UpdateTicket(ticketDto, id);
            _logger.LogInformation("Ticket with ID {id} updated successfully", id);
            return Ok(updatedTicket);

        } 

        [HttpDelete("{id}")]
        public ActionResult DeleteTicketById(int id)
        {
                _ticketService.DeleteTicket(id);
                _logger.LogInformation("Ticket with ID {Id} deleted", id);
                return Ok("Ticket Deleted");
        }

        [HttpGet("Overview/User/{Id}")]
        public ActionResult<TicketDashboardDTO> GetTicketOverview([FromRoute(Name = "Id")] int userId)
        {
            try
            {
                var result = _ticketService.GetUserTicketOverview(userId);
                return Ok(result);
            }
            catch (EntityNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }


    }
}
