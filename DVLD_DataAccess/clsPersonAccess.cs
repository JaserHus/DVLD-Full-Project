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
        public static string ConnectionString = "Server =.; Database = DVLD; User Id = sa; Password =123456;";


        public static DataTable GetAllPeople()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionString);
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
                Console.WriteLine("ERROR: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static int ADDNewPerson(string NationalID, string firstName, string secondName, string thirdName
            ,string lastName, DateTime DateOfBirth, int gender, string address, string phoneNumber, string email,int NationalityCountryID, string imagePath)
        {
            int PersonID = -1;
            SqlConnection connection = new SqlConnection(ConnectionString);
            string query = @"INSERT INTO People ([NationalNo],[FirstName],[SecondName] ,[ThirdName],[LastName]
                        ,[DateOfBirth],[Gendor] ,[Address],[Phone] ,[Email] ,[NationalityCountryID] ,[ImagePath])
                        VALUES ( @NationalNo,@FirstName, @SecondName,@ThirdName, @LastName, @DateOfBirth, @Gendor,
                                @Address,@Phone,@Email,@NationalityCountryID, @ImagePath); 
                            SELECT SCOPE_IDENTITY();";

            SqlCommand command =  new SqlCommand(@query, connection);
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


            if (imagePath !="")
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
                Console.WriteLine("ERROR:" + ex.ToString());
            }
            finally
            {
                connection.Close();
            }
            return PersonID;

        }

        public static bool FindPersonByPersonID(int PersonID,ref string  NationalID, ref string firstName, ref string secondName, ref string thirdName
            , ref string lastName, ref DateTime DateOfBirth,ref  int gender,ref  string address, ref string phoneNumber, ref string email, ref int NationalityCountryID, ref string imagePath)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = "SELECT *FROM People WHERE PersonID = @PersonID ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {
                    isFound = true;
                    NationalID = (string)reader["NationalNo"];
                    firstName = (string)reader["FirstName"];
                    secondName = (string)reader["SecondName"];
                    thirdName = (string)reader["ThirdName"];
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
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.ToString());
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

            SqlConnection connection = new SqlConnection(ConnectionString);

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
                //Console.WriteLine( ex.Message);
                throw;
               
            }
            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }


        public static bool DeletePerson(int  personID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(ConnectionString);

            string query = "DELETE People WHERE PersonID = @PersonID";
            
            SqlCommand command =new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", personID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR" + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);

        }

        public static bool isPersonExist(string NationalNo, int PersonID)
        {
            bool isExist = false;
            SqlConnection connection = new SqlConnection(ConnectionString);

            string query =
      @"SELECT Found = 1 FROM People WHERE NationalNo = @NationalNo
                 AND PersonID <> @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                isExist = reader.HasRows;

              reader.Close();
            }

            catch(Exception ex) 
            {
                isExist = false;
                Console.WriteLine("ERROR" + ex.Message);
            }

            finally
            {
                connection.Close();
            }
            return isExist;

        }
    }
}
