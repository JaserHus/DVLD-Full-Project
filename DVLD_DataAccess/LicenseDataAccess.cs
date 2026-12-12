using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class LicenseDataAccess
    {


        public static int IsPersonHasLicense(int PersonID, int classID)

        {
            int LicenseID = -1;
            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());
            string query = @"SELECT Licenses.LicenseID FROM Licenses INNER JOIN Drivers ON Licenses.DriverID = Drivers.DriverID
                            WHERE Licenses.LicenseClass = @LicenseClass AND Drivers.PersonID = @PersonID And IsActive=1;";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@LicenseClass", classID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar(); ;
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    LicenseID = insertedID;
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
            return LicenseID; ;

        }

        public static int AddNewLicense(int applicationID, int driverID, int licenseClass, DateTime issueDate,
    DateTime expirationDate, string notes, decimal paidFees, bool isActive, int issueReason, int createdByUserID)
        {
            int LicenseID = -1;

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"INSERT INTO Licenses (ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID)
                      VALUES (@ApplicationID, @DriverID, @LicenseClass, @IssueDate, @ExpirationDate, @Notes, @PaidFees, @IsActive, @IssueReason, @CreatedByUserID);
                      SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", applicationID);
            command.Parameters.AddWithValue("@DriverID", driverID);
            command.Parameters.AddWithValue("@LicenseClass", licenseClass);
            command.Parameters.AddWithValue("@IssueDate", issueDate);
            command.Parameters.AddWithValue("@ExpirationDate", expirationDate);

            if (string.IsNullOrEmpty(notes))
                command.Parameters.AddWithValue("@Notes", DBNull.Value);
            else
                command.Parameters.AddWithValue("@Notes", notes);

            command.Parameters.AddWithValue("@PaidFees", paidFees);
            command.Parameters.AddWithValue("@IsActive", isActive);
            command.Parameters.AddWithValue("@IssueReason", issueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    LicenseID = insertedID;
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

            return LicenseID;
        }

        public static bool UpdateLicense(int licenseID, int applicationID, int driverID, int licenseClass, DateTime issueDate,
            DateTime expirationDate, string notes, decimal paidFees, bool isActive, int issueReason, int createdByUserID)
        {
            bool IsUpdated = false;

            SqlConnection connection =
                new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"UPDATE Licenses
                     SET ApplicationID = @ApplicationID,
                         DriverID = @DriverID,
                         LicenseClass = @LicenseClass,
                         IssueDate = @IssueDate,
                         ExpirationDate = @ExpirationDate,
                         Notes = @Notes,
                         PaidFees = @PaidFees,
                         IsActive = @IsActive,
                         IssueReason = @IssueReason,
                         CreatedByUserID = @CreatedByUserID
                     WHERE LicenseID = @LicenseID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", licenseID);
            command.Parameters.AddWithValue("@ApplicationID", applicationID);
            command.Parameters.AddWithValue("@DriverID", driverID);
            command.Parameters.AddWithValue("@LicenseClass", licenseClass);
            command.Parameters.AddWithValue("@IssueDate", issueDate);
            command.Parameters.AddWithValue("@ExpirationDate", expirationDate);

            if (string.IsNullOrEmpty(notes))
                command.Parameters.AddWithValue("@Notes", DBNull.Value);
            else
                command.Parameters.AddWithValue("@Notes", notes);

            command.Parameters.AddWithValue("@PaidFees", paidFees);
            command.Parameters.AddWithValue("@IsActive", isActive);
            command.Parameters.AddWithValue("@IssueReason", issueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

            try
            {
                connection.Open();

                int rowsAffected = command.ExecuteNonQuery();

                IsUpdated = rowsAffected > 0;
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


        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {
            int LicenseID = -1;

            SqlConnection connection =
                new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"SELECT  L.LicenseID FROM Licenses L
                     INNER JOIN Drivers D ON L.DriverID = D.DriverID
                     WHERE D.PersonID = @PersonID
                     AND L.LicenseClass = @LicenseClassID
                     AND L.IsActive = 1";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int ID))
                {
                    LicenseID = ID;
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

            return LicenseID;
        }
        public static DataTable GetDriverLicenses(int DriverID)
        {

            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"SELECT     
                           Licenses.LicenseID,
                           ApplicationID,
		                   LicenseClasses.ClassName, Licenses.IssueDate, 
		                   Licenses.ExpirationDate, Licenses.IsActive
                           FROM Licenses INNER JOIN
                                LicenseClasses ON Licenses.LicenseClass = LicenseClasses.LicenseClassID
                            where DriverID=@DriverID
                            Order By IsActive Desc, ExpirationDate Desc";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID);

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

            return dt;

        }


        public static bool GetLicenseByID(int LicenseID, ref int ApplicationID, ref int DriverID, ref int LicenseClass, ref DateTime IssueDate, ref DateTime ExpirationDate, ref string Notes, ref decimal PaidFees, ref bool IsActive, ref byte IssueReason, ref int CreatedByUserID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"SELECT ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID
                     FROM Licenses
                     WHERE LicenseID = @LicenseID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    ApplicationID = (int)reader["ApplicationID"];
                    DriverID = (int)reader["DriverID"];
                    LicenseClass = (int)reader["LicenseClass"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];

                    if (reader["Notes"] == DBNull.Value)
                        Notes = "";
                    else
                        Notes = (string)reader["Notes"];

                    PaidFees = (decimal)reader["PaidFees"];
                    IsActive = (bool)reader["IsActive"];
                    IssueReason = (byte)reader["IssueReason"];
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

        public static bool DeactiveLicense(int LicenseID)
        {
            bool deactived = false;

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"UPDATE Licenses
                     SET IsActive = 0
                     WHERE LicenseID = @LicenseID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();

                int RowsAffected = command.ExecuteNonQuery();

                deactived = (RowsAffected > 0);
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

            return deactived;
        }

    }
}
