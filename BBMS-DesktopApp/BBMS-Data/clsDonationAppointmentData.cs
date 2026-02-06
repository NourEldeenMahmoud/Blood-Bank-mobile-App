using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBMS_Data
{
    public class clsDonationAppointmentData
    {
        // Store last error message for debugging
        private static string _lastErrorMessage = string.Empty;
        
        /// <summary>
        /// Gets the last error message that occurred during a database operation
        /// </summary>
        /// <returns>The error message, or empty string if no error occurred</returns>
        public static string GetLastErrorMessage()
        {
            return _lastErrorMessage;
        }
        
        /// <summary>
        /// Clears the stored error message
        /// </summary>
        public static void ClearLastErrorMessage()
        {
            _lastErrorMessage = string.Empty;
        }

        public static int AddNewDonationAppointment(int DonorID, DateTime AppointmentDate, string AppointmentTime, string Location, string Status, string Source, string Notes)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            
            string query = @"INSERT INTO DonationAppointments (DonorID, AppointmentDate, AppointmentTime, Location, Status, Source, Notes, CreatedDate)
                            VALUES (@DonorID, @AppointmentDate, @AppointmentTime, @Location, @Status, @Source, @Notes, GETDATE());
                            SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DonorID", DonorID);
            command.Parameters.Add("@AppointmentDate", SqlDbType.Date).Value = AppointmentDate.Date;
            
            // Handle AppointmentTime: SQL Server time type
            if (string.IsNullOrEmpty(AppointmentTime))
            {
                command.Parameters.Add("@AppointmentTime", SqlDbType.Time).Value = DBNull.Value;
            }
            else
            {
                if (TimeSpan.TryParse(AppointmentTime, out TimeSpan timeSpan))
                {
                    command.Parameters.Add("@AppointmentTime", SqlDbType.Time).Value = timeSpan;
                }
                else
                {
                    _lastErrorMessage = $"Invalid AppointmentTime format: '{AppointmentTime}'. Expected format: HH:mm:ss (e.g., '10:00:00')";
                    return -1;
                }
            }
            
            command.Parameters.AddWithValue("@Location", string.IsNullOrEmpty(Location) ? (object)DBNull.Value : Location);
            command.Parameters.AddWithValue("@Status", Status ?? "Pending");
            command.Parameters.AddWithValue("@Source", Source ?? "Mobile");
            command.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(Notes) ? (object)DBNull.Value : Notes);

            try
            {
                _lastErrorMessage = string.Empty;
                connection.Open();
                object result = command.ExecuteScalar();
                
                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    return InsertedID;
                }
                else
                {
                    _lastErrorMessage = "INSERT failed: ExecuteScalar returned null. This usually means a constraint violation (Foreign Key, NOT NULL, or data type mismatch).";
                    System.Diagnostics.Debug.WriteLine($"ERROR in AddNewDonationAppointment: {_lastErrorMessage}");
                    System.Console.WriteLine($"ERROR in AddNewDonationAppointment: {_lastErrorMessage}");
                    return -1;
                }
            }
            catch (SqlException sqlEx)
            {
                _lastErrorMessage = $"SQL Error {sqlEx.Number}: {sqlEx.Message}";
                
                if (sqlEx.Number == 515)
                {
                    _lastErrorMessage += " | A required field (NOT NULL) is missing.";
                }
                else if (sqlEx.Number == 547)
                {
                    _lastErrorMessage += " | Constraint violation (CHECK or FOREIGN KEY). Check: 1) DonorID exists in Donors table (FK constraint).";
                }
                else if (sqlEx.Number == 241)
                {
                    _lastErrorMessage += " | Data type conversion error. Check AppointmentTime format.";
                }
                
                System.Diagnostics.Debug.WriteLine($"SQL Error in AddNewDonationAppointment: {_lastErrorMessage}");
                System.Console.WriteLine($"SQL Error in AddNewDonationAppointment: {_lastErrorMessage}");
            }
            catch (Exception ex)
            {
                _lastErrorMessage = $"Error: {ex.Message}";
                if (ex.InnerException != null)
                {
                    _lastErrorMessage += " | Inner: " + ex.InnerException.Message;
                }
                System.Diagnostics.Debug.WriteLine($"Error in AddNewDonationAppointment: {_lastErrorMessage}");
                System.Console.WriteLine($"ERROR in AddNewDonationAppointment: {_lastErrorMessage}");
            }
            finally
            {
                connection.Close();
            }

            return -1;
        }

        public static DataTable GetDonationAppointmentsByDonorID(int DonorID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            
            string query = @"SELECT da.*, d.PersonID, p.FirstName, p.SecondName, p.ThirdName, p.LastName
                            FROM DonationAppointments da
                            INNER JOIN Donors d ON da.DonorID = d.DonorID
                            INNER JOIN People p ON d.PersonID = p.PersonID
                            WHERE da.DonorID = @DonorID
                            ORDER BY da.AppointmentDate DESC, da.AppointmentTime DESC";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DonorID", DonorID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                
                reader.Close();
            }
            catch (Exception ex)
            {
                _lastErrorMessage = $"Error in GetDonationAppointmentsByDonorID: {ex.Message}";
                System.Diagnostics.Debug.WriteLine(_lastErrorMessage);
                System.Console.WriteLine(_lastErrorMessage);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static bool GetDonationAppointmentByID(int DonationAppointmentID, ref int DonorID, ref DateTime AppointmentDate, ref string AppointmentTime, ref string Location, ref string Status, ref string Source, ref string Notes, ref DateTime CreatedDate)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT * FROM DonationAppointments WHERE DonationAppointmentID = @DonationAppointmentID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DonationAppointmentID", DonationAppointmentID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    DonorID = (int)reader["DonorID"];
                    AppointmentDate = ((DateTime)reader["AppointmentDate"]).Date;
                    
                    // Handle AppointmentTime: SQL Server time type returns as TimeSpan
                    if (reader["AppointmentTime"] != DBNull.Value)
                    {
                        if (reader["AppointmentTime"] is TimeSpan timeSpan)
                        {
                            AppointmentTime = timeSpan.ToString(@"hh\:mm\:ss");
                        }
                        else
                        {
                            AppointmentTime = reader["AppointmentTime"].ToString();
                        }
                    }
                    else
                    {
                        AppointmentTime = "";
                    }
                    
                    Location = reader["Location"] != DBNull.Value ? (string)reader["Location"] : "";
                    Status = (string)reader["Status"];
                    Source = reader["Source"] != DBNull.Value ? (string)reader["Source"] : "";
                    Notes = reader["Notes"] != DBNull.Value ? (string)reader["Notes"] : "";
                    CreatedDate = (DateTime)reader["CreatedDate"];
                }
            }
            catch (Exception ex)
            {
                _lastErrorMessage = $"Error in GetDonationAppointmentByID: {ex.Message}";
                System.Diagnostics.Debug.WriteLine(_lastErrorMessage);
                System.Console.WriteLine(_lastErrorMessage);
            }
            finally
            {
                connection.Close();
            }

            return IsFound;
        }

        public static bool UpdateDonationAppointment(int DonationAppointmentID, DateTime AppointmentDate, string AppointmentTime, string Location, string Status, string Notes)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            
            string query = @"UPDATE DonationAppointments
                            SET AppointmentDate = @AppointmentDate,
                                AppointmentTime = @AppointmentTime,
                                Location = @Location,
                                Status = @Status,
                                Notes = @Notes
                            WHERE DonationAppointmentID = @DonationAppointmentID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.Add("@AppointmentDate", SqlDbType.Date).Value = AppointmentDate.Date;
            
            // Handle AppointmentTime: SQL Server time type
            if (string.IsNullOrEmpty(AppointmentTime))
            {
                command.Parameters.Add("@AppointmentTime", SqlDbType.Time).Value = DBNull.Value;
            }
            else
            {
                if (TimeSpan.TryParse(AppointmentTime, out TimeSpan timeSpan))
                {
                    command.Parameters.Add("@AppointmentTime", SqlDbType.Time).Value = timeSpan;
                }
                else
                {
                    _lastErrorMessage = $"Invalid AppointmentTime format: '{AppointmentTime}'. Expected format: HH:mm:ss";
                    return false;
                }
            }
            
            command.Parameters.AddWithValue("@Location", string.IsNullOrEmpty(Location) ? (object)DBNull.Value : Location);
            command.Parameters.AddWithValue("@Status", Status ?? "Pending");
            command.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(Notes) ? (object)DBNull.Value : Notes);
            command.Parameters.AddWithValue("@DonationAppointmentID", DonationAppointmentID);

            try
            {
                _lastErrorMessage = string.Empty;
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();
            }
            catch (SqlException sqlEx)
            {
                _lastErrorMessage = $"SQL Error {sqlEx.Number}: {sqlEx.Message}";
                System.Diagnostics.Debug.WriteLine($"SQL Error in UpdateDonationAppointment: {_lastErrorMessage}");
                System.Console.WriteLine($"SQL Error in UpdateDonationAppointment: {_lastErrorMessage}");
            }
            catch (Exception ex)
            {
                _lastErrorMessage = $"Error: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"Error in UpdateDonationAppointment: {_lastErrorMessage}");
                System.Console.WriteLine($"ERROR in UpdateDonationAppointment: {_lastErrorMessage}");
            }
            finally
            {
                connection.Close();
            }

            return RowsAffected > 0;
        }

        public static bool CancelDonationAppointment(int DonationAppointmentID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            
            string query = @"UPDATE DonationAppointments
                            SET Status = 'Cancelled'
                            WHERE DonationAppointmentID = @DonationAppointmentID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DonationAppointmentID", DonationAppointmentID);

            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                _lastErrorMessage = $"Error in CancelDonationAppointment: {ex.Message}";
                System.Diagnostics.Debug.WriteLine(_lastErrorMessage);
                System.Console.WriteLine(_lastErrorMessage);
            }
            finally
            {
                connection.Close();
            }

            return RowsAffected > 0;
        }

        public static bool DoesDonorHaveActiveAppointment(int DonorID)
        {
            return DoesDonorHaveActiveAppointment(DonorID, null);
        }

        public static bool DoesDonorHaveActiveAppointment(int DonorID, int? excludeAppointmentID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            
            string query = @"SELECT Found = 1 FROM DonationAppointments
                            WHERE DonorID = @DonorID
                            AND Status = 'Pending'
                            AND AppointmentDate >= CAST(GETDATE() AS DATE)";
            
            if (excludeAppointmentID.HasValue)
            {
                query += " AND DonationAppointmentID != @ExcludeAppointmentID";
            }

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DonorID", DonorID);
            if (excludeAppointmentID.HasValue)
            {
                command.Parameters.AddWithValue("@ExcludeAppointmentID", excludeAppointmentID.Value);
            }

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                IsFound = reader.HasRows;
                reader.Close();
            }
            catch (Exception ex)
            {
                _lastErrorMessage = $"Error in DoesDonorHaveActiveAppointment: {ex.Message}";
                System.Diagnostics.Debug.WriteLine(_lastErrorMessage);
                System.Console.WriteLine(_lastErrorMessage);
            }
            finally
            {
                connection.Close();
            }

            return IsFound;
        }
    }
}
