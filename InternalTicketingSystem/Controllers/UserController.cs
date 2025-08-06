using Microsoft.AspNetCore.Mvc;
using InternalTicketingSystem.Data;
using InternalTicketingSystem.Services;
using InternalTicketingSystem.DTOs.User;

namespace InternalTicketingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;
        public UserController(IUserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpPost("register")]
        public ActionResult<UserDTO> createUser(UserDTO userDTO)
        {
                var user = _userService.AddUser(userDTO);
                _logger.LogInformation("User registered successfully}");
                return Ok(user);
           
        }

        [HttpPost("login")]
        public IActionResult LoginUser (UserLoginDTO userLoginDTO)
        {
            
                var authResponse = _userService.LoginUser(userLoginDTO);
                _logger.LogInformation("Login successful for user: {UserName}", authResponse.UserName);
                return Ok(authResponse);
        }

        [HttpGet]
        public ActionResult<List<UserDTO>> GetAllUsers()
        {
                var users = _userService.GetUsers();
                _logger.LogInformation("Total users fetched: {Count}", users.Count);
                return Ok(users);
           
        }
    }
}
