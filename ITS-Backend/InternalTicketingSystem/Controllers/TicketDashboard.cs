using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using InternalTicketingSystem.Data;

namespace InternalTicketingSystem.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TicketDashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TicketDashboardController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStats()
        {
            string? userIdString = User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value;

            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
            {
                return Unauthorized("User ID not found in token.");
            }

            var tickets = await _context.ticket
                .Where(t => t.CreatorId == userId)
                .ToListAsync();

            var dashboard = new
            {
                OpenTickets = tickets.Count(t => t.Status == "Open"),
                TicketsOnHold = tickets.Count(t => t.Status == "On Hold"),
                UnassignedTickets = tickets.Count(t => t.AssigneeId == null),
                AllTickets = tickets.Count
            };

            return Ok(dashboard);
        }
    }
}
