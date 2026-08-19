using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class TestAppointmentData
    {

        public static DataTable LocalDrivingLicenseApplicationTesTAppointments(int LocalDrivingLicenseApplicationID, byte TestTypeID)
        {
            DataTable dtTestList = new DataTable();
            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"SELECT TestAppointmentID,AppointmentDate, PaidFees, IsLocked FROM TestAppointments WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID AND TestTypeID = @TestTypeID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                    dtTestList.Load(reader);
                reader.Close();

            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR" + ex.Message);
            }
            finally { connection.Close(); }
            return dtTestList;
        }

        public static int AddNewTestAppointment(int testTypeID, int locadDrivingLicenseApplicationID, DateTime AppointmentDate, decimal paidFees, int createdByUserID, bool isLocked)
        {
            int AppointmentID = -1;
            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"INSERT INTO TestAppointments (TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked)
                            VALUES (@TestTypeID, @LocalDrivingLicenseApplicationID, @AppointmentDate, @PaidFees, @CreatedByUserID, @IsLocked); SELECT SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestTypeID", testTypeID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", locadDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            command.Parameters.AddWithValue("@PaidFees", paidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);
            command.Parameters.AddWithValue("@IsLocked", isLocked);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    AppointmentID = insertedID;


            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
            }
            finally
            { connection.Close(); }
            return AppointmentID;
        }

        public static bool UpdateTestAppointment(int appointmentID, int testTypeID, int locadDrivingLicenseApplicationID,
                           DateTime appointmentDate, decimal paidFees, int createdByUserID, bool isLocked)
        {
            bool IsUpdated = false;

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"UPDATE TestAppointments
                      SET TestTypeID = @TestTypeID,
                          LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID,
                          AppointmentDate = @AppointmentDate,
                          PaidFees = @PaidFees,
                          CreatedByUserID = @CreatedByUserID,
                          IsLocked = @IsLocked
                      WHERE TestAppointmentID = @TestAppointmentID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", appointmentID);
            command.Parameters.AddWithValue("@TestTypeID", testTypeID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", locadDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@AppointmentDate", appointmentDate);
            command.Parameters.AddWithValue("@PaidFees", paidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);
            command.Parameters.AddWithValue("@IsLocked", isLocked);

            try
            {
                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                IsUpdated = rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return IsUpdated;
        }

        public static int GetActiveAppointmentID(int localDrivingLicenseApplicationID, byte testTypeID)
        {
            int ActiveAppointmentID = -1;

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());


            string query = @"SELECT TOP 1 TestAppointmentID FROM TestAppointments
                      WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID AND TestTypeID = @TestTypeID
                      AND IsLocked = 0";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", testTypeID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int ID))
                {
                    ActiveAppointmentID =ID ;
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

            return ActiveAppointmentID;
        }

        public static bool GetTestAppointmentByID( int TestAppointmentID, ref int TestTypeID, ref int LocalDrivingLicenseApplicationID, ref DateTime AppointmentDate, ref decimal PaidFees, ref int CreatedByUserID, ref bool IsLocked)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"SELECT TestTypeID,LocalDrivingLicenseApplicationID, AppointmentDate,PaidFees, CreatedByUserID,IsLocked
        FROM TestAppointments
        WHERE TestAppointmentID = @TestAppointmentID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    TestTypeID = (byte)reader["TestTypeID"];

                    LocalDrivingLicenseApplicationID = (int)reader["LocalDrivingLicenseApplicationID"];

                    AppointmentDate = (DateTime)reader["AppointmentDate"];

                    PaidFees = (decimal)reader["PaidFees"];

                    CreatedByUserID = (int)reader["CreatedByUserID"];

                    IsLocked = (bool)reader["IsLocked"];
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return IsFound;
        }



    }
}
