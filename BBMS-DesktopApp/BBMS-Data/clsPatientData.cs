using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBMS_Data
{
    public class clsPatientData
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
        public static bool GetPatientByID(int PatientID, ref string BloodType, ref string MedicalCondition, ref int PersonID)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "select * from Patients where PatientID=@PatientID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PatientID", PatientID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    BloodType = (string)reader["BloodType"];
                    PersonID = (int)reader["PersonID"];
                    MedicalCondition = reader["MedicalCondition"] != DBNull.Value ? (string)reader["MedicalCondition"] : "";
                }
                else
                {
                    IsFound = false;
                }
            }

            catch (Exception)
            {
                return IsFound = false;
            }

            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static DataTable GetAllPatients()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from Patients_View";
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

            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static int AddNewPatient(string BloodType, string MedicalCondition, int PersonID)
        {

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Patients (BloodType, MedicalCondition, PersonID)
                                                    VALUES (@BloodType, @MedicalCondition, @PersonID);
                                                    SELECT SCOPE_IDENTITY();;";


            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@BloodType", BloodType);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@MedicalCondition", string.IsNullOrEmpty(MedicalCondition) ? (object)DBNull.Value : MedicalCondition);

            try
            {
                // Clear previous error
                _lastErrorMessage = string.Empty;
                
                connection.Open();
                object res = command.ExecuteScalar();

                if (res != null && int.TryParse(res.ToString(), out int InsertedID))
                {
                    return InsertedID;
                }
                else
                {
                    _lastErrorMessage = "INSERT failed: ExecuteScalar returned null. This usually means a constraint violation (Foreign Key, NOT NULL, or data type mismatch). Check: 1) PersonID exists in People table, 2) BloodType is valid, 3) All NOT NULL fields have values.";
                    System.Diagnostics.Debug.WriteLine($"ERROR in AddNewPatient: {_lastErrorMessage}");
                    System.Console.WriteLine($"ERROR in AddNewPatient: {_lastErrorMessage}");
                    return -1;
                }
            }
            catch (SqlException sqlEx)
            {
                _lastErrorMessage = $"SQL Error {sqlEx.Number}: {sqlEx.Message}";
                
                // Add specific error details based on SQL error number
                if (sqlEx.Number == 515)
                {
                    _lastErrorMessage += " | A required field (NOT NULL) is missing.";
                }
                else if (sqlEx.Number == 547)
                {
                    _lastErrorMessage += " | Constraint violation (CHECK or FOREIGN KEY). Check: 1) PersonID exists in People table (FK constraint), 2) BloodType value is valid (CHECK constraint if exists).";
                }
                else if (sqlEx.Number == 241)
                {
                    _lastErrorMessage += " | Data type conversion error. Check BloodType format.";
                }
                
                System.Diagnostics.Debug.WriteLine($"SQL Error in AddNewPatient: {_lastErrorMessage}");
                System.Console.WriteLine($"SQL Error in AddNewPatient: {_lastErrorMessage}");
            }
            catch (Exception ex)
            {
                _lastErrorMessage = $"Error: {ex.Message}";
                if (ex.InnerException != null)
                {
                    _lastErrorMessage += " | Inner: " + ex.InnerException.Message;
                }
                System.Diagnostics.Debug.WriteLine($"Error in AddNewPatient: {_lastErrorMessage}");
                System.Console.WriteLine($"ERROR in AddNewPatient: {_lastErrorMessage}");
            }

            finally
            {
                connection.Close();
            }

            return -1;
        }

        public static bool UpdatePatient(int PatientID, string BloodType, string MedicalCondition, int PersonID)
        {
            int RowsAffected = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Patients
            SET BloodType=@BloodType,
            MedicalCondition=@MedicalCondition,
            PersonID=@PersonID
            WHERE PatientID=@PatientID";

            SqlCommand command = new SqlCommand(query, Connection);

            command.Parameters.AddWithValue("@BloodType", BloodType);
            command.Parameters.AddWithValue("@MedicalCondition", MedicalCondition);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@PatientID", PatientID);

            try
            {
                Connection.Open();
                RowsAffected = command.ExecuteNonQuery();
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

        public static bool DeletePatient(int PatientID)
        {
            int RowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"Delete Patients 
                            Where PatientID=@PatientID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PatientID", PatientID);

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

        public static bool IsPatientExist(int PersonID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "Select Found = 1 from Patients Where PersonID=@PersonID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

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

        public static bool GetPatientByPersonID(int PersonID, ref int PatientID, ref string BloodType, ref string MedicalCondition)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "SELECT * FROM Patients WHERE PersonID = @PersonID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    PatientID = (int)reader["PatientID"];
                    BloodType = (string)reader["BloodType"];
                    MedicalCondition = reader["MedicalCondition"] != DBNull.Value ? (string)reader["MedicalCondition"] : "";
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
    }
}
