using FastxWebApi.Exceptions;
using FastxWebApi.Interfaces;
using FastxWebApi.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace FastxWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("DefaultCORS")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpPost("register")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> RegisterUser(RegisterUserRequestDTO dto)
        {
            try
            {
                var result = await _userService.RegisterUser(dto);
                return Ok(new { message = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during user registration.");
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("update")]
        [Authorize (Roles ="User,Admin,Bus Operator")]
        public async Task<IActionResult> UpdateUserProfile(UpdateUserDTO dto)
        {
            try
            {
                var result = await _userService.UpdateUserProfile(dto);
                return Ok(new { message = result });
            }
            catch (NoSuchEntityException ex)
            {
                _logger.LogWarning(ex, "User not found for update.");
                return NotFound(new { message = "User not found." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during user profile update.");
                return StatusCode(500, new { message = "An error occurred while updating the profile." });
            }
        }

        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var result = await _userService.DeleteUser(id);
                return Ok(new { message = result });
            }
            catch (NoSuchEntityException ex)
            {
                _logger.LogWarning(ex, "User not found for deletion.");
                return NotFound(new { message = "User not found." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during user deletion.");
                return StatusCode(500, new { message = "An error occurred while deleting the user." });
            }
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User,Bus Operator")]
        public async Task<ActionResult<UserDTO>> GetUserById(int id)
        {
            try
            {
                var user = await _userService.GetUserById(id);
                return Ok(user);
            }
            catch (NoSuchEntityException ex)
            {
                _logger.LogWarning(ex, "User with ID {UserId} not found.", id);
                return NotFound(new { message = "User not found." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching user by ID: {UserId}", id);
                return StatusCode(500, new { message = "An error occurred while fetching the user." });
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PaginatedResponeDto<UserDTO>>> GetAllUsers([FromQuery] PaginationRequestDto paginationRequest)
        {
            try
            {
                var users = await _userService.GetAllUsers(paginationRequest);
                return Ok(users);
            }
            catch (NoEntriessInCollectionException ex)
            {
                _logger.LogWarning(ex, "No users found in the collection.");
                return NotFound(new { message = "No users found." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting all users.");
                return StatusCode(500, new { message = "An error occurred while fetching users." });
            }
        }
    }
}