using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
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
        public clsTestAppointments TestAppointmentInfo { get; set; } 
        public bool TestResult { get; set; }
        public string Notes {  get; set; }
        public int CreatedByUserID { get; set; }


        public clsTests()
        {
            TestID = -1;
            TestAppointmentID = -1;
            TestResult = false;
            Notes = "";
            CreatedByUserID = -1;
            Mode = enMode.AddNew;
        }

        private clsTests(int testID, int testAppointmentID, bool testResult,  string note, int createdByUserID)
        {
            TestID = testID;

            TestAppointmentID = testAppointmentID;

            TestAppointmentInfo = clsTestAppointments.GetTestAppointmentByID(TestAppointmentID);

            TestResult = testResult;

            Notes = note;

            CreatedByUserID = createdByUserID;

            Mode = enMode.Update;
        }

        public static DataTable GetAllTests()
        {
            return TestDataAccess.GetAllTests();
        }
        public static int GetPassedTestCount(int LocalDrivingLicenseTestID)
        {
            return TestDataAccess.GetPassedTestCount(LocalDrivingLicenseTestID);
        }

        public static bool PassedAllTests(int LocalDrivingLicenseTestID)
        {
            return (GetPassedTestCount(LocalDrivingLicenseTestID) == 3);
        }
        private  bool _AddNewTest ()
        {
            this.TestID = TestDataAccess.AddNewTest(this.TestAppointmentID, this.TestResult, this.Notes, this.CreatedByUserID);
            return TestID > 0;
        }

        private bool _UpdateTest()
        {
            return TestDataAccess.UpdateTest(this.TestID, this.TestAppointmentID, this.TestResult, this.Notes, this.CreatedByUserID);
        }


        public static clsTests GetTestByID(int testID)
        {
            int   TestAppointmentID = -1, CreatedByUserID = -1;
            bool TestResult = false;
            string Note = "";
            CreatedByUserID = -1;

            if (TestDataAccess.GetTestByID(testID, ref TestAppointmentID, ref TestResult, ref Note, ref CreatedByUserID))
            {
                return new clsTests(testID, TestAppointmentID, TestResult, Note, CreatedByUserID);
            }
            else
                return null;
        }

        public static int GetTestID (int testAppointmentID)
        {
            return TestDataAccess.GetTestID(testAppointmentID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTest())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateTest();
            }

            return false;
        }
    }
}
