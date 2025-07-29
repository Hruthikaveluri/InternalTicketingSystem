using Microsoft.AspNetCore.Mvc;
using InternalTicketingSystem.Data;
using InternalTicketingSystem.Services;
using InternalTicketingSystem.DTOs;

namespace InternalTicketingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public ActionResult<UserDTO> createUser(UserDTO userDTO)
        {
            var user=_userService.AddUser(userDTO);
            return Ok(user);
        }

        [HttpPost("login")]
        public IActionResult Login (UserLoginDTO userLoginDTO)
        {
            var authResponse = _userService.LoginUser(userLoginDTO);
            Console.WriteLine(authResponse.UserName);
            return Ok(authResponse);
            
        }

        [HttpGet]
        public ActionResult<List<UserDTO>> GetAll()
        {
            var users=_userService.GetUsers();
            return Ok(users);
        }
    }
}
