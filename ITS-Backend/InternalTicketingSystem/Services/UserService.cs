using AutoMapper;
using InternalTicketingSystem.DTOs;
using InternalTicketingSystem.Models;
using InternalTicketingSystem.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Configuration;
using System.Text;

namespace InternalTicketingSystem.Services
{
    public class UserService : IUserService
    {
        private readonly IConfiguration _configuration;
        private readonly IGenericRepository<User> _userRepository;
        private readonly IMapper _mapper;

        public UserService(IGenericRepository<User> userRepository, IMapper mapper,IConfiguration configuration)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _configuration = configuration;
        }

        public UserDTO AddUser(UserDTO userDto)
        {
            var existing_user=_userRepository.GetAllRecords().FirstOrDefault(u => u.Email.ToLower() == userDto.Email.ToLower());

            if (existing_user != null)
            {
                throw new Exception("User with this email already exists.");
            }
            var userEntity = _mapper.Map<User>(userDto);

            //Hashing Password
            var hasher=new PasswordHasher<User>();
            userEntity.Password = hasher.HashPassword(userEntity, userDto.Password);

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
            var users = _userRepository.GetAllRecords();
            var result =_mapper.Map<List<UserDTO>>(users);
            return result;

        }

        public User GetUserByName(string name)
        {
            return _userRepository.GetAllRecords()
                                  .FirstOrDefault(u => u.Name == name);
        }


    }
}
