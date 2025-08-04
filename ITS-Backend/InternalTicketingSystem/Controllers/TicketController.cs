using Microsoft.AspNetCore.Mvc;
using InternalTicketingSystem.Data;
using InternalTicketingSystem.DTOs;
using InternalTicketingSystem.Services;
using InternalTicketingSystem.Models;
using Microsoft.AspNetCore.Authorization;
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
                _logger.LogError(ex.Message, ex);
                return BadRequest(ex.Message);
            }

        }

        [HttpGet("{id}")]
        public ActionResult<TicketDTO> GetTicketByID(int id)
        {
            try
            {
                var ticket = _ticketService.GetTicketByTicketID(id);
                _logger.LogInformation("Ticket found with ID: {id}", id);
                return Ok(ticket);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Ticket with ID {id} not found", id);
                return NotFound(new { Message = ex.Message });
            }
        }


        [HttpGet("user/{id}")]
        public ActionResult<List<TicketDTO>> GetAllTickets(int id)
        {
            _logger.LogDebug("GetTicketByID called for ID: {id}", id);

            try
            {
                var tickets = _ticketService.GetTicketsByUserID(id);
                _logger.LogInformation("Found {count} tickets for UserID: {id}", tickets.Count, id);
                return Ok(tickets);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "No tickets found for UserID {id}", id);
                return NotFound(new { Message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public ActionResult<TicketDTO> UpdateTicket([FromBody] TicketDTO ticketDto, int id)
        {
            
            try
            {
                var updatedTicket = _ticketService.UpdateTicket(ticketDto, id);
                _logger.LogInformation("Ticket with ID {id} updated successfully", id);
                return Ok(updatedTicket);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Update failed, ticket with ID {id} not found", id);
                return NotFound(new { Message = ex.Message });
            }
        } 

        [HttpDelete("{id}")]
        public ActionResult DeleteTicketById(int id)
        {
            _logger.LogDebug("DeleteTicketById called for ID: {id}", id);
            try
            {
                _ticketService.DeleteTicket(id);
                _logger.LogInformation("Ticket with ID {Id} deleted", id);
                return Ok("Ticket Deleted");
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Delete failed, ticket with ID {id} not found", id);
                return NotFound(new { Message = ex.Message });
            }
        }

    }
}
