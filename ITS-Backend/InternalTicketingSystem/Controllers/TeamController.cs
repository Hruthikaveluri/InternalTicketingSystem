using InternalTicketingSystem.DTOs;
using InternalTicketingSystem.Repositories;
using InternalTicketingSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace InternalTicketingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamController : ControllerBase
    {
        private readonly ITeamService _teamService;

        public TeamController(ITeamService teamService)
        {
            _teamService = teamService;
        }

        [HttpGet]
        public IActionResult GetAllTeams()
        {
            return Ok(_teamService.GetAllTeams());
        }

        [HttpPost]
        public IActionResult CreateTeam([FromBody] CreateTeamDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            return Ok(_teamService.AddTeam(dto));
        }

        [HttpGet("team/{teamId}")]
        public IActionResult GetUsersByTeam(int teamId)
        {
            var users = _teamService.GetUsersByTeamId(teamId);
            if (users == null || users.Count == 0) return NotFound("No users found for this team.");
            return Ok(users);
        }

        [HttpGet("tickets/{teamName}")]
        public IActionResult GetTicketsByTeam(string teamName)
        {
            var tickets = _teamService.GetTicketsByTeamName(teamName);
            if (tickets == null || tickets.Count == 0) return NotFound("No tickets found for this team.");
            return Ok(tickets);
        }
    }

}
