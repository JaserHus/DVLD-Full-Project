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
            return clsLicense.DoesPersonHasLicnese(ApplicationInfo.PersonID, LicenseClassID);
        }
        public int GetPassedTestCount()
        {
            return clsTests.GetPassedTestCount(this.LocalDrivingLicenseApplicationID);
        }

        public static bool DoesPassTestType(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestType)
        {
            return clsTestAppointments.IsTestTypeAlreadyPassed(LocalDrivingLicenseApplicationID, (byte)TestType);
        }
        public int IssueLicenseForTheFirstTime(string notes, int createdByUserID)
        {
            int DriverID = -1;
            clsDriver Driver = clsDriver.GetDriverByPersonID(this.ApplicationInfo.PersonID);

            if(Driver == null)
            {
                Driver = new clsDriver();
                Driver.PersonID = this.ApplicationInfo.PersonID;
                Driver.CreatedByUserID = createdByUserID;
                Driver.CreatedDate = DateTime.Now;
                if (Driver.Save())
                {
                    DriverID = Driver.DriverID;
                }
                else
                    return -1;

            }
            else
            {
                DriverID = Driver.DriverID;
            }

            //Now create New License 

           clsLicense license = new clsLicense();
            license.ApplicationID = this.ApplicationID;
            license.DriverID = DriverID;
            license.LicenseClassID = this.LicenseClassID;
            license.IssueDate = DateTime.Now;
            license.ExpirationDate = DateTime.Now.AddYears(this.LicenseClassInfo.ValidityLength);
            license.PaidFees = this.LicenseClassInfo.Fees;
            license.IsActive = true;
            license.IssueReason = clsLicense.enIssueReason.FirstTime;
            license.CreatedByUserID = createdByUserID;
            license.Notes = notes;

            if(license.Save())
            {
                this.ApplicationInfo.SetComplete();
                return license.LicenseID;
            }


            return -1;
       
        }

        public int GetActiveLicenses()
        {
            return clsLicense.GetActiveLicenseIDByPersonID(this.ApplicationInfo.PersonID, this.LicenseClassID);
        }

    }
}
