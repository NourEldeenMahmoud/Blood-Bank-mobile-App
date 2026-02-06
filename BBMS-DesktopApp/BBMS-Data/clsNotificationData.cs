using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBMS_Data
{
    public class clsNotificationData
    {
        public static bool GetNotificationByID(int NotificationID, ref int MobileUserID, ref int? TransfusionID, ref int? DonationID, ref string Title, ref string Message, ref string NotificationType, ref bool IsRead, ref DateTime CreatedDate)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM Notifications WHERE NotificationID = @NotificationID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@NotificationID", NotificationID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    MobileUserID = (int)reader["MobileUserID"];
                    TransfusionID = reader["TransfusionID"] != DBNull.Value ? (int?)reader["TransfusionID"] : null;
                    DonationID = reader["DonationID"] != DBNull.Value ? (int?)reader["DonationID"] : null;
                    Title = (string)reader["Title"];
                    Message = (string)reader["Message"];
                    NotificationType = (string)reader["NotificationType"];
                    IsRead = (bool)reader["IsRead"];
                    CreatedDate = (DateTime)reader["CreatedDate"];
                }
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static DataTable GetNotificationsByMobileUserID(int MobileUserID)
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM Notifications_View WHERE MobileUserID = @MobileUserID ORDER BY CreatedDate DESC";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@MobileUserID", MobileUserID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                Connection.Close();
            }

            return dt;
        }

        public static int AddNewNotification(int MobileUserID, int? TransfusionID, int? DonationID, string Title, string Message, string NotificationType)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"INSERT INTO Notifications (MobileUserID, TransfusionID, DonationID, Title, Message, NotificationType, IsRead, CreatedDate)
                            VALUES (@MobileUserID, @TransfusionID, @DonationID, @Title, @Message, @NotificationType, 0, GETDATE());
                            SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@MobileUserID", MobileUserID);
            Command.Parameters.AddWithValue("@TransfusionID", TransfusionID.HasValue ? (object)TransfusionID.Value : DBNull.Value);
            Command.Parameters.AddWithValue("@DonationID", DonationID.HasValue ? (object)DonationID.Value : DBNull.Value);
            Command.Parameters.AddWithValue("@Title", Title);
            Command.Parameters.AddWithValue("@Message", Message);
            Command.Parameters.AddWithValue("@NotificationType", NotificationType);

            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    return InsertedID;
                }
                return -1;
            }
            catch (Exception)
            {
                return -1;
            }
            finally
            {
                Connection.Close();
            }
        }

        public static bool UpdateNotification(int NotificationID, string Title, string Message, string NotificationType, bool IsRead)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"UPDATE Notifications 
                            SET Title = @Title,
                                Message = @Message,
                                NotificationType = @NotificationType,
                                IsRead = @IsRead
                            WHERE NotificationID = @NotificationID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@NotificationID", NotificationID);
            Command.Parameters.AddWithValue("@Title", Title);
            Command.Parameters.AddWithValue("@Message", Message);
            Command.Parameters.AddWithValue("@NotificationType", NotificationType);
            Command.Parameters.AddWithValue("@IsRead", IsRead);

            try
            {
                Connection.Open();
                RowsAffected = Command.ExecuteNonQuery();
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                Connection.Close();
            }

            return RowsAffected > 0;
        }

        public static bool MarkAsRead(int NotificationID)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "UPDATE Notifications SET IsRead = 1 WHERE NotificationID = @NotificationID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@NotificationID", NotificationID);

            try
            {
                Connection.Open();
                RowsAffected = Command.ExecuteNonQuery();
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                Connection.Close();
            }

            return RowsAffected > 0;
        }

        public static bool MarkAllAsRead(int MobileUserID)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "UPDATE Notifications SET IsRead = 1 WHERE MobileUserID = @MobileUserID AND IsRead = 0";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@MobileUserID", MobileUserID);

            try
            {
                Connection.Open();
                RowsAffected = Command.ExecuteNonQuery();
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                Connection.Close();
            }

            return RowsAffected >= 0;
        }

        public static bool DeleteNotification(int NotificationID)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "DELETE FROM Notifications WHERE NotificationID = @NotificationID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@NotificationID", NotificationID);

            try
            {
                Connection.Open();
                RowsAffected = Command.ExecuteNonQuery();
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                Connection.Close();
            }

            return RowsAffected > 0;
        }

        public static bool DeleteAllNotifications(int MobileUserID)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "DELETE FROM Notifications WHERE MobileUserID = @MobileUserID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@MobileUserID", MobileUserID);

            try
            {
                Connection.Open();
                RowsAffected = Command.ExecuteNonQuery();
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                Connection.Close();
            }

            return RowsAffected >= 0;
        }

        public static int GetUnreadCount(int MobileUserID)
        {
            int count = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT COUNT(*) FROM Notifications WHERE MobileUserID = @MobileUserID AND IsRead = 0";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@MobileUserID", MobileUserID);

            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();
                if (result != null)
                {
                    int.TryParse(result.ToString(), out count);
                }
            }
            catch (Exception)
            {
                return 0;
            }
            finally
            {
                Connection.Close();
            }

            return count;
        }

        public static bool IsNotificationExist(int NotificationID)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT Found = 1 FROM Notifications WHERE NotificationID = @NotificationID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@NotificationID", NotificationID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                IsFound = reader.HasRows;
                reader.Close();
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }
    }
}
