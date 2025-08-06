using InternalTicketingSystem.Data;
using InternalTicketingSystem.DTOs.Team;
using InternalTicketingSystem.DTOs.User;
using InternalTicketingSystem.Models;
using InternalTicketingSystem.Repositories;

namespace InternalTicketingSystem.Services
{
    public class TeamService : ITeamService
    {
        private readonly IGenericRepository<Teams> _teamRepo;
        private readonly AppDbContext _context;
        

        public TeamService(IGenericRepository<Teams> teamRepo, AppDbContext context)
        {
            _teamRepo = teamRepo;
            _context = context;
        }

        public List<TeamDTO> GetAllTeams()
        {
            return _teamRepo.GetAllRecords()
                .Select(t => new TeamDTO
                {
                    TeamId = t.TeamId,
                    TeamName = t.TeamName
                }).ToList();
        }

        public TeamDTO AddTeam(CreateTeamDTO dto)
        {
            var newTeam = new Teams { TeamName = dto.TeamName };
            var added = _teamRepo.AddRecord(newTeam);
            return new TeamDTO { TeamId = added.TeamId, TeamName = added.TeamName };
        }

        public List<User> GetUsersByTeamId(int teamId)
        {
            return _context.users.Where(u => u.TeamId == teamId).ToList();

            //var users = _userRepository.GetUsersByTeamId(teamId);

            
            //var userDTOs = _mapper.Map<List<UserDTO>>(users ?? new List<User>());
            //return userDTOs;
        }

        public List<Ticket> GetTicketsByTeamName(string teamName)
        {
            return _context.ticket.Where(t => t.TeamName == teamName).ToList();
        }
    }

}
