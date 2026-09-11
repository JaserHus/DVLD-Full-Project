using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsInternationalLicense
    {

        public enum enMode { AddNew = 0, Update = 1 };

        private enMode _Mode = enMode.AddNew;


        public int InternationalLicenseID { get; set; }

        public int ApplicationID { get; set; }

        public clsApplication ApplicationInfo { get; set; }

        public int DriverID { get; set; }

        public clsDriver DriverInfo { get; set; }

        public int IssuedUsingLocalLicenseID { get; set; }

        public clsLicense IssuedUsingLocalLicenseInfo { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime ExpirationDate { get; set; }

        public bool IsActive { get; set; }

        public int CreatedByUserID { get; set; }

        public clsUser CreatedByUserInfo { get; set; }

        public clsInternationalLicense()
        {
            InternationalLicenseID = -1;

            ApplicationID = -1;

            DriverID = -1;

            IssuedUsingLocalLicenseID = -1;

            IssueDate = DateTime.Now;

            ExpirationDate = DateTime.Now;

            IsActive = true;

            CreatedByUserID = -1;

            _Mode = enMode.AddNew;
        }

        private clsInternationalLicense(int internationalLicenseID, int applicationID, int driverID, int issuedUsingLocalLicenseID, DateTime issueDate, DateTime expirationDate, bool isActive, int createdByUserID)
        {
            this.InternationalLicenseID = internationalLicenseID;

            this.ApplicationID = applicationID;
            this.ApplicationInfo = clsApplication.GetApplicationByID(ApplicationID);

            this.DriverID = driverID;
            this.DriverInfo = clsDriver.GetDriverByID(DriverID);

            this.IssuedUsingLocalLicenseID = issuedUsingLocalLicenseID;
            this.IssuedUsingLocalLicenseInfo = clsLicense.Find(IssuedUsingLocalLicenseID);

            this.IssueDate = issueDate;

            this.ExpirationDate = expirationDate;

            this.IsActive = isActive;

            this.CreatedByUserID = createdByUserID;
            this.CreatedByUserInfo = clsUser.FindUser(createdByUserID);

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
                return new clsInternationalLicense(InternationalLicenseID, ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID);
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
            return InternationalLicenseData.UpdateInternationalLicense( InternationalLicenseID,  ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID);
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
