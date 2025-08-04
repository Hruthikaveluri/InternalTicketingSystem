using InternalTicketingSystem.Models;
using InternalTicketingSystem.DTOs.Team;

public interface ITeamService
{
    List<TeamDTO> GetAllTeams();
    List<User> GetUsersByTeamId(int teamId);
    List<Ticket> GetTicketsByTeamName(string teamName);
    TeamDTO AddTeam(CreateTeamDTO dto);
}
