namespace BBMS_WebAPI.Services.Donations;

public interface IDonationService
{
    (object Response, int StatusCode) GetDonationHistory(int mobileUserID);

    (object Response, int StatusCode) GetDonationStats(int mobileUserID);
}

