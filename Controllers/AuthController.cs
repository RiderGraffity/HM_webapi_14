using Microsoft.AspNetCore.Mvc;
using HM_webapi_7.ServicesInterfaces.Auth;
using HM_webapi_7.ModelDto;
namespace HM_webapi_7.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthServis _authServis;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthServis authServis, ILogger<AuthController> logger)
        {
            _authServis = authServis;
            _logger = logger;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequestDto request)
        {
            var result = _authServis.Register(request);
            if (result == null)
            {
                _logger.LogWarning("Failed to register user: {Username}", request.Username);
                return Conflict(new
                {
                    Status = 409,
                    message = "User with this username already exists"
                });
            }

            _logger.LogInformation("User registered successfully: {Username}", request.Username);
            return Ok(new
            {
                Status = 200,
                message = "User registered successfully",
                user = result.User,
                token = result.Token
            });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequestDto request)
        {
            var result = _authServis.Login(request);
            if (result == null)
            {
                _logger.LogWarning("Login failed for user: {Username}", request.Username);
                return Unauthorized(new
                {
                    Status = 401,
                    message = "Invalid username or password"
                });
            }

            _logger.LogInformation("User logged in successfully: {Username}", request.Username);
            return Ok(new
            {
                Status = 200,
                message = "Login successful",
                user = result.User,
                token = result.Token
            });
        }
    }
}
