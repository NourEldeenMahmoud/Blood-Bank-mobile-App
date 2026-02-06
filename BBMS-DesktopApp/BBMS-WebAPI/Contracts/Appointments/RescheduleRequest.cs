namespace BBMS_WebAPI.Contracts.Appointments;

public class RescheduleRequest
{
    public string AppointmentDate { get; set; } = "";
    public string AppointmentTime { get; set; } = "";
}

