using AuthService.Model;
using AuthService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GoogleController : ControllerBase
    {
        private readonly GoogleService _googleService;
        private readonly ILogger<GoogleController> _logger;
        private readonly GoogleModel _googleConfig;
        public GoogleController(GoogleService googleService, ILogger<GoogleController> logger, GoogleModel googleConfig)
        {
            _googleService = googleService;
            _logger = logger;
            _googleConfig = googleConfig;
        }
        [AllowAnonymous]
        [HttpGet("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GoogleLogin()
        {
            var redirectUrl = $"https://accounts.google.com/o/oauth2/v2/auth?client_id={_googleConfig.ClientId}&redirect_uri={_googleConfig.RedirectUri}&response_type=code&scope=email%20profile&access_type=offline";
            Console.WriteLine(redirectUrl);
            return Redirect(redirectUrl);
        }
        [AllowAnonymous]
        [HttpGet("callback")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetCallback([FromQuery] string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                _logger.LogWarning("Google callback received without code.");
                return BadRequest("Invalid callback request.");
            }
            try
            {
                var result = await _googleService.GoogleCallBack(code);
                if (result == null)
                {
                    _logger.LogError("Failed to retrieve user information from Google.");
                    return BadRequest("Failed to retrieve user information.");
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during Google callback processing.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing the request.");
            }
        }
    }
}
