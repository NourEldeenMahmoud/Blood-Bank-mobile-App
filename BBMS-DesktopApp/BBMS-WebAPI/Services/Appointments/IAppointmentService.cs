using BBMS_WebAPI.Contracts.Appointments;

namespace BBMS_WebAPI.Services.Appointments;

public interface IAppointmentService
{
    (object Response, int StatusCode) GetAppointments(int mobileUserID);

    (object Response, int StatusCode) BookAppointment(BookAppointmentRequest request);

    (object Response, int StatusCode) CancelAppointment(int appointmentID);

    (object Response, int StatusCode) RescheduleAppointment(int appointmentID, RescheduleRequest request);
}

