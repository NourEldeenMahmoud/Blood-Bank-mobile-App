using Microsoft.AspNetCore.Mvc;
using BBMS_WebAPI.Services.Notifications;

namespace BBMS_WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationsController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet("{mobileUserID}")]
        public IActionResult GetNotifications(int mobileUserID)
        {
            var (response, statusCode) = _notificationService.GetNotifications(mobileUserID);
            return StatusCode(statusCode, response);
        }

        [HttpPost("read/{notificationID}")]
        public IActionResult MarkAsRead(int notificationID)
        {
            var (response, statusCode) = _notificationService.MarkAsRead(notificationID);
            return StatusCode(statusCode, response);
        }

        [HttpPost("clear/{mobileUserID}")]
        public IActionResult ClearAllNotifications(int mobileUserID)
        {
            var (response, statusCode) = _notificationService.ClearAllNotifications(mobileUserID);
            return StatusCode(statusCode, response);
        }
    }
}
