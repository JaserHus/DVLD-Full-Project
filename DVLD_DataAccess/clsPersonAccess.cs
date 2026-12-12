using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsPersonAccess
    {


        public static DataTable GetAllPeople()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());
            string query = @"SELECT  p.PersonID, p.NationalNo, p.FirstName, p.SecondName, p.ThirdName, p.LastName,
                            CASE WHEN p.Gendor = 1 THEN 'Male'
                            ELSE 'Female' END AS Gender,
                               p.DateOfBirth,c.CountryName, p.Phone, p.Email
                                FROM People p inner join Countries c
                                  on p.NationalityCountryID = c.CountryID";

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

        public static int ADDNewPerson(string NationalID, string firstName, string secondName, string thirdName
            , string lastName, DateTime DateOfBirth, int gender, string address, string phoneNumber, string email, int NationalityCountryID, string imagePath)
        {
            int PersonID = -1;
            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());
            string query = @"INSERT INTO People ([NationalNo],[FirstName],[SecondName] ,[ThirdName],[LastName]
                        ,[DateOfBirth],[Gendor] ,[Address],[Phone] ,[Email] ,[NationalityCountryID] ,[ImagePath])
                        VALUES ( @NationalNo,@FirstName, @SecondName,@ThirdName, @LastName, @DateOfBirth, @Gendor,
                                @Address,@Phone,@Email,@NationalityCountryID, @ImagePath); 
                            SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(@query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalID);
            command.Parameters.AddWithValue("@FirstName", firstName);
            command.Parameters.AddWithValue("@SecondName", secondName);
            command.Parameters.AddWithValue("@ThirdName", thirdName);
            command.Parameters.AddWithValue("@LastName", lastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", gender);
            command.Parameters.AddWithValue("@Address", address);
            command.Parameters.AddWithValue("@Phone", phoneNumber);

            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

            if (email != "")
                command.Parameters.AddWithValue("@Email", email);
            else
                command.Parameters.AddWithValue("@Email", System.DBNull.Value);


            if (imagePath != "")
                command.Parameters.AddWithValue("@ImagePath", imagePath);
            else
                command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);


            try
            {
                connection.Open();
                object result = command.ExecuteScalar();



                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    PersonID = insertedID;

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
            return PersonID;

        }

        public static bool FindPersonByPersonID(int PersonID, ref string NationalID, ref string firstName, ref string secondName, ref string thirdName
            , ref string lastName, ref DateTime DateOfBirth, ref int gender, ref string address, ref string phoneNumber, ref string email, ref int NationalityCountryID, ref string imagePath)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = "SELECT *FROM People WHERE PersonID = @PersonID ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    NationalID = (string)reader["NationalNo"];
                    firstName = (string)reader["FirstName"];
                    secondName = (string)reader["SecondName"];

                    if (reader["ThirdName"] != DBNull.Value)
                    {
                        thirdName = (string)reader["ThirdName"];
                    }
                    else
                    {
                        thirdName = "";
                    }

                    lastName = (string)reader["LastName"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    gender = Convert.ToInt32(reader["Gendor"]);
                    address = (string)reader["Address"];
                    phoneNumber = (string)reader["Phone"];


                    if (reader["Email"] != DBNull.Value)
                        email = (string)reader["Email"];
                    else
                        email = "";

                    NationalityCountryID = Convert.ToInt32(reader["NationalityCountryID"]);

                    if (reader["ImagePath"] != DBNull.Value)
                        imagePath = (string)reader["ImagePath"];
                    else
                        imagePath = "";

                }
                else
                {
                    // The record was not found
                    isFound = false;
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


        public static bool FindPersonInfoByNationalNo(string NationalNo, ref int PersonID, ref string FirstName, ref string SecondName,
        ref string ThirdName, ref string LastName, ref DateTime DateOfBirth,
         ref int Gendor, ref string Address, ref string Phone, ref string Email,
         ref int NationalityCountryID, ref string ImagePath)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = "SELECT * FROM People WHERE NationalNo = @NationalNo";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found
                    isFound = true;

                    PersonID = (int)reader["PersonID"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];


                    if (reader["ThirdName"] != DBNull.Value)
                    {
                        ThirdName = (string)reader["ThirdName"];
                    }
                    else
                    {
                        ThirdName = "";
                    }

                    LastName = (string)reader["LastName"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gendor = (byte)reader["Gendor"];
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];

                    //Email: allows null in database so we should handle null
                    if (reader["Email"] != DBNull.Value)
                    {
                        Email = (string)reader["Email"];
                    }
                    else
                    {
                        Email = "";
                    }

                    NationalityCountryID = (int)reader["NationalityCountryID"];

                    //ImagePath: allows null in database so we should handle null
                    if (reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePath = (string)reader["ImagePath"];
                    }
                    else
                    {
                        ImagePath = "";
                    }

                }
                else
                {
                    // The record was not found
                    isFound = false;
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
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }
        public static bool UpdatePerson(int PersonID, string NationalNo, string firstName, string secondName, string thirdName
            , string lastName, DateTime DateOfBirth, int gender, string address, string phoneNumber, string email, int NationalityCountryID, string imagePath)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"UPDATE People
                     SET NationalNo = @NationalNo, FirstName = @FirstName,SecondName = @SecondName, ThirdName = @ThirdName,
                      LastName = @LastName, DateOfBirth = @DateOfBirth, Gendor = @Gender, Address = @Address,Phone = @Phone, Email = @Email,
                      NationalityCountryID = @NationalityCountryID, ImagePath = @ImagePath
                     WHERE PersonID = @PersonID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", firstName);
            command.Parameters.AddWithValue("@SecondName", secondName);
            command.Parameters.AddWithValue("@ThirdName", thirdName);
            command.Parameters.AddWithValue("@LastName", lastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gender", gender);
            command.Parameters.AddWithValue("@Address", address);
            command.Parameters.AddWithValue("@Phone", phoneNumber);
            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

            if (email != "")
                command.Parameters.AddWithValue("@Email", email);
            else
                command.Parameters.AddWithValue("@Email", System.DBNull.Value);


            if (imagePath != "")
                command.Parameters.AddWithValue("@ImagePath", imagePath);
            else
                command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);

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


        public static bool DeletePerson(int personID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = "DELETE People WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", personID);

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

        public static bool isPersonExist(string NationalNo)
        {
            bool isExist = false;
            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"SELECT Found = 1 FROM People WHERE NationalNo = @NationalNo";


            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NationalNo", NationalNo);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                isExist = reader.HasRows;

                reader.Close();
            }

            catch (Exception ex)
            {
                isExist = false;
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
            return isExist;

        }
    }
}
