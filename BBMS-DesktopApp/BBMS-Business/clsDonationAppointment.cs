using BBMS_Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBMS_Business
{
    public class clsDonationAppointment
    {
        public enum enMode { AddNew = 1, Update = 2 }
        public enMode Mode = enMode.AddNew;

        public int DonationAppointmentID { get; set; }
        public int DonorID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string AppointmentTime { get; set; }
        public string Location { get; set; }
        public string Status { get; set; }
        public string Source { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedDate { get; set; }

        public clsDonor DonorData { get; set; }

        public clsDonationAppointment()
        {
            DonationAppointmentID = -1;
            DonorID = -1;
            AppointmentDate = DateTime.Now;
            AppointmentTime = "";
            Location = "";
            Status = "Pending";
            Source = "Mobile";
            Notes = "";
            CreatedDate = DateTime.Now;
            DonorData = new clsDonor();
            Mode = enMode.AddNew;
        }

        public clsDonationAppointment(int DonationAppointmentID, int DonorID, DateTime AppointmentDate, string AppointmentTime, string Location, string Status, string Source, string Notes, DateTime CreatedDate)
        {
            this.DonationAppointmentID = DonationAppointmentID;
            this.DonorID = DonorID;
            this.AppointmentDate = AppointmentDate;
            this.AppointmentTime = AppointmentTime;
            this.Location = Location;
            this.Status = Status;
            this.Source = Source;
            this.Notes = Notes;
            this.CreatedDate = CreatedDate;
            this.DonorData = clsDonor.Find(DonorID);
            Mode = enMode.Update;
        }

        private bool _AddNewDonationAppointment()
        {
            DonationAppointmentID = clsDonationAppointmentData.AddNewDonationAppointment(
                DonorID, 
                AppointmentDate, 
                AppointmentTime, 
                Location, 
                Status, 
                Source, 
                Notes
            );
            return DonationAppointmentID != -1;
        }

        private bool _UpdateDonationAppointment()
        {
            return clsDonationAppointmentData.UpdateDonationAppointment(
                DonationAppointmentID, 
                AppointmentDate, 
                AppointmentTime, 
                Location, 
                Status, 
                Notes
            );
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewDonationAppointment())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateDonationAppointment();
            }
            return false;
        }

        public bool Cancel()
        {
            if (clsDonationAppointmentData.CancelDonationAppointment(DonationAppointmentID))
            {
                Status = "Cancelled";
                return true;
            }
            return false;
        }

        public static clsDonationAppointment Find(int DonationAppointmentID)
        {
            int DonorID = -1;
            DateTime AppointmentDate = DateTime.Now;
            string AppointmentTime = "";
            string Location = "";
            string Status = "";
            string Source = "";
            string Notes = "";
            DateTime CreatedDate = DateTime.Now;

            bool IsFound = clsDonationAppointmentData.GetDonationAppointmentByID(
                DonationAppointmentID, 
                ref DonorID, 
                ref AppointmentDate, 
                ref AppointmentTime, 
                ref Location, 
                ref Status, 
                ref Source, 
                ref Notes, 
                ref CreatedDate
            );

            if (IsFound)
            {
                return new clsDonationAppointment(DonationAppointmentID, DonorID, AppointmentDate, AppointmentTime, Location, Status, Source, Notes, CreatedDate);
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetDonationAppointmentsByDonorID(int DonorID)
        {
            return clsDonationAppointmentData.GetDonationAppointmentsByDonorID(DonorID);
        }

        public static bool DoesDonorHaveActiveAppointment(int DonorID)
        {
            return clsDonationAppointmentData.DoesDonorHaveActiveAppointment(DonorID);
        }

        public static bool DoesDonorHaveActiveAppointment(int DonorID, int? excludeAppointmentID)
        {
            return clsDonationAppointmentData.DoesDonorHaveActiveAppointment(DonorID, excludeAppointmentID);
        }

        public static string GetLastErrorMessage()
        {
            return clsDonationAppointmentData.GetLastErrorMessage();
        }
    }
}
