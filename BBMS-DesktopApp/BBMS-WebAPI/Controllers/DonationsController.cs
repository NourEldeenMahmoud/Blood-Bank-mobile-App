using Microsoft.AspNetCore.Mvc;
using BBMS_WebAPI.Services.Donations;

namespace BBMS_WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DonationsController : ControllerBase
    {
        private readonly IDonationService _donationService;

        public DonationsController(IDonationService donationService)
        {
            _donationService = donationService;
        }

        [HttpGet("history/{mobileUserID}")]
        public IActionResult GetDonationHistory(int mobileUserID)
        {
            var (response, statusCode) = _donationService.GetDonationHistory(mobileUserID);
            return StatusCode(statusCode, response);
        }

        [HttpGet("stats/{mobileUserID}")]
        public IActionResult GetDonationStats(int mobileUserID)
        {
            var (response, statusCode) = _donationService.GetDonationStats(mobileUserID);
            return StatusCode(statusCode, response);
        }
    }
}
