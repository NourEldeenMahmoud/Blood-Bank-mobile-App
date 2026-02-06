using Microsoft.AspNetCore.Mvc;
using BBMS_WebAPI.Contracts.Profile;
using BBMS_WebAPI.Services.Profile;

namespace BBMS_WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService _profileService;

        public ProfileController(IProfileService profileService)
        {
            _profileService = profileService;
        }

        [HttpGet("{mobileUserID}")]
        public IActionResult GetProfile(int mobileUserID)
        {
            var (response, statusCode) = _profileService.GetProfile(mobileUserID);
            return StatusCode(statusCode, response);
        }

        [HttpPost("update/{mobileUserID}")]
        public IActionResult UpdateProfile(int mobileUserID, [FromBody] UpdateProfileRequest request)
        {
            var (response, statusCode) = _profileService.UpdateProfile(mobileUserID, request);
            return StatusCode(statusCode, response);
        }
    }
}
