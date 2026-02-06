using System.ComponentModel.DataAnnotations;

namespace BBMS_WebAPI.Contracts.Appointments;

public class BookAppointmentRequest
{
    [Required(ErrorMessage = "Mobile user ID is required")]
    public int MobileUserID { get; set; }

    [Required(ErrorMessage = "Quantity requested is required")]
    [Range(1, 1000, ErrorMessage = "Quantity must be between 1 and 1000")]
    public int QuantityRequested { get; set; }

    public string? AppointmentDate { get; set; }

    public string? AppointmentTime { get; set; }

    public string? Location { get; set; }

    public string? Source { get; set; }
}

