using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class LicenseClassDataAccess
    {

        public static DataTable GetAllLicenseClasses()
        {
            DataTable dtLicenseClass = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"SELECT * FROM LicenseClasses;";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                    dtLicenseClass.Load(reader);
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
            return dtLicenseClass;
        }

        public static bool FindLicenseClassByName(ref int LicenseClassID, string className, ref string Description,ref byte MinAllowedAge, ref byte ValidityLength, ref decimal Fees)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @" SELECT * FROM LicenseClasses WHERE ClassName = @className; ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@className", className);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                     isFound = true;
                    LicenseClassID = (int)reader["LicenseClassID"];
                    Description = (string)reader["ClassDescription"];
                    MinAllowedAge = (byte)reader["MinimumAllowedAge"];
                    ValidityLength = (byte)reader["DefaultValidityLength"];
                    Fees = (decimal)reader["ClassFees"];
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
            return isFound;
        }

        public static bool FindLicenseClassByID(int LicenseClassID, ref string className, ref string Description, ref byte MinAllowedAge, ref byte ValidityLength, ref decimal Fees)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @" SELECT * FROM LicenseClasses WHERE LicenseClassID = @LicenseClassID; ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    className = (string)reader["ClassName"];
                    Description = (string)reader["ClassDescription"];
                    MinAllowedAge = (byte)reader["MinimumAllowedAge"];
                    ValidityLength = (byte)reader["DefaultValidityLength"];
                    Fees = (decimal)reader["ClassFees"];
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
            return isFound;
        }

    }
}
