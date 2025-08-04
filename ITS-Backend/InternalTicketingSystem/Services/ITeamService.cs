using InternalTicketingSystem.Models;
using InternalTicketingSystem.DTOs;

public interface ITeamService
{
    List<TeamDTO> GetAllTeams();
    List<User> GetUsersByTeamId(int teamId);
    List<Ticket> GetTicketsByTeamName(string teamName);
    TeamDTO AddTeam(CreateTeamDTO dto);
}
