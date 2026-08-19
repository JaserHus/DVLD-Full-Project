using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsTests
    {
        public enum enMode { AddNew = 1, Update = 2};
        public enMode Mode;
       public int TestID { get; set; }
        public int TestAppointmentID {  get; set; }
        clsTestAppointments TestAppointments; 
        public bool TestResult { get; set; }
        public string Note {  get; set; }
        public int CreatedByUserID { get; set; }


        public clsTests()
        {
            TestID = -1;
            TestAppointmentID = -1;
            TestResult = false;
            Note = "";
            CreatedByUserID = -1;
            Mode = enMode.AddNew;
        }

        private clsTests(int testID, int testAppointmentID, bool testResult,  string note, int createdByUserID)
        {
            TestID = testID;

            TestAppointmentID = testAppointmentID;

            TestAppointments = clsTestAppointments.GetTestAppointmentByID(TestAppointmentID);

            TestResult = testResult;

            Note = note;

            CreatedByUserID = createdByUserID;

            Mode = enMode.Update;
        }
        public static int GetPassedTestCount(int LocalDrivingLicenseTestID)
        {
            return TestDataAccess.GetPassedTestCount(LocalDrivingLicenseTestID);
        }


    }
}
