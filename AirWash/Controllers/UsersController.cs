using AirWash.DTOs;
using AirWash.Models.Requests;
using AirWash.Services;
using AirWash.Services.Implmentation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AirWash.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {

        private readonly IUsers _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUsers userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }
        // GET: api/<UsersController>
        [HttpGet("get-all-users")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                
                var users = await _userService.GetAllUsersAsync();
                if (users == null || !users.Any())
                {
                    _logger.LogInformation("No users found.");
                    return NotFound("No users found.");
                }
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while trying to get all users, \nException: {ex.InnerException.Message}");
                return StatusCode(500, "Internal server error");
            }
            
        }

        // GET api/<UsersController>/5
        [HttpGet("get-all-users-by-userid")]
        public async Task<IActionResult> GetAllUsersByUserId([FromQuery]int id)
        {
            try
            {
                var users = await _userService.GetUserByIdAsync(id);

                if(id <= 0)
                {
                    _logger.LogInformation("Invalid user ID provided.");
                    return BadRequest("Invalid user ID provided.");
                }
                if (users == null || !users.isSuccess)
                {
                    _logger.LogInformation("No users found.");
                    return NotFound("No users found.");
                }
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while trying to get all users, \nException: {ex.InnerException.Message}");
                return StatusCode(500, "Internal server error");
            }

        }

        // POST api/<UsersController>
        [HttpPost("create-user")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest createUser)
        {
            try
            {
                var userResponse = await _userService.CreateUserAsync(createUser.User);
                if (userResponse == null || !userResponse.isSuccess)
                {
                    _logger.LogError("User creation failed.");
                    return BadRequest("User creation failed.");
                }
                return Ok(userResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while trying to create user, \nException: {ex.InnerException.Message}");
                return StatusCode(500, "Internal server error");
            }

        }

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<UsersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
