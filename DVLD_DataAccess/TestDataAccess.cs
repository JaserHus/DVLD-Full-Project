using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class TestDataAccess
    {

        public static int GetPassedTestCount(int LocalDrivingLicenseApplicationID)

        {
            int passedTest = 0;
            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());
            //this query get the number of passed tests 
            string query = @"  SELECT Count(*) As PassedTest FROM LocalDrivingLicenseApplications L INNER JOIN TestAppointments TA
                         ON L.LocalDrivingLicenseApplicationID = TA.LocalDrivingLicenseApplicationID
                           INNER JOIN  Tests T ON TA.TestAppointmentID = T.TestAppointmentID 
                            WHERE L.LocalDrivingLicenseApplicationID =  @LocalDrivingLicenseApplicationID AND T.TestResult =1;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int count))
                    passedTest = count;

            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return passedTest;
        }
        public static bool UpdateTestResult(int TestAppointmentID, bool testResult, string note, int createdByUserID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());
            string query = @"UPDATE Tests SET TestResult = @TestResult, Notes = @Notes, CreatedByUserID = @CreatedByUserID WHERE TestAppointmentID = @TestAppointmentID ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return rowsAffected > 0;
        }

        public static int AddNewTest(int testAppointmentID, bool testResult, string notes, int createdByUserID)
        {
            int testID = -1;

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"INSERT INTO Tests (TestAppointmentID, TestResult, Notes, CreatedByUserID)
                      VALUES (@TestAppointmentID, @TestResult, @Notes, @CreatedByUserID); SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", testAppointmentID);
            command.Parameters.AddWithValue("@TestResult", testResult);
            if (notes != "")
            {
                command.Parameters.AddWithValue("@Notes", notes);
            }
            else
                command.Parameters.AddWithValue("@Notes", System.DBNull.Value); // if there  is not notes being written, then make it null
            command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    testID = insertedID;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return testID;

        }

        public static int GetTestID(int AppointmentID)
        {
            int TestID = -1;

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"SELECT TestID FROM Tests WHERE TestAppointmentID = @TestAppointmentID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", AppointmentID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null)
                {
                    TestID = Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return TestID;
        }

        public static bool GetTestByID(int testID, ref int TestAppointmentID, ref bool TestResult, ref string Notes, ref int CreatedByUserID)
        {
           bool isFound = false;

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"SELECT TestAppointmentID, TestResult, Notes, CreatedByUserID
                      FROM Tests WHERE TestID = @TestID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestID", testID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    TestAppointmentID = (int)reader["TestAppointmentID"];
                    TestResult = (bool)reader["TestResult"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    if (reader["Notes"] != DBNull.Value)
                    {
                        Notes = (string)reader["Notes"];
                    }
                    else
                        Notes = "";


                }
                else
                    isFound = false;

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

          return isFound;
        }


    }
}
