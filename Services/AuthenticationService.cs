using AutoMapper;
using FastxWebApi.Exceptions;
using System.Security.Cryptography;
using System.Text;
using FastxWebApi.Interfaces;
using FastxWebApi.Models.DTOs;
using FastxWebApi.Models;

namespace FastxWebApi.Services
{
    public class AuthenticationService : IAuthenticate
    {

        private readonly ITokenService _tokenService;
        public readonly IUserRepository _userRepository;
        public readonly IMapper _mapper;
        public readonly ILogger<AuthenticationService> _logger;
        public AuthenticationService(IUserRepository UserRepository, ITokenService tokenService, IMapper mapper, ILogger<AuthenticationService> logger)
        {
            _userRepository = UserRepository;
            _tokenService = tokenService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<LoginResponseDTO> Login(LoginRequestDTO loginRequest)
        {
            _logger.LogInformation("Attempting to log in user with email:{Email}", loginRequest.Email);
            var dbUser = await _userRepository.GetUserByEmail(loginRequest.Email);
            if (dbUser == null)
            {
                _logger.LogWarning("Login failer,User with email{email} not found");
                throw new NoSuchEntityException();
            }

            using var hmac = new HMACSHA256(dbUser.HashKey);
            var ComputedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(loginRequest.Password));
            for (int i = 0; i < ComputedHash.Length; i++)
            {
                if (ComputedHash[i] != dbUser.Password[i])
                {
                    _logger.LogWarning("Login failed,Incorrect passsword for user {Email}.", loginRequest.Email);
                    throw new NoSuchEntityException();
                }

            }
            _logger.LogInformation("Login Successful for user {Email}", loginRequest.Email);
            var token = await _tokenService.GenerateToken(new TokenUser
            {
                Username = dbUser.Name,
                Role = dbUser.Role.RoleName,



            });
            return new LoginResponseDTO
            {
                Email = dbUser.Email,
                Name = dbUser.Name,
                UserId = dbUser.UserId,
                Role = dbUser.Role.RoleName,
                RoleId = dbUser.RoleId,
                Token = token

            };
        }

        public async Task<RegisterUserResponseDTO> RegisterUser(RegisterUserRequestDTO requestDTO)
        {
            try
            {
                _logger.LogInformation("Attempting to register new user with email{Email}", requestDTO.Email);
                var existingUser = await _userRepository.GetUserByEmail(requestDTO.Email);

                if (existingUser != null)
                {
                    _logger.LogInformation("Registration failed,User with email{Email} already exists", requestDTO.Email);
                    throw new Exception("User with this email already present");
                }

                var newUser = _mapper.Map<User>(requestDTO);
                using var hmac = new HMACSHA256();
                newUser.HashKey = hmac.Key;
                newUser.Password = hmac.ComputeHash(Encoding.UTF8.GetBytes(requestDTO.Password));
                var addedUser = await _userRepository.Add(newUser);
                if (addedUser == null)
                {
                    _logger.LogError("user registration failed");
                    throw new Exception("USer registration failed");
                }
                _logger.LogInformation("User {UserId} registered Successfully", addedUser.UserId);
                return _mapper.Map<RegisterUserResponseDTO>(addedUser);

            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occured during registration");
                throw;
                    //new Exception("Unable to add user");

            }

        }
    }
}
