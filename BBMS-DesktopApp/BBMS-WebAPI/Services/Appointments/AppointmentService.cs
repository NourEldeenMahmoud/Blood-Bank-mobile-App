using System;
using System.Data;
using System.Data.SqlClient;
using BBMS_Business;
using BBMS_Data;
using BBMS_WebAPI.Contracts.Appointments;

namespace BBMS_WebAPI.Services.Appointments;

public sealed class AppointmentService : IAppointmentService
{
    public (object Response, int StatusCode) GetAppointments(int mobileUserID)
    {
        try
        {
            var mobileUser = clsMobileUser.Find(mobileUserID);
            if (mobileUser == null)
            {
                return (new { message = "User not found" }, 404);
            }

            var donor = clsDonor.FindByPersonID(mobileUser.PersonID);
            if (donor == null)
            {
                return (new
                {
                    appointments = new List<object>(),
                    debug = new
                    {
                        mobileUserID,
                        personID = mobileUser.PersonID,
                        donorID = "not found",
                        message = "Donor record not found for this user. User needs to book an appointment first."
                    }
                }, 200);
            }

            var donorAppointments = clsDonationAppointment.GetDonationAppointmentsByDonorID(donor.DonorID);
            var appointments = new List<object>();

            foreach (DataRow row in donorAppointments.Rows)
            {
                try
                {
                    int appointmentID = (int)row["DonationAppointmentID"];
                    var appointment = clsDonationAppointment.Find(appointmentID);
                    if (appointment != null)
                    {
                        string donorName = appointment.DonorData?.PersonData?.FullName() ?? "";

                        appointments.Add(new
                        {
                            transfusionID = appointment.DonationAppointmentID,
                            donationAppointmentID = appointment.DonationAppointmentID,
                            appointmentDate = appointment.AppointmentDate.ToString("yyyy-MM-dd"),
                            appointmentTime = appointment.AppointmentTime ?? "",
                            location = appointment.Location ?? "",
                            statusText = appointment.Status ?? "Pending",
                            status = appointment.Status ?? "Pending",
                            quantityRequested = 450,
                            patientName = donorName,
                            donorName = donorName,
                            transfusionRequestDate = appointment.CreatedDate.ToString("yyyy-MM-dd"),
                            createdDate = appointment.CreatedDate.ToString("yyyy-MM-dd")
                        });
                    }
                }
                catch (Exception)
                {
                    // ignore row-level errors
                }
            }

            return (new
            {
                appointments,
                debug = new
                {
                    mobileUserID,
                    personID = mobileUser.PersonID,
                    donorID = donor.DonorID,
                    appointmentsCount = appointments.Count
                }
            }, 200);
        }
        catch (Exception ex)
        {
            return (new { message = ex.Message, stackTrace = ex.StackTrace }, 500);
        }
    }

    public (object Response, int StatusCode) BookAppointment(BookAppointmentRequest request)
    {
        try
        {
            var mobileUser = clsMobileUser.Find(request.MobileUserID);
            if (mobileUser == null)
            {
                return (new { success = false, message = "User not found" }, 404);
            }

            var donor = clsDonor.FindByPersonID(mobileUser.PersonID);
            if (donor == null)
            {
                var person = clsPerson.Find(mobileUser.PersonID);
                if (person == null)
                {
                    return (new { success = false, message = "Person record not found for this user" }, 200);
                }

                if (clsDonor.IsDonorExistByPersonID(mobileUser.PersonID))
                {
                    donor = clsDonor.FindByPersonID(mobileUser.PersonID);
                }

                if (donor == null)
                {
                    donor = new clsDonor
                    {
                        PersonID = mobileUser.PersonID,
                        Height = 0,
                        Weight = 0,
                        LastDonationDate = null,
                        MedicalRecord = "",
                        CanDonate = true,
                        Mode = clsDonor.enMode.AddNew
                    };

                    bool donorSaveResult = donor.Save();
                    donor = clsDonor.FindByPersonID(mobileUser.PersonID);

                    if (donor == null)
                    {
                        return (new
                        {
                            success = false,
                            message = $"Failed to create donor record for PersonID {mobileUser.PersonID} (MobileUserID: {request.MobileUserID}). " +
                                      $"Save() returned: {donorSaveResult}. " +
                                      $"Please check database constraints and connection."
                        }, 200);
                    }
                }
            }

            if (donor == null)
            {
                return (new
                {
                    success = false,
                    message = "Donor record is still null after creation attempt. This should not happen."
                }, 200);
            }

            if (clsDonationAppointment.DoesDonorHaveActiveAppointment(donor.DonorID))
            {
                return (new { success = false, message = "You already have an active appointment request" }, 200);
            }

            DateTime appointmentDate = DateTime.Now;
            if (!string.IsNullOrEmpty(request.AppointmentDate) &&
                DateTime.TryParse(request.AppointmentDate, out DateTime parsedDate))
            {
                appointmentDate = parsedDate;
            }

            string source = request.Source ?? "Mobile";
            if (source.Equals("Mobile App", StringComparison.OrdinalIgnoreCase))
            {
                source = "Mobile";
            }
            if (source.Length > 20)
            {
                source = source.Substring(0, 20);
            }

            string location = (request.Location ?? "").Length > 200
                ? (request.Location ?? "").Substring(0, 200)
                : (request.Location ?? "");

            var donationAppointment = new clsDonationAppointment
            {
                DonorID = donor.DonorID,
                AppointmentDate = appointmentDate,
                AppointmentTime = request.AppointmentTime ?? "",
                Location = location,
                Status = "Pending",
                Source = source,
                Notes = "",
                Mode = clsDonationAppointment.enMode.AddNew
            };

            if (donationAppointment.DonorID <= 0)
            {
                return (new { success = false, message = $"Invalid DonorID: {donationAppointment.DonorID}" }, 200);
            }

            var verifyDonor = clsDonor.Find(donationAppointment.DonorID);
            if (verifyDonor == null)
            {
                return (new
                {
                    success = false,
                    message = $"DonorID {donationAppointment.DonorID} does not exist in Donors table. Foreign Key constraint will fail."
                }, 200);
            }

            clsDonationAppointmentData.ClearLastErrorMessage();

            bool saveResult = donationAppointment.Save();

            if (saveResult && donationAppointment.DonationAppointmentID > 0)
            {
                try
                {
                    string appointmentDateStr = appointmentDate.ToString("yyyy-MM-dd");
                    string appointmentTimeStr = request.AppointmentTime ?? "";
                    string locationStr = location ?? "Blood Bank";

                    var notification = new clsNotification
                    {
                        MobileUserID = request.MobileUserID,
                        TransfusionID = null,
                        DonationID = null,
                        Title = "موعد تبرع جديد",
                        Message = $"تم حجز موعد تبرع بنجاح.\nالتاريخ: {appointmentDateStr}\nالوقت: {appointmentTimeStr}\nالمكان: {locationStr}",
                        NotificationType = "Appointment",
                        IsRead = false,
                        Mode = clsNotification.enMode.AddNew
                    };
                    notification.Save();
                }
                catch (Exception)
                {
                    // ignore notification failure
                }

                return (new
                {
                    success = true,
                    message = "Donation appointment booked successfully",
                    donationAppointmentID = donationAppointment.DonationAppointmentID,
                    transfusionID = donationAppointment.DonationAppointmentID
                }, 200);
            }

            string sqlErrorMessage = clsDonationAppointmentData.GetLastErrorMessage();
            string errorMessage;
            if (!string.IsNullOrEmpty(sqlErrorMessage))
            {
                errorMessage = $"Failed to book donation appointment. SQL Error: {sqlErrorMessage}";
            }
            else
            {
                errorMessage =
                    $"Failed to book donation appointment. Save() returned: {saveResult}, DonationAppointmentID: {donationAppointment.DonationAppointmentID}. " +
                    $"Please check: 1) Database connection, 2) DonorID {donationAppointment.DonorID} exists in Donors table, " +
                    $"3) Database constraints (Foreign Keys, NOT NULL fields).";
            }

            return (new { success = false, message = errorMessage }, 200);
        }
        catch (Exception ex)
        {
            return (new { success = false, message = ex.Message }, 500);
        }
    }

    public (object Response, int StatusCode) CancelAppointment(int appointmentID)
    {
        try
        {
            var appointment = clsDonationAppointment.Find(appointmentID);
            if (appointment == null)
            {
                return (new { success = false, message = "Appointment not found" }, 404);
            }

            int mobileUserID = -1;
            if (appointment.DonorData != null && appointment.DonorData.PersonID > 0)
            {
                using SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
                const string query = "SELECT MobileUserID FROM MobileUsers WHERE PersonID = @PersonID";
                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@PersonID", appointment.DonorData.PersonID);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out int foundMobileUserID))
                    {
                        mobileUserID = foundMobileUserID;
                    }
                }
                catch (Exception)
                {
                    // ignore error and continue
                }
            }

            if (appointment.Cancel())
            {
                if (mobileUserID > 0)
                {
                    try
                    {
                        string appointmentDateStr = appointment.AppointmentDate.ToString("yyyy-MM-dd");
                        string appointmentTimeStr = appointment.AppointmentTime ?? "";

                        var notification = new clsNotification
                        {
                            MobileUserID = mobileUserID,
                            TransfusionID = null,
                            DonationID = null,
                            Title = "إلغاء موعد تبرع",
                            Message = $"تم إلغاء موعد التبرع.\nالتاريخ: {appointmentDateStr}\nالوقت: {appointmentTimeStr}",
                            NotificationType = "Appointment",
                            IsRead = false,
                            Mode = clsNotification.enMode.AddNew
                        };
                        notification.Save();
                    }
                    catch (Exception)
                    {
                        // ignore notification failure
                    }
                }

                return (new { success = true, message = "Appointment cancelled successfully" }, 200);
            }

            return (new { success = false, message = "Failed to cancel appointment" }, 200);
        }
        catch (Exception ex)
        {
            return (new { success = false, message = ex.Message }, 500);
        }
    }

    public (object Response, int StatusCode) RescheduleAppointment(int appointmentID, RescheduleRequest request)
    {
        try
        {
            var appointment = clsDonationAppointment.Find(appointmentID);
            if (appointment == null)
            {
                string findErrorMsg = clsDonationAppointmentData.GetLastErrorMessage();
                string message = $"Appointment with ID {appointmentID} not found.";
                if (!string.IsNullOrEmpty(findErrorMsg))
                {
                    message += $" Error: {findErrorMsg}";
                }
                return (new { success = false, message }, 404);
            }

            if (appointment.Status == "Cancelled")
            {
                return (new { success = false, message = "Cannot reschedule a cancelled appointment" }, 200);
            }

            if (!string.IsNullOrEmpty(request.AppointmentDate))
            {
                if (DateTime.TryParse(request.AppointmentDate, out DateTime parsedDate))
                {
                    appointment.AppointmentDate = parsedDate;
                }
                else
                {
                    return (new { success = false, message = "Invalid date format. Use YYYY-MM-DD format." }, 200);
                }
            }
            else
            {
                return (new { success = false, message = "Appointment date is required" }, 200);
            }

            if (string.IsNullOrEmpty(request.AppointmentTime))
            {
                return (new { success = false, message = "Appointment time is required" }, 200);
            }

            appointment.AppointmentTime = request.AppointmentTime;
            appointment.Mode = clsDonationAppointment.enMode.Update;

            if (appointment.Save())
            {
                try
                {
                    int mobileUserID = -1;
                    if (appointment.DonorData != null && appointment.DonorData.PersonID > 0)
                    {
                        using SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
                        const string query = "SELECT MobileUserID FROM MobileUsers WHERE PersonID = @PersonID";
                        using SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@PersonID", appointment.DonorData.PersonID);

                        try
                        {
                            connection.Open();
                            object result = command.ExecuteScalar();
                            if (result != null && int.TryParse(result.ToString(), out int foundMobileUserID))
                            {
                                mobileUserID = foundMobileUserID;
                            }
                        }
                        catch (Exception)
                        {
                            // ignore
                        }
                    }

                    if (mobileUserID > 0)
                    {
                        string appointmentDateStr = appointment.AppointmentDate.ToString("yyyy-MM-dd");
                        string appointmentTimeStr = appointment.AppointmentTime ?? "";
                        string locationStr = appointment.Location ?? "Blood Bank";

                        var notification = new clsNotification
                        {
                            MobileUserID = mobileUserID,
                            TransfusionID = null,
                            DonationID = null,
                            Title = "تعديل موعد تبرع",
                            Message = $"تم تعديل موعد التبرع بنجاح.\nالتاريخ الجديد: {appointmentDateStr}\nالوقت الجديد: {appointmentTimeStr}\nالمكان: {locationStr}",
                            NotificationType = "Appointment",
                            IsRead = false,
                            Mode = clsNotification.enMode.AddNew
                        };
                        notification.Save();
                    }
                }
                catch (Exception)
                {
                    // ignore notification failure
                }

                return (new { success = true, message = "Appointment rescheduled successfully" }, 200);
            }

            string saveErrorMsg = clsDonationAppointmentData.GetLastErrorMessage();
            string errorMessage = "Failed to reschedule appointment";
            if (!string.IsNullOrEmpty(saveErrorMsg))
            {
                errorMessage += $". Error: {saveErrorMsg}";
            }

            return (new { success = false, message = errorMessage }, 200);
        }
        catch (Exception ex)
        {
            return (new { success = false, message = ex.Message }, 500);
        }
    }
}

