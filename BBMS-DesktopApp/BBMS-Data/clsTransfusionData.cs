using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBMS_Data
{
    public class clsTransfusionData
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
        public static bool GetTransfusionByID(int TransfusionID, ref DateTime TransfusionRequestDate, ref DateTime? TransfusionDate, ref int QuantityRequested, ref byte TransfusionStatus, ref int PatientID, ref int BloodUnitID, ref int PerformedBy, ref string Source, ref DateTime? AppointmentDate, ref string AppointmentTime, ref string Location)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "select * from Transfusions where TransfusionID=@TransfusionID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TransfusionID", TransfusionID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    TransfusionRequestDate = (DateTime)reader["TransfusionRequestDate"];
                    TransfusionDate = reader["TransfusionDate"] != DBNull.Value ? (DateTime?)reader["TransfusionDate"] : null;
                    QuantityRequested = (int)reader["QuantityRequested"];
                    TransfusionStatus = (byte)reader["TransfusionStatus"];
                    PatientID = (int)reader["PatientID"];

                    if (reader["BloodUnitID"] != DBNull.Value)
                    {
                        BloodUnitID = (int)reader["BloodUnitID"];
                    }
                    else {BloodUnitID = -1;}

                    if (reader["PerformedBy"] != DBNull.Value)
                    {
                        PerformedBy = (int)reader["PerformedBy"];
                    }
                    else {PerformedBy = -1;}

                    Source = reader["Source"] != DBNull.Value ? (string)reader["Source"] : "";
                    AppointmentDate = reader["AppointmentDate"] != DBNull.Value ? (DateTime?)reader["AppointmentDate"] : null;
                    
                    // Handle AppointmentTime: SQL Server time type returns as TimeSpan
                    if (reader["AppointmentTime"] != DBNull.Value)
                    {
                        // If it's TimeSpan (from time type), convert to string
                        if (reader["AppointmentTime"] is TimeSpan timeSpan)
                        {
                            AppointmentTime = timeSpan.ToString(@"hh\:mm\:ss");
                        }
                        else
                        {
                            // If it's already string (from nvarchar type)
                            AppointmentTime = reader["AppointmentTime"].ToString();
                        }
                    }
                    else
                    {
                        AppointmentTime = "";
                    }
                    
                    Location = reader["Location"] != DBNull.Value ? (string)reader["Location"] : "";
                   
                }
                else
                {
                    IsFound = false;
                }
            }

            catch (Exception ex)
            {
                // Log error for debugging
                _lastErrorMessage = $"Error in GetTransfusionByID: {ex.Message}";
                System.Diagnostics.Debug.WriteLine(_lastErrorMessage);
                System.Console.WriteLine(_lastErrorMessage);
                return IsFound = false;
            }

            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static bool GetTransfusionByPatientID(ref int TransfusionID, ref DateTime TransfusionRequestDate, ref DateTime? TransfusionDate, ref int QuantityRequested, ref byte TransfusionStatus, int PatientID, ref int BloodUnitID, ref int PerformedBy, ref string Source, ref DateTime? AppointmentDate, ref string AppointmentTime, ref string Location)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "select * from Transfusions where PatientID=@PatientID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PatientID", PatientID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    TransfusionRequestDate = (DateTime)reader["TransfusionRequestDate"];
                    TransfusionID = (int)reader["TransfusionID"];
                    TransfusionDate = reader["TransfusionDate"] != DBNull.Value ? (DateTime?)reader["TransfusionDate"] : null;
                    QuantityRequested = (int)reader["QuantityRequested"];
                    TransfusionStatus = (byte)reader["TransfusionStatus"];
                    PatientID = (int)reader["PatientID"];

                    if (reader["BloodUnitID"] != DBNull.Value)
                    {
                        BloodUnitID = (int)reader["BloodUnitID"];
                    }
                    else { BloodUnitID = -1; }

                    if (reader["PerformedBy"] != DBNull.Value)
                    {
                        PerformedBy = (int)reader["PerformedBy"];
                    }
                    else { PerformedBy = -1; }

                    Source = reader["Source"] != DBNull.Value ? (string)reader["Source"] : "";
                    AppointmentDate = reader["AppointmentDate"] != DBNull.Value ? (DateTime?)reader["AppointmentDate"] : null;
                    
                    // Handle AppointmentTime: SQL Server time type returns as TimeSpan
                    if (reader["AppointmentTime"] != DBNull.Value)
                    {
                        // If it's TimeSpan (from time type), convert to string
                        if (reader["AppointmentTime"] is TimeSpan timeSpan)
                        {
                            AppointmentTime = timeSpan.ToString(@"hh\:mm\:ss");
                        }
                        else
                        {
                            // If it's already string (from nvarchar type)
                            AppointmentTime = reader["AppointmentTime"].ToString();
                        }
                    }
                    else
                    {
                        AppointmentTime = "";
                    }
                    
                    Location = reader["Location"] != DBNull.Value ? (string)reader["Location"] : "";

                }
                else
                {
                    IsFound = false;
                }
            }

            catch (Exception ex)
            {
                // Log error for debugging
                _lastErrorMessage = $"Error in GetTransfusionByPatientID: {ex.Message}";
                System.Diagnostics.Debug.WriteLine(_lastErrorMessage);
                System.Console.WriteLine(_lastErrorMessage);
                return IsFound = false;
            }

            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static DataTable GetAllTransfusions()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            // Use Transfusions table directly instead of View to ensure PatientID column exists
            string query = "SELECT * FROM Transfusions";
            SqlCommand command = new SqlCommand(query, connection);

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
                // Log error but don't throw - return empty DataTable
                System.Diagnostics.Debug.WriteLine($"Error in GetAllTransfusions: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }
        
        /// <summary>
        /// Gets all transfusions for a specific patient
        /// </summary>
        public static DataTable GetTransfusionsByPatientID(int PatientID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Transfusions WHERE PatientID = @PatientID ORDER BY TransfusionRequestDate DESC";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PatientID", PatientID);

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
                // Log error but don't throw - return empty DataTable
                System.Diagnostics.Debug.WriteLine($"Error in GetTransfusionsByPatientID: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static int AddNewTransfusion( DateTime TransfusionRequestDate, DateTime? TransfusionDate, int QuantityRequested, byte TransfusionStatus,int PatientID, int BloodUnitID, int PerformedBy, string Source, DateTime? AppointmentDate, string AppointmentTime, string Location)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Transfusions
                    (TransfusionRequestDate,TransfusionDate, QuantityRequested, TransfusionStatus, PatientID, BloodUnitID, PerformedBy, Source, AppointmentDate, AppointmentTime, Location)
                    OUTPUT INSERTED.TransfusionID
                    VALUES
                    (@TransfusionRequestDate,@TransfusionDate, @QuantityRequested, @TransfusionStatus, @PatientID, @BloodUnitID, @PerformedBy, @Source, @AppointmentDate, @AppointmentTime, @Location);";

            SqlCommand command = new SqlCommand(query, connection);
            // Convert DateTime to date only (SQL Server date type doesn't include time)
            command.Parameters.AddWithValue("@TransfusionRequestDate", TransfusionRequestDate.Date);
            command.Parameters.AddWithValue("@TransfusionDate", TransfusionDate.HasValue ? (object)TransfusionDate.Value.Date : DBNull.Value);
            command.Parameters.AddWithValue("@QuantityRequested", QuantityRequested);
            command.Parameters.AddWithValue("@TransfusionStatus", TransfusionStatus);
            command.Parameters.AddWithValue("@PatientID", PatientID);
            command.Parameters.AddWithValue("@BloodUnitID", BloodUnitID == -1 ? DBNull.Value : (object)BloodUnitID);
            command.Parameters.AddWithValue("@PerformedBy", PerformedBy == -1 ? DBNull.Value : (object)PerformedBy);
            command.Parameters.AddWithValue("@Source", string.IsNullOrEmpty(Source) ? DBNull.Value : (object)Source);
            // AppointmentDate is datetime type - send full DateTime
            command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate.HasValue ? (object)AppointmentDate.Value : DBNull.Value);
            
            // Handle AppointmentTime: SQL Server time type
            // MUST use SqlDbType.Time with TimeSpan - AddWithValue converts to NVARCHAR which fails!
            if (string.IsNullOrEmpty(AppointmentTime))
            {
                command.Parameters.Add("@AppointmentTime", SqlDbType.Time).Value = DBNull.Value;
            }
            else
            {
                // Parse string to TimeSpan and use SqlDbType.Time
                if (TimeSpan.TryParse(AppointmentTime, out TimeSpan timeSpan))
                {
                    command.Parameters.Add("@AppointmentTime", SqlDbType.Time).Value = timeSpan;
                }
                else
                {
                    // If parsing fails, throw exception with clear message
                    _lastErrorMessage = $"Invalid AppointmentTime format: '{AppointmentTime}'. Expected format: HH:mm:ss (e.g., '10:00:00')";
                    return -1;
                }
            }
            
            command.Parameters.AddWithValue("@Location", string.IsNullOrEmpty(Location) ? DBNull.Value : (object)Location);

            try
            {
                connection.Open();
                object res = command.ExecuteScalar();

                if (res != null && int.TryParse(res.ToString(), out int InsertedID))
                {
                    // Clear any previous error message on success
                    _lastErrorMessage = string.Empty;
                    return InsertedID;
                }
                
                // If ExecuteScalar returned null, the INSERT likely failed
                // This can happen if there's a constraint violation that doesn't throw an exception
                _lastErrorMessage = "INSERT failed: ExecuteScalar returned null. This usually means a constraint violation (Foreign Key, NOT NULL, or data type mismatch). Check: 1) PatientID exists in Patients table, 2) All NOT NULL fields have values, 3) AppointmentTime format is correct (HH:mm:ss for time type).";
                return -1;
            }
            catch (SqlException sqlEx)
            {
                // SQL Server specific errors
                _lastErrorMessage = $"SQL Error {sqlEx.Number}: {sqlEx.Message}";
                if (sqlEx.Number == 515) // Cannot insert NULL
                {
                    _lastErrorMessage += " | A required field (NOT NULL) is missing.";
                }
                else if (sqlEx.Number == 547) // Constraint violation (CHECK or FOREIGN KEY)
                {
                    _lastErrorMessage += " | Constraint violation (CHECK or FOREIGN KEY). Check: 1) Source value is allowed (CHECK constraint), 2) PatientID/BloodUnitID/PerformedBy exists in related tables (FK constraint).";
                }
                else if (sqlEx.Number == 241) // Conversion failed
                {
                    _lastErrorMessage += " | Data type conversion error. Check AppointmentTime format (should be HH:mm:ss) or AppointmentDate format.";
                }
                
                System.Diagnostics.Debug.WriteLine($"SQL Error in AddNewTransfusion: {_lastErrorMessage}");
                return -1;
            }
            catch (Exception ex)
            {
                // General exceptions - DON'T swallow the error!
                _lastErrorMessage = $"Error: {ex.Message}";
                if (ex.InnerException != null)
                {
                    _lastErrorMessage += " | Inner: " + ex.InnerException.Message;
                }
                
                // Log to Debug output (visible in Visual Studio Output window)
                System.Diagnostics.Debug.WriteLine($"Error in AddNewTransfusion: {_lastErrorMessage}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                
                // Also log to Console (visible in Web API console output)
                System.Console.WriteLine($"ERROR in AddNewTransfusion: {_lastErrorMessage}");
                
                return -1;
            }
            finally
            {
                connection.Close();
            }
        }

        public static bool UpdateTransfusion(int TransfusionID, DateTime TransfusionRequestDate, DateTime? TransfusionDate, int QuantityRequested, byte TransfusionStatus, int PatientID, int BloodUnitID, int PerformedBy, string Source, DateTime? AppointmentDate, string AppointmentTime, string Location)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Transfusions
                    SET TransfusionDate = @TransfusionDate,
                     TransfusionRequestDate = @TransfusionRequestDate,
                        QuantityRequested = @QuantityRequested,
                        TransfusionStatus = @TransfusionStatus,
                        PatientID = @PatientID,
                        BloodUnitID = @BloodUnitID,
                        PerformedBy = @PerformedBy,
                        Source = @Source,
                        AppointmentDate = @AppointmentDate,
                        AppointmentTime = @AppointmentTime,
                        Location = @Location
                    WHERE TransfusionID = @TransfusionID";

            SqlCommand command = new SqlCommand(query, Connection);

            // Convert DateTime to date only (SQL Server date type doesn't include time)
            command.Parameters.AddWithValue("@TransfusionRequestDate", TransfusionRequestDate.Date);
            command.Parameters.AddWithValue("@TransfusionDate", TransfusionDate.HasValue ? (object)TransfusionDate.Value.Date : DBNull.Value);
            command.Parameters.AddWithValue("@QuantityRequested", QuantityRequested);
            command.Parameters.AddWithValue("@TransfusionStatus", TransfusionStatus);
            command.Parameters.AddWithValue("@PatientID", PatientID);
            command.Parameters.AddWithValue("@BloodUnitID", BloodUnitID == -1 ? DBNull.Value : (object)BloodUnitID);
            command.Parameters.AddWithValue("@PerformedBy", PerformedBy == -1 ? DBNull.Value : (object)PerformedBy);
            command.Parameters.AddWithValue("@Source", string.IsNullOrEmpty(Source) ? DBNull.Value : (object)Source);
            // AppointmentDate is datetime type, so keep full DateTime
            command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate.HasValue ? (object)AppointmentDate.Value : DBNull.Value);
            
            // Handle AppointmentTime: SQL Server time type
            // MUST use SqlDbType.Time with TimeSpan - AddWithValue converts to NVARCHAR which fails!
            if (string.IsNullOrEmpty(AppointmentTime))
            {
                command.Parameters.Add("@AppointmentTime", SqlDbType.Time).Value = DBNull.Value;
            }
            else
            {
                // Parse string to TimeSpan and use SqlDbType.Time
                if (TimeSpan.TryParse(AppointmentTime, out TimeSpan timeSpan))
                {
                    command.Parameters.Add("@AppointmentTime", SqlDbType.Time).Value = timeSpan;
                }
                else
                {
                    // If parsing fails, throw exception with clear message
                    throw new ArgumentException($"Invalid AppointmentTime format: '{AppointmentTime}'. Expected format: HH:mm:ss (e.g., '10:00:00')");
                }
            }
            
            command.Parameters.AddWithValue("@Location", string.IsNullOrEmpty(Location) ? DBNull.Value : (object)Location);
            command.Parameters.AddWithValue("@TransfusionID", TransfusionID);

            try
            {
                Connection.Open();
                RowsAffected = command.ExecuteNonQuery();
            }
            catch (SqlException sqlEx)
            {
                // SQL Server specific errors - log them!
                System.Diagnostics.Debug.WriteLine($"SQL Error in UpdateTransfusion: {sqlEx.Number}: {sqlEx.Message}");
                System.Console.WriteLine($"SQL Error in UpdateTransfusion: {sqlEx.Number}: {sqlEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                // General exceptions - log them!
                System.Diagnostics.Debug.WriteLine($"Error in UpdateTransfusion: {ex.Message}");
                System.Console.WriteLine($"Error in UpdateTransfusion: {ex.Message}");
                return false;
            }
            finally
            {
                Connection.Close();
            }

            return RowsAffected > 0;
        }

        public static bool DeleteTransfusion(int TransfusionID)
        {
            int RowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"Delete Transfusions
                            Where TransfusionID=@TransfusionID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TransfusionID", TransfusionID);

            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                connection.Close();
            }

            return RowsAffected > 0;
        }

        public static bool DoesPatientHasActiveRequest(int PatientID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "Select found=1 from Transfusions where PatientID=@PatientID and TransfusionStatus=0";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PatientID", PatientID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                IsFound = reader.HasRows;
                reader.Close();
            }
            catch (Exception)
            {
                return IsFound = false;
            }
            finally
            {
                connection.Close();
            }

            return IsFound;
        }

        public static bool IsTransfusionExist(int TransfusionID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "Select Found = 1 from Transfusions Where TransfusionID=@TransfusionID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TransfusionID", TransfusionID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                IsFound = reader.HasRows;
                reader.Close();
            }
            catch (Exception)
            {
                return IsFound = false;
            }
            finally
            {
                connection.Close();
            }

            return IsFound;
        }

    }
}
