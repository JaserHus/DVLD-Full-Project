using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsTestAppointments
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode;
        public int TestAppointmentID { get; set; }
        public clsTestType.enTestType TestTypeID { get; set; }
        clsTestType TestTypeInfo {  get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public clsLocalDrivingLicenseApplications LocalDrivingLicenseApplication;
        public DateTime AppointmentDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsLocked { get; set; }
        public int RetakeTestApplicationID { get; set; }
        public clsApplication RetakeTestApplicationInfo {  get; set; }
        public int TestID
        {
            get { return clsTests.GetTestID(TestAppointmentID); }
        }


        public clsTestAppointments()
        {
            TestAppointmentID = -1;
            TestTypeID = 0;
            LocalDrivingLicenseApplicationID = -1;
            AppointmentDate = DateTime.Now;
            PaidFees = 0;
            CreatedByUserID = -1;
            IsLocked = false;
            this.RetakeTestApplicationID = -1;
            Mode = enMode.AddNew;
        }

        public clsTestAppointments(int testAppointmentID, byte testTypeID, int localDrivingLicenseApplicationID,
        DateTime appointmentDate, decimal paidFees, int createdByUserID, bool isLocked, int retakeTestApplicationID)
        {
            this.TestAppointmentID = testAppointmentID;
            this.TestTypeID =(clsTestType.enTestType) testTypeID;
            this.TestTypeInfo = clsTestType.FindTestTypeByID((clsTestType.enTestType)testTypeID);
            this.LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplications.GetLocalDrivingLicenseApplicationsByID(localDrivingLicenseApplicationID);
            this.AppointmentDate = appointmentDate;
            this.PaidFees = paidFees;
            this.CreatedByUserID = createdByUserID;
            this.IsLocked = isLocked;
            this.RetakeTestApplicationID = retakeTestApplicationID;
           
            if (RetakeTestApplicationID == -1)
            {
                RetakeTestApplicationInfo = null;
            }
            else
            {
                RetakeTestApplicationInfo = clsApplication.GetApplicationByID(RetakeTestApplicationID);
            }
            
            Mode = enMode.Update;
        }

        public  DataTable GetApplicationTestAppointmentPerTestType( clsTestType.enTestType testType)
        {
            return TestAppointmentData.GetApplicationTestAppointmentPerTestType(this.LocalDrivingLicenseApplicationID, (byte)testType);
        }


        public static DataTable GetApplicationTestAppointmentsPerTestType(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID)
        {
            return TestAppointmentData.GetApplicationTestAppointmentPerTestType(LocalDrivingLicenseApplicationID, (byte)TestTypeID);

        }


        public static DataTable GetAllTestAppointments()
        {
            return TestAppointmentData.GetAllTestAppointments();
        }


        private bool _AddNewTestAppointment()
        {
            this.TestAppointmentID = TestAppointmentData.AddNewTestAppointment((byte)this.TestTypeID, this.LocalDrivingLicenseApplicationID, this.AppointmentDate, this.PaidFees, this.CreatedByUserID,this.IsLocked, this.RetakeTestApplicationID);

            return this.TestAppointmentID != -1;
        }

        private bool _UpdateTestAppointment()
        {
            return TestAppointmentData.UpdateTestAppointment(this.TestAppointmentID, (byte)this.TestTypeID, this.LocalDrivingLicenseApplicationID, this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.IsLocked, this.RetakeTestApplicationID);
        }

        public static clsTestAppointments GetTestAppointmentByID(int TestAppointmentID)
        {
            byte TestTypeID = 0;
            int LocalDrivingLicenseApplicationID = -1, RetakeTestApplicationID = -1;
            DateTime AppointmentDate = DateTime.Now;
            decimal PaidFees = 0;
            int CreatedByUserID = -1;
            bool IsLocked = false;

            if (TestAppointmentData.GetTestAppointmentByID(TestAppointmentID, ref TestTypeID, ref LocalDrivingLicenseApplicationID, ref AppointmentDate, ref PaidFees, ref CreatedByUserID, ref IsLocked, ref RetakeTestApplicationID))
            {
                return new clsTestAppointments(TestAppointmentID, (byte)TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID);
            }

            return null;
        }

        public static  clsTestAppointments GetLastTestAppointment(int LocalDrivingLicenseApplicationID, byte TestTypeID)
        {
            
            int TestAppointmentID = -1, RetakeTestApplicationID = -1;
            DateTime AppointmentDate = DateTime.Now;
            decimal PaidFees = 0;
            int CreatedByUserID = -1;
            bool IsLocked = false;

            if (TestAppointmentData.GetLastTestAppointment (LocalDrivingLicenseApplicationID, TestTypeID,   ref TestAppointmentID, ref AppointmentDate, ref PaidFees, ref CreatedByUserID, ref IsLocked, ref RetakeTestApplicationID))
            {
                return new clsTestAppointments(TestAppointmentID, (byte)TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID);
            }

            return null;
        }

        public static bool IsThereAnAactiveTestAppointment(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID)
        {
            return (GetActiveAppointmentID(LocalDrivingLicenseApplicationID, (byte) TestTypeID) > 0);
        }
        public static int GetActiveAppointmentID(int LocalDrivingLicenseApplicationID, byte TestTypeID)
        {
            return TestAppointmentData.GetActiveAppointmentID( LocalDrivingLicenseApplicationID,TestTypeID);
        }

        public static bool IsTestTypeAlreadyPassed(int localDrivingLicenseApplicationID, byte testTypeID)
        {
            return TestAppointmentData.IsTestTypeAlreadyPassed(localDrivingLicenseApplicationID, testTypeID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewTestAppointment())
                        {
                            Mode = enMode.Update;
                            return true;
                        }
                        return false;
                    }

                case enMode.Update:

                    return _UpdateTestAppointment();
            }

            return false;
        }

        public static int GetTotalTrailsForTestType(int LocalDrivingLicenseApplicationID, byte TestType)
        {
            return TestAppointmentData.GetTotalTrialsForTestType(LocalDrivingLicenseApplicationID, TestType);
        }

        public static bool HasTakenTestType(int localDrivingLicenseApplicationID, byte testTypeID)
        {
            return TestAppointmentData.HasTakenTestType(localDrivingLicenseApplicationID,testTypeID);
        }
    }
}
