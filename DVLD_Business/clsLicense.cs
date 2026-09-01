using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public  class clsLicense
    {
        public enum enMode
        {
            AddNew = 1,Update = 2
        }

        private enMode _Mode = enMode.AddNew;
        public enum enIssueReason { FirstTime = 1, Renew = 2, DamagedReplacement = 3, LostReplacement = 4 }
      
        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public clsDriver DriverInfo;
        public int LicenseClassID { get; set; }
        public clsLicenseClasses LicenseClassIfo;
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public decimal PaidFees { get; set; }
        public bool IsActive { get; set; }
        public int CreatedByUserID { get; set; }
        public enIssueReason IssueReason { set; get; }



        public clsLicense()
        {
            LicenseID = -1;
            ApplicationID = -1;
            DriverID = -1;
            LicenseClassID = -1;
            IssueDate = DateTime.Now;
            ExpirationDate = DateTime.Now;
            Notes = "";
            PaidFees = 0;
            IsActive = true;
            CreatedByUserID = -1;
            IssueReason = enIssueReason.FirstTime;
            _Mode = enMode.AddNew;
        }


        public clsLicense(int licenseID, int applicationID, int driverID, int licenseClass, DateTime issueDate, DateTime expirationDate, string notes, decimal paidFees, bool isActive, enIssueReason issueReason, int createdByUserID)
        {
            LicenseID = licenseID;
            ApplicationID = applicationID;
            DriverID = driverID;
            LicenseClassID = licenseClass;
            this.DriverInfo = clsDriver.GetDriverByID(this.DriverID);
            this.LicenseClassIfo = clsLicenseClasses.FindClassByClassID(this.LicenseClassID);
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            Notes = notes;
            PaidFees = paidFees;
            IsActive = isActive;
            IssueReason = issueReason;
            CreatedByUserID = createdByUserID;

            _Mode = enMode.Update;
        }

        private bool _AddNewLicense()
        {
            this.LicenseID = LicensesDataAccess.AddNewLicense( this.ApplicationID,this.DriverID,this.LicenseClassID,this.IssueDate,
                                            this.ExpirationDate,this.Notes,this.PaidFees,this.IsActive,(byte)this.IssueReason,this.CreatedByUserID
            );

            return this.LicenseID != -1;
        }

        private bool _UpdateLicense()
        {
            return LicensesDataAccess.UpdateLicense(this.LicenseID,this.ApplicationID,this.DriverID,this.LicenseClassID,this.IssueDate,
                this.ExpirationDate,this.Notes,this.PaidFees,this.IsActive,(byte)this.IssueReason,this.CreatedByUserID
            );
        }

        public static bool DoesPersonHasLicnese(int PersonID, int ClassID)
        {
            return LicensesDataAccess.IsPersonHasLicense(PersonID, ClassID) > 0;
        }

        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {
            return LicensesDataAccess.GetActiveLicenseIDByPersonID(PersonID, LicenseClassID);
        }
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewLicense())
                        {
                            _Mode = enMode.Update;
                            return true;
                        }

                        return false;
                    }

                case enMode.Update:
                    return _UpdateLicense();
            }

            return false;
        }
    }
}
