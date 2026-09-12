using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsInternationalLicense:clsApplication
    {

        public enum enMode { AddNew = 0, Update = 1 };

        private enMode _Mode = enMode.AddNew;

        public int InternationalLicenseID { get; set; }

        public int DriverID { get; set; }
        private clsDriver _Driver;
        public clsDriver DriverInfo
        {
            get
            {
                if (DriverID != -1)
                {
                    _Driver = clsDriver.GetDriverByID(DriverID);
                }
                return _Driver;
            }
        }

        public int IssuedUsingLocalLicenseID { get; set; }
        private clsLicense _IssuedUsingLocalLicenseInfo;
        public clsLicense IssuedUsingLocalLicenseInfo
        {
            get
            {
                if (IssuedUsingLocalLicenseID != -1)
                {
                    _IssuedUsingLocalLicenseInfo = clsLicense.Find(IssuedUsingLocalLicenseID);
                }
                return _IssuedUsingLocalLicenseInfo;
            }
        }

        public DateTime IssueDate { get; set; }

        public DateTime ExpirationDate { get; set; }

        public bool IsActive { get; set; }
    
        public clsInternationalLicense()
        {
            this.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;

            this.InternationalLicenseID = -1;
            this.DriverID = -1;
            this.IssuedUsingLocalLicenseID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;

            this.IsActive = true;

            _Mode = enMode.AddNew;
        }

        private clsInternationalLicense(int applicationID, int ApplicantID, DateTime ApplicationDate, enApplicationStatus ApplicationStatus, DateTime LastStatus,
            int createdByUserID, decimal PaidFees,     int internationalLicenseID, int driverID, int issuedUsingLocalLicenseID, DateTime issueDate, DateTime expirationDate, bool isActive)
        {
            // from base class 
            base.ApplicationID = applicationID;
            base.PersonID = ApplicantID;
            base.ApplicationDate = ApplicationDate;
            base.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;
            base.ApplicationStatus = ApplicationStatus;
            base.LastApplicationStatus = LastStatus;
            base.Fees = PaidFees;
            base.CreatedByUserID = CreatedByUserID;

            this.InternationalLicenseID = internationalLicenseID;

            this.ApplicationID = applicationID;

            this.DriverID = driverID;
            
            this.IssuedUsingLocalLicenseID = issuedUsingLocalLicenseID;
         
            this.IssueDate = issueDate;

            this.ExpirationDate = expirationDate;

            this.IsActive = isActive;
            this.CreatedByUserID = createdByUserID;

           
           

            _Mode = enMode.Update;
        }

        public static clsInternationalLicense Find(int InternationalLicenseID)
        {
            int ApplicationID = -1;
            int DriverID = -1;
            int IssuedUsingLocalLicenseID = -1;
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
            bool IsActive = false;
            int CreatedByUserID = -1;

            if (InternationalLicenseData.GetInternationalLicenseByID(InternationalLicenseID, ref ApplicationID, ref DriverID, ref IssuedUsingLocalLicenseID,
                                                ref IssueDate, ref ExpirationDate, ref IsActive, ref CreatedByUserID))
            {
                clsApplication Application = clsApplication.GetApplicationByID (ApplicationID);
                return new clsInternationalLicense(Application.ApplicationID, Application.PersonID, Application.ApplicationDate, Application.ApplicationStatus, Application.LastApplicationStatus, Application. CreatedByUserID, Application.Fees, InternationalLicenseID, DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive);
            }

            return null;
        }

        public static DataTable GetAllInternationalLicenses()
        {
            return InternationalLicenseData.GetAllInternationalLicenses();
        }

        public static DataTable GetAllLicensesByPersonID(int PersonID)
        {
            return InternationalLicenseData.GetLicensesByPersonID(PersonID);
        }

        private bool _AddNewInternationalLicense()
        {
            InternationalLicenseID = InternationalLicenseData.AddNewInternationalLicense(ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID);

            return InternationalLicenseID != -1;
        }

        private bool _UpdateInternationalLicense()
        {
            return InternationalLicenseData.UpdateInternationalLicense(InternationalLicenseID, ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID);
        }
        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {
            return InternationalLicenseData.GetActiveInternationalLicenseIDByDriverID(DriverID);
        }

        public static DataTable GetInternationalLicensesByDriverID(int DriverID)
        {
            return InternationalLicenseData.GetInternationalLicensesByDriverID(DriverID);
        }
        public bool Save()
        {
            base.Mode = (clsApplication.enMode)Mode;
            if (!base.Save())
                return false;
            switch (_Mode)
            {
                case enMode.AddNew:

                    if (_AddNewInternationalLicense())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }

                    return false;


                case enMode.Update:

                    return _UpdateInternationalLicense();
            }

            return false;
        }


    }
}
