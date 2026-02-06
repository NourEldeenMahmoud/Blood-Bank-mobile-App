using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using BBMS_Business;
using BBMS_WebAPI.Contracts.Auth;

namespace BBMS_WebAPI.Services.Auth;

public sealed class AuthService : IAuthService
{
    public (object Response, int StatusCode) Login(LoginRequest request)
    {
        try
        {
            var mobileUser = clsMobileUser.FindByPhoneNumber(request.PhoneNumber);

            if (mobileUser == null || !mobileUser.IsActive)
            {
                return (new { success = false, message = "Invalid phone number or account is inactive" }, 200);
            }

            if (!mobileUser.VerifyPassword(request.Password))
            {
                return (new { success = false, message = "Invalid password" }, 200);
            }

            mobileUser.UpdateLastLogin();

            var person = clsPerson.Find(mobileUser.PersonID);

            var response = new
            {
                success = true,
                token = GenerateToken(mobileUser.MobileUserID),
                user = new
                {
                    mobileUserID = mobileUser.MobileUserID,
                    personID = mobileUser.PersonID,
                    phoneNumber = mobileUser.PhoneNumber,
                    fullName = person?.FullName() ?? "",
                    email = person?.Email ?? "",
                    bloodType = "",
                    dateOfBirth = person?.DateOfBirth.ToString("yyyy-MM-dd"),
                    address = person?.Address ?? "",
                    imagePath = person?.ImagePath ?? ""
                }
            };

            return (response, 200);
        }
        catch (Exception ex)
        {
            return (new { success = false, message = ex.Message }, 500);
        }
    }

    public (object Response, int StatusCode) Register(RegisterRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                return (new { success = false, message = "Phone number is required" }, 200);
            }

            if (string.IsNullOrWhiteSpace(request.Password))
            {
                return (new { success = false, message = "Password is required" }, 200);
            }

            if (string.IsNullOrWhiteSpace(request.FirstName) && string.IsNullOrWhiteSpace(request.LastName))
            {
                return (new { success = false, message = "First name or last name is required" }, 200);
            }

            if (clsMobileUser.IsMobileUserExist(request.PhoneNumber))
            {
                return (new { success = false, message = "Phone number already registered" }, 200);
            }

            clsPerson person = null;
            int personID = -1;

            if (!string.IsNullOrEmpty(request.NationalNo))
            {
                person = clsPerson.Find(request.NationalNo);
                if (person != null)
                {
                    personID = person.PersonID;
                    if (clsMobileUser.IsMobileUserExistByPersonID(personID))
                    {
                        return (new { success = false, message = "This person already has a mobile account" }, 200);
                    }
                }
            }
            else
            {
                person = null;
            }

            if (person == null)
            {
                string nationalNo = request.NationalNo ?? "";
                if (string.IsNullOrEmpty(nationalNo))
                {
                    string phoneDigits = request.PhoneNumber.Replace(" ", "").Replace("-", "").Replace("+", "");
                    if (phoneDigits.Length > 9)
                        phoneDigits = phoneDigits.Substring(phoneDigits.Length - 9);
                    else
                        phoneDigits = phoneDigits.PadLeft(9, '0');

                    string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                    string timestampSuffix = timestamp.Substring(Math.Max(0, timestamp.Length - 8));

                    nationalNo = $"MOB{phoneDigits}{timestampSuffix}";

                    if (nationalNo.Length > 20)
                    {
                        nationalNo = nationalNo.Substring(0, 20);
                    }
                }

                if (clsPerson.IsPersonExist(nationalNo))
                {
                    string phoneDigits = request.PhoneNumber.Replace(" ", "").Replace("-", "").Replace("+", "");
                    if (phoneDigits.Length > 9)
                        phoneDigits = phoneDigits.Substring(phoneDigits.Length - 9);
                    else
                        phoneDigits = phoneDigits.PadLeft(9, '0');

                    string ticks = DateTime.Now.Ticks.ToString();
                    string ticksSuffix = ticks.Length > 8 ? ticks.Substring(ticks.Length - 8) : ticks.PadLeft(8, '0');

                    nationalNo = $"MOB{phoneDigits}{ticksSuffix}";

                    if (nationalNo.Length > 20)
                    {
                        nationalNo = nationalNo.Substring(0, 20);
                    }
                }

                if (!string.IsNullOrWhiteSpace(request.Email))
                {
                    var allPeople = clsPerson.GetAllPeople();
                    if (allPeople != null)
                    {
                        foreach (System.Data.DataRow row in allPeople.Rows)
                        {
                            if (row["Email"] != DBNull.Value &&
                                row["Email"].ToString().Equals(request.Email, StringComparison.OrdinalIgnoreCase))
                            {
                                return (new { success = false, message = $"Email '{request.Email}' is already registered to another person." }, 200);
                            }
                        }
                    }
                }

                int countryID = -1;

                var egyptCountry = clsCountry.Find("Egypt");
                if (egyptCountry != null)
                {
                    countryID = egyptCountry.ID;
                }
                else
                {
                    var countries = clsCountry.GetAllCountries();
                    if (countries != null && countries.Rows.Count > 0)
                    {
                        var firstRow = countries.Rows[0];
                        if (firstRow["CountryID"] != DBNull.Value)
                        {
                            countryID = Convert.ToInt32(firstRow["CountryID"]);
                        }
                    }
                }

                if (countryID <= 0)
                {
                    return (new { success = false, message = "No countries found in database. Please run Add_Egypt_Country.sql or Seed_Data.sql to add 'Egypt' country first." }, 200);
                }

                var verifyCountry = clsCountry.Find(countryID);
                if (verifyCountry == null)
                {
                    return (new
                    {
                        success = false,
                        message = $"Country ID {countryID} does not exist in database. " +
                                  $"This usually means the Countries table is empty or the ID is invalid. " +
                                  $"Please run Add_Egypt_Country.sql to add 'Egypt' country."
                    }, 200);
                }

                DateTime dateOfBirth = DateTime.Now.AddYears(-18);
                if (!string.IsNullOrEmpty(request.DateOfBirth))
                {
                    if (DateTime.TryParse(request.DateOfBirth, out DateTime parsedDate))
                    {
                        dateOfBirth = parsedDate;
                    }
                }

                string secondName = request.SecondName ?? "";
                string address = request.Address ?? "";
                string thirdName = request.ThirdName ?? "";
                string email = request.Email ?? "";
                string imagePath = request.ImagePath ?? "";

                person = new clsPerson
                {
                    NationalNo = nationalNo,
                    FirstName = request.FirstName ?? "",
                    SecondName = secondName,
                    ThirdName = thirdName,
                    LastName = request.LastName ?? "",
                    DateOfBirth = dateOfBirth,
                    Gendar = 0,
                    Address = address,
                    Phone = request.PhoneNumber,
                    Email = email,
                    NationalityCountryID = countryID,
                    ImagePath = imagePath,
                    Mode = clsPerson.enMode.AddNew
                };

                if (!person.Save())
                {
                    if (clsPerson.IsPersonExist(nationalNo))
                    {
                        nationalNo = $"MOB{request.PhoneNumber.Replace(" ", "").Replace("-", "")}{DateTime.Now.Ticks}";
                        person.NationalNo = nationalNo;

                        if (!person.Save())
                        {
                            return (new
                            {
                                success = false,
                                message = $"Failed to create person record after retry. " +
                                          $"Possible causes: " +
                                          $"1) Foreign key constraint: CountryID {countryID} may not exist in Countries table. " +
                                          $"   Solution: Run Add_Egypt_Country.sql or Seed_Data.sql. " +
                                          $"2) Unique constraint violation: NationalNo, Phone, or Email may already exist. " +
                                          $"3) Database connection issue. " +
                                          $"CountryID used: {countryID}, NationalNo: {nationalNo}"
                            }, 200);
                        }
                    }
                    else
                    {
                        bool nationalNoExists = clsPerson.IsPersonExist(nationalNo);
                        bool phoneExists = false;
                        bool emailExists = false;

                        var allPeople = clsPerson.GetAllPeople();
                        if (allPeople != null)
                        {
                            foreach (System.Data.DataRow row in allPeople.Rows)
                            {
                                if (row["Phone"] != DBNull.Value &&
                                    row["Phone"].ToString() == request.PhoneNumber)
                                {
                                    phoneExists = true;
                                }
                                if (!string.IsNullOrEmpty(email) &&
                                    row["Email"] != DBNull.Value &&
                                    row["Email"].ToString().Equals(email, StringComparison.OrdinalIgnoreCase))
                                {
                                    emailExists = true;
                                }
                                if (phoneExists && (string.IsNullOrEmpty(email) || emailExists))
                                    break;
                            }
                        }

                        var finalCountryCheck = clsCountry.Find(countryID);
                        string countryStatus = finalCountryCheck != null
                            ? $"Country '{finalCountryCheck.CountryName}' (ID: {countryID}) EXISTS ✅"
                            : $"Country ID {countryID} DOES NOT EXIST ❌";

                        var errorMsg = new StringBuilder();
                        errorMsg.AppendLine($"Failed to create person record. PersonID: {person.PersonID}");
                        errorMsg.AppendLine($"");
                        errorMsg.AppendLine($"Diagnosis:");
                        errorMsg.AppendLine($"  - {countryStatus}");
                        errorMsg.AppendLine($"  - NationalNo '{nationalNo}' exists: {(nationalNoExists ? "YES ❌" : "NO ✅")}");
                        errorMsg.AppendLine($"  - Phone '{request.PhoneNumber}' exists: {(phoneExists ? "YES ❌" : "NO ✅")}");
                        if (!string.IsNullOrEmpty(email))
                        {
                            errorMsg.AppendLine($"  - Email '{email}' exists: {(emailExists ? "YES ❌" : "NO ✅")}");
                        }
                        errorMsg.AppendLine($"");
                        errorMsg.AppendLine($"Possible causes:");
                        if (nationalNoExists || phoneExists || emailExists)
                        {
                            errorMsg.AppendLine($"  1) ❌ DUPLICATE DATA: NationalNo, Phone, or Email already exists");
                        }
                        else
                        {
                            errorMsg.AppendLine($"  1) Database constraint violation (check with CHECK_PERSON_CONSTRAINTS.sql)");
                            errorMsg.AppendLine($"  2) Required field missing or invalid");
                            errorMsg.AppendLine($"  3) Database connection issue");
                        }
                        errorMsg.AppendLine($"");
                        errorMsg.AppendLine($"ACTION: Run CHECK_PERSON_CONSTRAINTS.sql to see all constraints and indexes.");

                        return (new
                        {
                            success = false,
                            message = errorMsg.ToString()
                        }, 200);
                    }
                }

                personID = person.PersonID;
            }

            var mobileUser = new clsMobileUser
            {
                PersonID = personID,
                PhoneNumber = request.PhoneNumber,
                IsActive = true,
                Mode = clsMobileUser.enMode.AddNew
            };
            mobileUser.SetPassword(request.Password);

            if (!mobileUser.Save())
            {
                return (new
                {
                    success = false,
                    message = $"Failed to create mobile user record. PersonID: {personID}, PhoneNumber: {request.PhoneNumber}. Check database connection and constraints."
                }, 200);
            }

            person = clsPerson.Find(personID);

            try
            {
                var welcomeNotification = new clsNotification
                {
                    MobileUserID = mobileUser.MobileUserID,
                    TransfusionID = null,
                    DonationID = null,
                    Title = "Welcome to BBMS!",
                    Message = $"Welcome {person?.FullName() ?? request.FirstName}! Thank you for joining our blood bank management system. You can now book appointments and track your donation history.",
                    NotificationType = "Info",
                    IsRead = false,
                    Mode = clsNotification.enMode.AddNew
                };
                welcomeNotification.Save();
            }
            catch (Exception)
            {
                // ignore notification failure
            }

            var response = new
            {
                success = true,
                message = "Registration successful",
                token = GenerateToken(mobileUser.MobileUserID),
                user = new
                {
                    mobileUserID = mobileUser.MobileUserID,
                    personID = mobileUser.PersonID,
                    phoneNumber = mobileUser.PhoneNumber,
                    fullName = person?.FullName() ?? $"{request.FirstName} {request.LastName}",
                    email = person?.Email ?? request.Email ?? "",
                    bloodType = "",
                    dateOfBirth = person?.DateOfBirth.ToString("yyyy-MM-dd") ?? request.DateOfBirth,
                    address = person?.Address ?? request.Address ?? "",
                    imagePath = person?.ImagePath ?? request.ImagePath ?? ""
                }
            };

            return (response, 200);
        }
        catch (Exception ex)
        {
            return (new { success = false, message = ex.Message }, 500);
        }
    }

    private static string GenerateToken(int mobileUserID)
    {
        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{mobileUserID}:{DateTime.Now.Ticks}"));
        return token;
    }
}

