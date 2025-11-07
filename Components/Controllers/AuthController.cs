using Microsoft.AspNetCore.Mvc;
using BlazorApp3.Models;
using BlazorApp3.Services;

namespace BlazorApp3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;

        public AuthController(UserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            var success = await _userService.RegisterUserAsync(user);
            if (!success)
                return Conflict("User already exists");

            return Ok("User registered successfully");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User loginUser)
        {
            var isValid = await _userService.ValidateUserAsync(loginUser.Username, loginUser.Password);
            if (isValid)
                return Ok("Login successful!");

            return BadRequest("Invalid username or password.");
        }
    }
}
