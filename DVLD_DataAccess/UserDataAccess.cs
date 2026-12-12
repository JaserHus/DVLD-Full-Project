using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DVLD_DataAccess
{
    public class UserDataAccess
    {

        public static DataTable GetAllUsers()
        {
            DataTable dtUsers = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"SELECT   U.UserID,   U.PersonID,   P.FirstName + ' ' +  P.SecondName + ' ' +   P.ThirdName + ' ' +   P.LastName AS FullName,   U.UserName, +
                   U.IsActive FROM Users U INNER JOIN People P ON U.PersonID = P.PersonID ";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dtUsers.Load(reader);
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
            return dtUsers;
        }

        public static int AddNewUser(int PersonID, string UserName, string Password, bool isActive)
        {
            int UserID = -1;

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"INSERT INTO Users (PersonID, UserName, Password, IsActive) 
                             VALUES (@PersonID, @UserName, @Password, @IsActive);
                             SELECT SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", isActive);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                    UserID = InsertedID;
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
            return UserID;
        }
        public static bool UpdateUser(int UserID, int PersonID, string UserName, string Password, bool isActive)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());
            string query = @"UPDATE Users SET PersonID = @PersonID, UserName = @UserName, Password = @Password, IsActive = @IsActive WHERE UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", isActive);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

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
            return (rowsAffected > 0);
        }

        public static bool DeleteUser(int UserID)
        {
            int rowsAffected = 0;
            bool isDeleted = false;
            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());
            string query = @"DELETE FROM Users WHERE UserID = @UserID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
                isDeleted = rowsAffected > 0;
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
            return isDeleted;
        }

        public static bool FindUserByUserID(int UserID, ref int PersonID, ref string UserName, ref string Password, ref bool IsActive)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());
            string query = @" SELECT * FROM Users WHERE UserID = @UserID;";
            SqlCommand command = new SqlCommand(query, Connection);

            command.Parameters.AddWithValue("UserID", UserID);

            try
            {
                Connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];


                }
                else
                    isFound = false;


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
                Connection.Close();
            }
            return isFound;
        }

        public static bool FindUserByUserName(ref int UserID, ref int PersonID, string UserName, ref string Password, ref bool IsActive)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());
            string query = @" SELECT * FROM Users WHERE UserName = @UserName;";
            SqlCommand command = new SqlCommand(query, Connection);

            command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                Connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];


                }
                else
                    isFound = false;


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
                Connection.Close();
            }
            return isFound;
        }

        //this method will be used to check if the person is already exist as user
        public static bool IsUserExistByPersonID(int PersonID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = "SELECT found = 1 FROM  Users WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isFound = reader.HasRows;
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


        //this method will be used to check if the username was taken
        public static bool IsUserExistByUserName(string UserName)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = "SELECT found = 1 FROM  Users WHERE UserName = @UserName";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isFound = reader.HasRows;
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

        public static bool IsUserExistByUserName(string UserName, int UserID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = "SELECT * FROM Users WHERE UserName = @UserName AND UserID <> @UserID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isFound = reader.HasRows;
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

        public static bool ChangePassword(int UserID, string NewPassword)
        {
            int rowAffected = 0;
            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = "UPDATE Users SET Password = @NewPassword WHERE UserID = @UserID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NewPassword", NewPassword);
            command.Parameters.AddWithValue("@UserID", UserID);


            try
            {
                connection.Open();
                rowAffected = command.ExecuteNonQuery();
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

            return (rowAffected > 0);

        }

    }

}


