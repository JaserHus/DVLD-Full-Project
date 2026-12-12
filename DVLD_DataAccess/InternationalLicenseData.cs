using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class InternationalLicenseData
    {
        public static DataTable GetAllInternationalLicenses()
        {
            DataTable dtInternationalLicenses = new DataTable();

            SqlConnection connection =
                new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"SELECT * FROM InternationalLicenses ";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dtInternationalLicenses.Load(reader);
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                string exceptionDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string message = $"________________________________________\n" +
                    $"Message : {ex.Message} \n" +
                    $"Location:  {ex.TargetSite?.DeclaringType?.FullName}.{ex.TargetSite?.Name}\n" +
                    $"ExceptionDate :{exceptionDate}\n" +
                    $"Stack Trace: {ex.StackTrace}\n" +
                    $"________________________________________________________";
                clsEventLog.LogException(message, System.Diagnostics.EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }

            return dtInternationalLicenses;
        }

        public static bool GetInternationalLicenseByID(int InternationalLicenseID, ref int ApplicationID, ref int DriverID, ref int IssuedUsingLocalLicenseID, ref DateTime IssueDate, ref DateTime ExpirationDate, ref bool IsActive, ref int CreatedByUserID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"SELECT ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID
                     FROM InternationalLicenses
                     WHERE InternationalLicenseID = @InternationalLicenseID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    ApplicationID = (int)reader["ApplicationID"];
                    DriverID = (int)reader["DriverID"];
                    IssuedUsingLocalLicenseID =
                        (int)reader["IssuedUsingLocalLicenseID"];

                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];

                    IsActive = (bool)reader["IsActive"];

                    CreatedByUserID = (int)reader["CreatedByUserID"];
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                string exceptionDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string message = $"________________________________________\n" +
                    $"Message : {ex.Message} \n" +
                    $"Location:  {ex.TargetSite?.DeclaringType?.FullName}.{ex.TargetSite?.Name}\n" +
                    $"ExceptionDate :{exceptionDate}\n" +
                    $"Stack Trace: {ex.StackTrace}\n" +
                    $"________________________________________________________";
                clsEventLog.LogException(message, System.Diagnostics.EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }

            return IsFound;
        }

        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {
            int InternationalLicenseID = -1;

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"SELECT TOP 1 InternationalLicenseID
                     FROM InternationalLicenses
                     WHERE DriverID = @DriverID
                     AND IsActive = 1
                     AND ExpirationDate > GETDATE()
                     ORDER BY InternationalLicenseID DESC";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    InternationalLicenseID =
                        Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                string exceptionDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string message = $"________________________________________\n" +
                    $"Message : {ex.Message} \n" +
                    $"Location:  {ex.TargetSite?.DeclaringType?.FullName}.{ex.TargetSite?.Name}\n" +
                    $"ExceptionDate :{exceptionDate}\n" +
                    $"Stack Trace: {ex.StackTrace}\n" +
                    $"________________________________________________________";
                clsEventLog.LogException(message, System.Diagnostics.EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }

            return InternationalLicenseID;
        }

        public static int AddNewInternationalLicense(int ApplicationID, int DriverID, int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate, bool IsActive, int CreatedByUserID)
        {
            int InternationalLicenseID = -1;

            SqlConnection connection =
                new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"INSERT INTO InternationalLicenses
                    (ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID)
                    VALUES (@ApplicationID, @DriverID, @IssuedUsingLocalLicenseID, @IssueDate, @ExpirationDate, @IsActive, @CreatedByUserID );

                    SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);

            command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);

            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            command.Parameters.AddWithValue("@IsActive", IsActive);

            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    InternationalLicenseID = InsertedID;
                }
            }
            catch (Exception ex)
            {
                string exceptionDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string message = $"________________________________________\n" +
                    $"Message : {ex.Message} \n" +
                    $"Location:  {ex.TargetSite?.DeclaringType?.FullName}.{ex.TargetSite?.Name}\n" +
                    $"ExceptionDate :{exceptionDate}\n" +
                    $"Stack Trace: {ex.StackTrace}\n" +
                    $"________________________________________________________";
                clsEventLog.LogException(message, System.Diagnostics.EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }

            return InternationalLicenseID;
        }
        public static bool UpdateInternationalLicense(int InternationalLicenseID, int ApplicationID, int DriverID, int IssuedUsingLocalLicenseID,
                                                    DateTime IssueDate, DateTime ExpirationDate, bool IsActive, int CreatedByUserID)
        {
            bool IsUpdated = false;

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"UPDATE InternationalLicenses
                     SET ApplicationID = @ApplicationID,
                         DriverID = @DriverID,
                         IssuedUsingLocalLicenseID = @IssuedUsingLocalLicenseID,
                         IssueDate = @IssueDate,
                         ExpirationDate = @ExpirationDate,
                         IsActive = @IsActive,
                         CreatedByUserID = @CreatedByUserID

                     WHERE InternationalLicenseID =
                        @InternationalLicenseID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@InternationalLicenseID",
                InternationalLicenseID);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);

            command.Parameters.AddWithValue(
                "@IssuedUsingLocalLicenseID",
                IssuedUsingLocalLicenseID);

            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            command.Parameters.AddWithValue("@IsActive", IsActive);

            command.Parameters.AddWithValue(
                "@CreatedByUserID",
                CreatedByUserID);

            try
            {
                connection.Open();

                int RowsAffected = command.ExecuteNonQuery();

                IsUpdated = RowsAffected > 0;
            }
            catch (Exception ex)
            {
                string exceptionDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string message = $"________________________________________\n" +
                    $"Message : {ex.Message} \n" +
                    $"Location:  {ex.TargetSite?.DeclaringType?.FullName}.{ex.TargetSite?.Name}\n" +
                    $"ExceptionDate :{exceptionDate}\n" +
                    $"Stack Trace: {ex.StackTrace}\n" +
                    $"________________________________________________________";
                clsEventLog.LogException(message, System.Diagnostics.EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }

            return IsUpdated;
        }

        public static DataTable GetLicensesByPersonID(int PersonID)
        {
            DataTable dtLicenses = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"SELECT Licenses.LicenseID,
                            Licenses.ApplicationID,
                            Licenses.LicenseClassID,
                            LicenseClasses.ClassName,
                            Licenses.IssueDate,
                            Licenses.ExpirationDate,
                            Licenses.IsActive,
                            Licenses.PaidFees
                     FROM Licenses
                     INNER JOIN Drivers ON Licenses.DriverID = Drivers.DriverID
                     INNER JOIN LicenseClasses ON Licenses.LicenseClassID = LicenseClasses.LicenseClassID
                     WHERE Drivers.PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    dtLicenses.Load(reader);

                reader.Close();
            }
            catch (Exception ex)
            {
                string exceptionDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string message = $"________________________________________\n" +
                    $"Message : {ex.Message} \n" +
                    $"Location:  {ex.TargetSite?.DeclaringType?.FullName}.{ex.TargetSite?.Name}\n" +
                    $"ExceptionDate :{exceptionDate}\n" +
                    $"Stack Trace: {ex.StackTrace}\n" +
                    $"________________________________________________________";
                clsEventLog.LogException(message, System.Diagnostics.EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }

            return dtLicenses;
        }

        public static DataTable GetInternationalLicensesByDriverID(int DriverID)
        {
            DataTable dtInternationalLicenses = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"SELECT * FROM InternationalLicenses
                     WHERE DriverID = @DriverID
                     ORDER BY InternationalLicenseID DESC";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dtInternationalLicenses.Load(reader);
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                string exceptionDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string message = $"________________________________________\n" +
                    $"Message : {ex.Message} \n" +
                    $"Location:  {ex.TargetSite?.DeclaringType?.FullName}.{ex.TargetSite?.Name}\n" +
                    $"ExceptionDate :{exceptionDate}\n" +
                    $"Stack Trace: {ex.StackTrace}\n" +
                    $"________________________________________________________";
                clsEventLog.LogException(message, System.Diagnostics.EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }

            return dtInternationalLicenses;
        }
    }
}
