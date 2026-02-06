using BBMS_Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBMS_Business
{
    public class clsNotification
    {
        public enum enMode { AddNew = 1, Update = 2 }
        public enMode Mode = enMode.AddNew;

        public int NotificationID { get; set; }
        public int MobileUserID { get; set; }
        public int? TransfusionID { get; set; }
        public int? DonationID { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string NotificationType { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedDate { get; set; }

        public clsMobileUser MobileUserData { get; set; }
        public clsTransfusion TransfusionData { get; set; }
        public clsDonation DonationData { get; set; }

        public clsNotification()
        {
            NotificationID = -1;
            MobileUserID = -1;
            TransfusionID = null;
            DonationID = null;
            Title = "";
            Message = "";
            NotificationType = "Info";
            IsRead = false;
            CreatedDate = DateTime.Now;
            MobileUserData = new clsMobileUser();
            TransfusionData = null;
            DonationData = null;
            Mode = enMode.AddNew;
        }

        public clsNotification(int NotificationID, int MobileUserID, int? TransfusionID, int? DonationID, string Title, string Message, string NotificationType, bool IsRead, DateTime CreatedDate)
        {
            this.NotificationID = NotificationID;
            this.MobileUserID = MobileUserID;
            this.TransfusionID = TransfusionID;
            this.DonationID = DonationID;
            this.Title = Title;
            this.Message = Message;
            this.NotificationType = NotificationType;
            this.IsRead = IsRead;
            this.CreatedDate = CreatedDate;
            this.MobileUserData = clsMobileUser.Find(MobileUserID);
            this.TransfusionData = TransfusionID.HasValue ? clsTransfusion.Find(TransfusionID.Value) : null;
            this.DonationData = DonationID.HasValue ? clsDonation.Find(DonationID.Value) : null;
            Mode = enMode.Update;
        }

        private bool _AddNewNotification()
        {
            NotificationID = clsNotificationData.AddNewNotification(MobileUserID, TransfusionID, DonationID, Title, Message, NotificationType);
            return NotificationID != -1;
        }

        private bool _UpdateNotification()
        {
            return clsNotificationData.UpdateNotification(NotificationID, Title, Message, NotificationType, IsRead);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewNotification())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateNotification();
            }
            return false;
        }

        public bool MarkAsRead()
        {
            if (clsNotificationData.MarkAsRead(NotificationID))
            {
                IsRead = true;
                return true;
            }
            return false;
        }

        public static clsNotification Find(int NotificationID)
        {
            int MobileUserID = -1;
            int? TransfusionID = null;
            int? DonationID = null;
            string Title = "";
            string Message = "";
            string NotificationType = "";
            bool IsRead = false;
            DateTime CreatedDate = DateTime.Now;

            bool IsFound = clsNotificationData.GetNotificationByID(NotificationID, ref MobileUserID, ref TransfusionID, ref DonationID, ref Title, ref Message, ref NotificationType, ref IsRead, ref CreatedDate);
            if (IsFound)
            {
                return new clsNotification(NotificationID, MobileUserID, TransfusionID, DonationID, Title, Message, NotificationType, IsRead, CreatedDate);
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetNotificationsByMobileUserID(int MobileUserID)
        {
            return clsNotificationData.GetNotificationsByMobileUserID(MobileUserID);
        }

        public static bool MarkAllAsRead(int MobileUserID)
        {
            return clsNotificationData.MarkAllAsRead(MobileUserID);
        }

        public static bool Delete(int NotificationID)
        {
            return clsNotificationData.DeleteNotification(NotificationID);
        }

        public static bool DeleteAll(int MobileUserID)
        {
            return clsNotificationData.DeleteAllNotifications(MobileUserID);
        }

        public static int GetUnreadCount(int MobileUserID)
        {
            return clsNotificationData.GetUnreadCount(MobileUserID);
        }

        public static bool IsNotificationExist(int NotificationID)
        {
            return clsNotificationData.IsNotificationExist(NotificationID);
        }
    }
}
