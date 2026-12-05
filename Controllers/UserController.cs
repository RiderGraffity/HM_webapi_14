using System.Security.Claims;
using HM_webapi_7.ModelDto;
using HM_webapi_7.ServicesInterfaces.Db;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HM_webapi_7.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        private readonly IDbServis _dbServis;
        private readonly ILogger<UserController> _logger;

        public UserController(IDbServis dbServis, ILogger<UserController> logger)
        {
            _dbServis = dbServis;
            _logger = logger;
        }

        [Authorize]
        [HttpPost("fill-profile")]
        public IActionResult FillProfile([FromBody] FillProfileDto profile)
        {
            var userIdFromToken = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdFromToken, out var userId))
            {
                return Unauthorized(new
                {
                    Status = 401,
                    message = "Invalid token"
                });
            }

            if (_dbServis.FillUserProfile(userId, profile))
            {
                _logger.LogInformation("Profile filled for user {UserId}", userId);
                return Ok(new
                {
                    Status = 200,
                    message = "Profile updated successfully"
                });
            }

            return NotFound(new
            {
                Status = 404,
                message = "User not found"
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("delete-user/{userId}")]
        public IActionResult DeleteUser(Guid userId)
        {
            if (userId == Guid.Empty)
            {
                return BadRequest(new
                {
                    Status = 400,
                    message = "User id must be a non-empty GUID"
                });
            }

            if (_dbServis.DeleteUser(userId))
            {
                _logger.LogInformation("User {UserId} deleted by admin", userId);
                return Ok(new
                {
                    Status = 200,
                    message = "User deleted successfully"
                });
            }

            return NotFound(new
            {
                Status = 404,
                message = "User not found"
            });
        }
    }
}
