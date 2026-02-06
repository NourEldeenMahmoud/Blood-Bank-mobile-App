using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace BBMS_Data
{
    public class clsMobileUserData
    {
        public static bool GetMobileUserByID(int MobileUserID, ref int PersonID, ref string PhoneNumber, ref string PasswordHash, ref bool IsActive, ref DateTime CreatedDate, ref DateTime? LastLoginDate)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM MobileUsers WHERE MobileUserID = @MobileUserID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@MobileUserID", MobileUserID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    PersonID = (int)reader["PersonID"];
                    PhoneNumber = (string)reader["PhoneNumber"];
                    PasswordHash = (string)reader["PasswordHash"];
                    IsActive = (bool)reader["IsActive"];
                    CreatedDate = (DateTime)reader["CreatedDate"];
                    LastLoginDate = reader["LastLoginDate"] != DBNull.Value ? (DateTime?)reader["LastLoginDate"] : null;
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

        public static bool GetMobileUserByPhoneNumber(string PhoneNumber, ref int MobileUserID, ref int PersonID, ref string PasswordHash, ref bool IsActive, ref DateTime CreatedDate, ref DateTime? LastLoginDate)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM MobileUsers WHERE PhoneNumber = @PhoneNumber";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    MobileUserID = (int)reader["MobileUserID"];
                    PersonID = (int)reader["PersonID"];
                    PasswordHash = (string)reader["PasswordHash"];
                    IsActive = (bool)reader["IsActive"];
                    CreatedDate = (DateTime)reader["CreatedDate"];
                    LastLoginDate = reader["LastLoginDate"] != DBNull.Value ? (DateTime?)reader["LastLoginDate"] : null;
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

        public static int AddNewMobileUser(int PersonID, string PhoneNumber, string PasswordHash, bool IsActive)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"INSERT INTO MobileUsers (PersonID, PhoneNumber, PasswordHash, IsActive, CreatedDate)
                            VALUES (@PersonID, @PhoneNumber, @PasswordHash, @IsActive, GETDATE());
                            SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
            Command.Parameters.AddWithValue("@PasswordHash", PasswordHash);
            Command.Parameters.AddWithValue("@IsActive", IsActive);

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

        public static bool UpdateMobileUser(int MobileUserID, int PersonID, string PhoneNumber, string PasswordHash, bool IsActive)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"UPDATE MobileUsers 
                            SET PersonID = @PersonID,
                                PhoneNumber = @PhoneNumber,
                                PasswordHash = @PasswordHash,
                                IsActive = @IsActive
                            WHERE MobileUserID = @MobileUserID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@MobileUserID", MobileUserID);
            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
            Command.Parameters.AddWithValue("@PasswordHash", PasswordHash);
            Command.Parameters.AddWithValue("@IsActive", IsActive);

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

        public static bool UpdateLastLoginDate(int MobileUserID)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"UPDATE MobileUsers 
                            SET LastLoginDate = GETDATE()
                            WHERE MobileUserID = @MobileUserID";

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

            return RowsAffected > 0;
        }

        public static bool DeleteMobileUser(int MobileUserID)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "DELETE FROM MobileUsers WHERE MobileUserID = @MobileUserID";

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

            return RowsAffected > 0;
        }

        public static DataTable GetAllMobileUsers()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM MobileUsers_View";

            SqlCommand Command = new SqlCommand(Query, Connection);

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

        public static bool IsMobileUserExist(int MobileUserID)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT Found = 1 FROM MobileUsers WHERE MobileUserID = @MobileUserID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@MobileUserID", MobileUserID);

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

        public static bool IsMobileUserExist(string PhoneNumber)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT Found = 1 FROM MobileUsers WHERE PhoneNumber = @PhoneNumber";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);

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

        public static bool IsMobileUserExistByPersonID(int PersonID)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT Found = 1 FROM MobileUsers WHERE PersonID = @PersonID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@PersonID", PersonID);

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

        // Hash password using SHA256
        public static string HashPassword(string password)
        {
            using (System.Security.Cryptography.SHA256 sha256Hash = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        // Verify password
        public static bool VerifyPassword(string password, string hash)
        {
            string hashOfInput = HashPassword(password);
            return hashOfInput.Equals(hash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
