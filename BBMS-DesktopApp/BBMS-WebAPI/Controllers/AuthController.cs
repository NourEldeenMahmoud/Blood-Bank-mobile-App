using Microsoft.AspNetCore.Mvc;
using BBMS_WebAPI.Contracts.Auth;
using BBMS_WebAPI.Services.Auth;

namespace BBMS_WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var (response, statusCode) = _authService.Login(request);
            return StatusCode(statusCode, response);
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return BadRequest(new { success = false, message = "Validation failed", errors });
            }

            var (response, statusCode) = _authService.Register(request);
            return StatusCode(statusCode, response);
        }
    }
}

