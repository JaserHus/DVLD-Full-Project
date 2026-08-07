using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class LocalDrivingLicenseApplicationDataAccess
    {

        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            DataTable dtLocalDrivingLicenseApplications = new DataTable();
            SqlConnection connection = new SqlConnection(ConnectionWithDatabase.ConnectionString());

            string query = @"SELECT *FROM LocalDrivingLicenseApplications_View;";
            SqlCommand command = new  SqlCommand (query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if(reader.HasRows)
                {
                    dtLocalDrivingLicenseApplications.Load(reader);
                }

                reader.Close();
            }

            catch (Exception ex)
            {
                Console.WriteLine (ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dtLocalDrivingLicenseApplications;
        }


    }
}
