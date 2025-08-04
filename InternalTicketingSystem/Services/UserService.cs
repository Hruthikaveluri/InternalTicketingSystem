using AutoMapper;
using InternalTicketingSystem.DTOs.User;
using InternalTicketingSystem.Exceptions;
using InternalTicketingSystem.Models;
using InternalTicketingSystem.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using InternalTicketingSystem.Data;
using InternalTicketingSystem.DTOs;

namespace InternalTicketingSystem.Services
{
    public class UserService : IUserService
    {
        private readonly IConfiguration _configuration;
        private readonly IGenericRepository<User> _userRepository;
        private readonly IMapper _mapper;
        private readonly ITeamService _teamService;
        private readonly AppDbContext _context;
        public UserService(IGenericRepository<User> userRepository, IMapper mapper,IConfiguration configuration, ITeamService teamService, AppDbContext context)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _configuration = configuration;
            _teamService = teamService;
            _context = context;
        }

        public UserDTO AddUser(UserDTO userDto)
        {
            var existing_user=_userRepository.GetAllRecords().FirstOrDefault(u => u.Email.ToLower() == userDto.Email.ToLower());

            if (existing_user != null)
            {
                throw new Exception("User with this email already exists.");
            }

            var existingUserByName = _userRepository.GetAllRecords()
        .FirstOrDefault(u => u.Name.ToLower() == userDto.Name.ToLower());

            if (existingUserByName != null)
            {
                throw new Exception("User with this name already exists.");
            }

            var userEntity = _mapper.Map<User>(userDto);

            //Hashing Password
            var hasher=new PasswordHasher<User>();
            userEntity.Password = hasher.HashPassword(userEntity, userDto.Password);

            var team= _teamService.GetAllTeams().FirstOrDefault(t => t.TeamName.ToLower() == userDto.TeamName.ToLower());

            if (team == null)
            {
                throw new Exception("Team does not exists");
            }

            userEntity.TeamId = team.TeamId;

            var savedEntity = _userRepository.AddRecord(userEntity);
            return _mapper.Map<UserDTO>(savedEntity);
        }

        public UserDTO GetByUserID(int id)
        {
            var userEntity = _userRepository.GetRecordByID(id);
            var result=_mapper.Map<UserDTO>(userEntity);
            return result;
        }

        public AuthResponseDTO LoginUser(UserLoginDTO loginDto)
        {
            var user=_userRepository.GetAllRecords().FirstOrDefault(e=>e.Email.ToLower()==loginDto.Email.ToLower());
            //Console.WriteLine(user.UserId);

            if (user == null)
            {
                throw new Exception("User not Found");
            }

            var hasher = new PasswordHasher<User>();
            var result=hasher.VerifyHashedPassword(user, user.Password, loginDto.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                throw new Exception("Invalid Password");
            }

            //  JWT Token generation
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email)
            }),
                Expires = DateTime.UtcNow.AddHours(2),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            Console.WriteLine(token);
            var jwtToken= tokenHandler.WriteToken(token);

            return new AuthResponseDTO
            {
                Token = jwtToken,
                UserId = user.UserId,
                UserName = user.Name


            };
        }

        public List<UserDTO> GetUsers()
        {
            //var users = _userRepository.GetAllRecords();

            var users = _context.users
                       .Include(u => u.Team)  // ✅ Eager load Team
                       .ToList();

            if (users == null || users.Count == 0)
            {
                throw new EntityNotFoundException("No users found.");
            }

            var result = _mapper.Map<List<UserDTO>>(users);
            return result;
        }


        public User GetUserByName(string name)
        {
            return _userRepository.GetAllRecords()
                                  .FirstOrDefault(u => u.Name == name);
        }

  


    }
}
