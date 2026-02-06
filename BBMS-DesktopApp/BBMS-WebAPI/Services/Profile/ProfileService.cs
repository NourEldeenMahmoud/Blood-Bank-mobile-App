using System;
using BBMS_Business;
using BBMS_WebAPI.Contracts.Profile;

namespace BBMS_WebAPI.Services.Profile;

public sealed class ProfileService : IProfileService
{
    public (object Response, int StatusCode) GetProfile(int mobileUserID)
    {
        try
        {
            var mobileUser = clsMobileUser.Find(mobileUserID);
            if (mobileUser == null)
            {
                return (new { message = "User not found" }, 404);
            }

            var person = clsPerson.Find(mobileUser.PersonID);
            var patient = clsPatient.FindByPersonID(mobileUser.PersonID);

            var response = new
            {
                mobileUserID = mobileUser.MobileUserID,
                personID = mobileUser.PersonID,
                phoneNumber = mobileUser.PhoneNumber,
                fullName = person?.FullName() ?? "",
                email = person?.Email ?? "",
                bloodType = patient?.BloodType ?? "",
                dateOfBirth = person?.DateOfBirth.ToString("yyyy-MM-dd"),
                address = person?.Address ?? "",
                imagePath = person?.ImagePath ?? ""
            };

            return (response, 200);
        }
        catch (Exception ex)
        {
            return (new { message = ex.Message }, 500);
        }
    }

    public (object Response, int StatusCode) UpdateProfile(int mobileUserID, UpdateProfileRequest request)
    {
        try
        {
            var mobileUser = clsMobileUser.Find(mobileUserID);
            if (mobileUser == null)
            {
                return (new { success = false, message = "User not found" }, 404);
            }

            var person = clsPerson.Find(mobileUser.PersonID);
            if (person == null)
            {
                return (new { success = false, message = "Person not found" }, 404);
            }

            if (!string.IsNullOrEmpty(request.Email))
                person.Email = request.Email;
            if (!string.IsNullOrEmpty(request.Address))
                person.Address = request.Address;
            if (!string.IsNullOrEmpty(request.ImagePath))
                person.ImagePath = request.ImagePath;

            person.Mode = clsPerson.enMode.Update;
            if (person.Save())
            {
                return (new { success = true, message = "Profile updated successfully" }, 200);
            }

            return (new { success = false, message = "Failed to update profile" }, 200);
        }
        catch (Exception ex)
        {
            return (new { success = false, message = ex.Message }, 500);
        }
    }
}

