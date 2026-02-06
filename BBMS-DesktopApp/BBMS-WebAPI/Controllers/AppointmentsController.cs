using Microsoft.AspNetCore.Mvc;
using BBMS_WebAPI.Contracts.Appointments;
using BBMS_WebAPI.Services.Appointments;

namespace BBMS_WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        /// <summary>
        /// Get all donation appointments for a mobile user
        /// Note: Mobile users are Donors, not Patients
        /// </summary>
        [HttpGet("user/{mobileUserID}")]
        public IActionResult GetAppointments(int mobileUserID)
        {
            var (response, statusCode) = _appointmentService.GetAppointments(mobileUserID);
            return StatusCode(statusCode, response);
        }

        /// <summary>
        /// Book a donation appointment (NOT a transfusion appointment)
        /// Mobile users are Donors, not Patients
        /// </summary>
        [HttpPost("book")]
        public IActionResult BookAppointment([FromBody] BookAppointmentRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return BadRequest(new { success = false, message = "Validation failed", errors });
            }

            var (response, statusCode) = _appointmentService.BookAppointment(request);
            return StatusCode(statusCode, response);
        }

        /// <summary>
        /// Cancel a donation appointment
        /// </summary>
        [HttpPost("cancel/{appointmentID}")]
        public IActionResult CancelAppointment(int appointmentID)
        {
            var (response, statusCode) = _appointmentService.CancelAppointment(appointmentID);
            return StatusCode(statusCode, response);
        }

        /// <summary>
        /// Reschedule a donation appointment
        /// </summary>
        [HttpPost("reschedule/{appointmentID}")]
        public IActionResult RescheduleAppointment(int appointmentID, [FromBody] RescheduleRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return BadRequest(new { success = false, message = "Validation failed", errors });
            }

            var (response, statusCode) = _appointmentService.RescheduleAppointment(appointmentID, request);
            return StatusCode(statusCode, response);
        }
    }
}
