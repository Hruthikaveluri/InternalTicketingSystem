using InternalTicketingSystem.DTOs.User;
using InternalTicketingSystem.Models;
namespace InternalTicketingSystem.Services
{
    public interface IUserService
    {
        public UserDTO AddUser(UserDTO user);

        public UserDTO GetByUserID(int ID);

        public AuthResponseDTO LoginUser(UserLoginDTO loginDTO);

        //public UserDTO UpdateUser(UserDTO user);

        public List<UserDTO> GetUsers();

        public User GetUserByName(string username);
    }
}
