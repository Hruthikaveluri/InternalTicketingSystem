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
        private readonly ILogger<UserController> _logger;
        public UserController(IUserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpPost("register")]
        public ActionResult<UserDTO> createUser(UserDTO userDTO)
        {
            _logger.LogInformation("Registering new user: {UserName}", userDTO.Name);

            try
            {
                var user = _userService.AddUser(userDTO);
                _logger.LogInformation("User registered successfully}");
                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while registering user: {UserName}", userDTO.Name);
                return BadRequest("User with this Email Already exists");
            }
        }

        [HttpPost("login")]
        public IActionResult Login (UserLoginDTO userLoginDTO)
        {
            try
            {
                var authResponse = _userService.LoginUser(userLoginDTO);

                if (authResponse == null)
                {
                    _logger.LogWarning("Login failed for user}");
                    return Unauthorized("Invalid username or password");
                }

                _logger.LogInformation("Login successful for user: {UserName}", authResponse.UserName);
                return Ok(authResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login error for user");
                return StatusCode(500, "Internal server error");
            }

        }

        [HttpGet]
        public ActionResult<List<UserDTO>> GetAll()
        {
            _logger.LogInformation("Retrieving all users");

            try
            {
                var users = _userService.GetUsers();
                _logger.LogInformation("Total users fetched: {Count}", users.Count);
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving users");
                return StatusCode(500, "Failed to retrieve users");
            }
        }
    }
}
