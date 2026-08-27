using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsLocalDrivingLicenseApplications
    {
        enum enMode { AddNew = 1, Update = 2 };
        private enMode _Mode;
        public int LocalDrivingLicenseApplicationID { get; set; }
        public int ApplicationID { get; set; }
        public clsApplication ApplicationInfo { get; set; }
        public int LicenseClassID { get; set; }
        public clsLicenseClasses LicenseClassInfo;


        public clsLocalDrivingLicenseApplications()
        {
            this.LocalDrivingLicenseApplicationID = -1;
            this.ApplicationID = -1;
            this.LicenseClassID = -1;
            this.ApplicationInfo = new clsApplication();  // create new Application object, 
            _Mode = enMode.AddNew;


        }

        private clsLocalDrivingLicenseApplications(int lDLApp, int applicationID, int licenseClassID)
        {
            this.LocalDrivingLicenseApplicationID = lDLApp;
            ApplicationID = applicationID;
            ApplicationInfo = clsApplication.GetApplicationByID(this.ApplicationID);
            LicenseClassID = licenseClassID;
            LicenseClassInfo = clsLicenseClasses.FindClassByClassID(this.LicenseClassID);
            _Mode = enMode.Update;
        }

        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            return LocalDrivingLicenseApplicationDataAccess.GetAllLocalDrivingLicenseApplications();
        }

        private bool _ADDNewLocalDrivingLicenseApplication()
        {
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationDataAccess.AddNewLocalDrivingLicenseApplication(this.ApplicationID, this.LicenseClassID);
            return LocalDrivingLicenseApplicationID > 0;
        }

        public static int GetActiveApplicationStatus( int PersonID, int LicenseClassID,  int ApplicationTypeID)
        {
            return LocalDrivingLicenseApplicationDataAccess.GetLocalDrivingLicenseApplicationStatus(PersonID, LicenseClassID,  ApplicationTypeID);  // get the application status.
        }
        private bool _UpdateLocalDrivingLicenseApplication()
        {
            return LocalDrivingLicenseApplicationDataAccess.UpdateLocalDrivingLicenseApplicaiton(this.LocalDrivingLicenseApplicationID, this.LicenseClassID);
        }

        public static clsLocalDrivingLicenseApplications GetLocalDrivingLicenseApplicationsByID(int LocalDrivingLicenseApplicationID)
        {
            int ApplicationID = -1, LicenseClassID = -1;
            if (LocalDrivingLicenseApplicationDataAccess.GetLocalDrivingLicenseApplicationByID(LocalDrivingLicenseApplicationID, ref ApplicationID, ref LicenseClassID))
                return new clsLocalDrivingLicenseApplications(LocalDrivingLicenseApplicationID, ApplicationID, LicenseClassID);
            else
                return null;
        }

        public  bool DeleteLocalDrivingLicenseApplication()
        {
            //first delete Local driving application, if deleted then delete application...

            if (!LocalDrivingLicenseApplicationDataAccess.DeleteLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID))
                return false;
            return ApplicationInfo.DeleteApplication(); 
        }

        public bool CancelLocalDrivingLicenseApplication()
        {
            return ApplicationInfo.Cancel();
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    {

                        if (ApplicationInfo.Save())  // check if the application saved successfully, get its ID and save Local license Application
                        {
                            this.ApplicationID = ApplicationInfo.ApplicationID;
                            if (_ADDNewLocalDrivingLicenseApplication())
                            {
                                _Mode = enMode.Update;
                                return true;
                            }
                        }
                        return false;
                    }
                case enMode.Update:
                    {
                        return _UpdateLocalDrivingLicenseApplication();
                    }

            }
            return false;
        }
        public bool IsLicenseIssued()
        {
            return clsLicenses.DoesPersonHasLicnese(ApplicationInfo.PersonID, LicenseClassID);
        }
        public int GetPassedTestCount()
        {
            return clsTests.GetPassedTestCount(this.LocalDrivingLicenseApplicationID);
        }

        public static bool DoesPassTestType(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestType)
        {
            return clsTestAppointments.IsTestTypeAlreadyPassed(LocalDrivingLicenseApplicationID, (byte)TestType);
        }


    }
}
