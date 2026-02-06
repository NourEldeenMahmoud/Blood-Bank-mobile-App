using System;
using System.Data;
using BBMS_Business;

namespace BBMS_WebAPI.Services.Donations;

public sealed class DonationService : IDonationService
{
    public (object Response, int StatusCode) GetDonationHistory(int mobileUserID)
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
                return (new { donations = new List<object>() }, 200);
            }

            var allDonations = clsDonation.GetAllDonations();
            var donations = new List<object>();

            foreach (DataRow row in allDonations.Rows)
            {
                if ((int)row["DonorID"] == donor.DonorID)
                {
                    var donation = clsDonation.Find((int)row["DonationID"]);
                    if (donation != null)
                    {
                        donations.Add(new
                        {
                            donationID = donation.DonationID,
                            donationDate = donation.DonationDate.ToString("yyyy-MM-dd"),
                            bloodVolume = (double)donation.BloodVolume,
                            location = ""
                        });
                    }
                }
            }

            return (new { donations }, 200);
        }
        catch (Exception ex)
        {
            return (new { message = ex.Message }, 500);
        }
    }

    public (object Response, int StatusCode) GetDonationStats(int mobileUserID)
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
                    totalDonations = 0,
                    totalVolume = 0,
                    lastDonationDate = (string?)null
                }, 200);
            }

            var allDonations = clsDonation.GetAllDonations();
            int totalDonations = 0;
            double totalVolume = 0;
            DateTime? lastDonation = null;

            foreach (DataRow row in allDonations.Rows)
            {
                if ((int)row["DonorID"] == donor.DonorID)
                {
                    totalDonations++;
                    totalVolume += Convert.ToDouble(row["BloodVolume"]);
                    var donationDate = (DateTime)row["DonationDate"];
                    if (lastDonation == null || donationDate > lastDonation)
                    {
                        lastDonation = donationDate;
                    }
                }
            }

            return (new
            {
                totalDonations,
                totalVolume,
                lastDonationDate = lastDonation?.ToString("yyyy-MM-dd")
            }, 200);
        }
        catch (Exception ex)
        {
            return (new { message = ex.Message }, 500);
        }
    }
}

