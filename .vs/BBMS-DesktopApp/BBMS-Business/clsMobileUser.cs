using BBMS_Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBMS_Business
{
    public class clsMobileUser
    {
        public enum enMode { AddNew = 1, Update = 2 }
        public enMode Mode = enMode.AddNew;

        public int MobileUserID { get; set; }
        public int PersonID { get; set; }
        public string PhoneNumber { get; set; }
        public string PasswordHash { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? LastLoginDate { get; set; }

        public clsPerson PersonData { get; set; }

        public clsMobileUser()
        {
            MobileUserID = -1;
            PersonID = -1;
            PhoneNumber = "";
            PasswordHash = "";
            IsActive = true;
            CreatedDate = DateTime.Now;
            LastLoginDate = null;
            PersonData = new clsPerson();
            Mode = enMode.AddNew;
        }

        public clsMobileUser(int MobileUserID, int PersonID, string PhoneNumber, string PasswordHash, bool IsActive, DateTime CreatedDate, DateTime? LastLoginDate)
        {
            this.MobileUserID = MobileUserID;
            this.PersonID = PersonID;
            this.PhoneNumber = PhoneNumber;
            this.PasswordHash = PasswordHash;
            this.IsActive = IsActive;
            this.CreatedDate = CreatedDate;
            this.LastLoginDate = LastLoginDate;
            this.PersonData = clsPerson.Find(PersonID);
            Mode = enMode.Update;
        }

        private bool _AddNewMobileUser()
        {
            MobileUserID = clsMobileUserData.AddNewMobileUser(PersonID, PhoneNumber, PasswordHash, IsActive);
            return MobileUserID != -1;
        }

        private bool _UpdateMobileUser()
        {
            return clsMobileUserData.UpdateMobileUser(MobileUserID, PersonID, PhoneNumber, PasswordHash, IsActive);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewMobileUser())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateMobileUser();
            }
            return false;
        }

        public bool UpdateLastLogin()
        {
            return clsMobileUserData.UpdateLastLoginDate(MobileUserID);
        }

        public static clsMobileUser Find(int MobileUserID)
        {
            int PersonID = -1;
            string PhoneNumber = "";
            string PasswordHash = "";
            bool IsActive = false;
            DateTime CreatedDate = DateTime.Now;
            DateTime? LastLoginDate = null;

            bool IsFound = clsMobileUserData.GetMobileUserByID(MobileUserID, ref PersonID, ref PhoneNumber, ref PasswordHash, ref IsActive, ref CreatedDate, ref LastLoginDate);
            if (IsFound)
            {
                return new clsMobileUser(MobileUserID, PersonID, PhoneNumber, PasswordHash, IsActive, CreatedDate, LastLoginDate);
            }
            else
            {
                return null;
            }
        }

        public static clsMobileUser FindByPhoneNumber(string PhoneNumber)
        {
            int MobileUserID = -1;
            int PersonID = -1;
            string PasswordHash = "";
            bool IsActive = false;
            DateTime CreatedDate = DateTime.Now;
            DateTime? LastLoginDate = null;

            bool IsFound = clsMobileUserData.GetMobileUserByPhoneNumber(PhoneNumber, ref MobileUserID, ref PersonID, ref PasswordHash, ref IsActive, ref CreatedDate, ref LastLoginDate);
            if (IsFound)
            {
                return new clsMobileUser(MobileUserID, PersonID, PhoneNumber, PasswordHash, IsActive, CreatedDate, LastLoginDate);
            }
            else
            {
                return null;
            }
        }

        public static bool Delete(int MobileUserID)
        {
            return clsMobileUserData.DeleteMobileUser(MobileUserID);
        }

        public static DataTable GetAllMobileUsers()
        {
            return clsMobileUserData.GetAllMobileUsers();
        }

        public static bool IsMobileUserExist(int MobileUserID)
        {
            return clsMobileUserData.IsMobileUserExist(MobileUserID);
        }

        public static bool IsMobileUserExist(string PhoneNumber)
        {
            return clsMobileUserData.IsMobileUserExist(PhoneNumber);
        }

        public static bool IsMobileUserExistByPersonID(int PersonID)
        {
            return clsMobileUserData.IsMobileUserExistByPersonID(PersonID);
        }

        public bool VerifyPassword(string password)
        {
            return clsMobileUserData.VerifyPassword(password, this.PasswordHash);
        }

        public void SetPassword(string password)
        {
            this.PasswordHash = clsMobileUserData.HashPassword(password);
        }
    }
}
