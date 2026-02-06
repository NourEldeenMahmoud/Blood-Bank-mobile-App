using BBMS_WebAPI.Contracts.Profile;

namespace BBMS_WebAPI.Services.Profile;

public interface IProfileService
{
    (object Response, int StatusCode) GetProfile(int mobileUserID);

    (object Response, int StatusCode) UpdateProfile(int mobileUserID, UpdateProfileRequest request);
}

