using AuthService.Model;
using AuthService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthServiceFC _authService;
        private readonly ILogger<AuthController> _logger;
        public AuthController(AuthServiceFC authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }
        [AllowAnonymous]
        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] UsersModel user)
        {
            if (user == null || string.IsNullOrEmpty(user.UserName) || string.IsNullOrEmpty(user.Password))
            {
                _logger.LogWarning("Invalid registration attempt with empty user data.");
                return BadRequest("Invalid user data.");
            }
            var checkUserName = await _authService.UserExistsAsync(user.UserName);
            if (checkUserName)
            {
                _logger.LogWarning("User already exists: {UserName}", user.UserName);
                return BadRequest("User already exists.");
            }
            var result = await _authService.RegisterAsync(user);
            if (result)
            {
                _logger.LogInformation("User registered successfully: {UserName}", user.UserName);
                return Ok(result);
            }
            else
            {
                _logger.LogError("Registration failed for user: {UserName}", user.UserName);
                return BadRequest(result);
            }
        }
        [AllowAnonymous]
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Login([FromBody] UsersModel user)
        {
            if (user == null || string.IsNullOrEmpty(user.UserName) || string.IsNullOrEmpty(user.Password))
            {
                _logger.LogWarning("Invalid login attempt with empty user data.");
                return BadRequest("Invalid user data.");
            }
            var result = await _authService.LoginAsync(user);
            if (result != null )
            {
                _logger.LogInformation("User logged in successfully: {UserName}", user.UserName);
                return Ok(result);
            }
            else
            {
                _logger.LogWarning("Login failed for user: {UserName}", user.UserName);
                return BadRequest(result);
            }
        }
    }
}
