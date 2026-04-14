using AssessmentProductAPI.Services;
using AssessmentProductAPI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssessmentProductAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly TokenService _tokenService;
        private readonly IUserService _userService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            TokenService tokenService,
            IUserService userService,
            ILogger<AuthController> logger)
        {
            _tokenService = tokenService;
            _userService = userService;
            _logger = logger;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            _logger.LogInformation("Login attempt for username: {Username}", request.Username);

            var user = _userService.ValidateUser(request.Username, request.Password);

            if (user == null)
            {
                _logger.LogWarning("Login failed for username: {Username}", request.Username);

                return Unauthorized(new
                {
                    message = "Invalid username or password"
                });
            }

            var token = _tokenService.CreateToken(user);

            _logger.LogInformation("Login successful for username: {Username}", request.Username);

            return Ok(new
            {
                token
            });
        }
    }
}
