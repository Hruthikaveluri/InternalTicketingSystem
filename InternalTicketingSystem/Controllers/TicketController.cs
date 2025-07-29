using Microsoft.AspNetCore.Mvc;
using InternalTicketingSystem.Data;
using InternalTicketingSystem.DTOs;
using InternalTicketingSystem.Services;
using InternalTicketingSystem.Models;
using Microsoft.AspNetCore.Authorization;

namespace InternalTicketingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : Controller
    {
        private readonly ITicketService _ticketService;
        private readonly AppDbContext _appDbContext;

        public TicketController(ITicketService ticketService, AppDbContext appDbContext)
        {
            _ticketService = ticketService;
            _appDbContext = appDbContext;
        }

        [HttpPost]
        public ActionResult<TicketDTO> CreateTicket([FromBody] TicketDTO ticketDTO)
        {
            try
            {
                var result = _ticketService.AddTicket(ticketDTO);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpGet("{id}")]
        public ActionResult<TicketDTO> GetTicketByID(int id)
        {
            var ticket = _ticketService.GetTicketByTicketID(id);
            if (ticket == null)
            {
                return NotFound();
            }
            return Ok(ticket);
        }


        [HttpGet("user/{id}")]
        public ActionResult<List<TicketDTO>> GetAllTickets(int id)
        {
            var tickets = _ticketService.GetTicketByUserID(id);
            if (tickets == null || tickets.Count == 0)
            {
                return NotFound("Tickets of a specific user not Found");
            }

            return Ok(tickets);
        }

        [HttpPut("{id}")]
        public ActionResult<TicketDTO> UpdateTicket([FromBody] TicketDTO ticketDto, int id)
        {
            
            var updatedTicket=_ticketService.UpdateTicket(ticketDto, id);
            return Ok(updatedTicket);
        } 

        [HttpDelete("{id}")]
        public string DeleteTicket(int id)
        {
            _ticketService.DeleteTicket(id);
            return "Ticket Deleted";
        }

    }
}
