using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsLicense
    {
        public enum enMode
        {
            AddNew = 1, Update = 2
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
        public string IssueReasonText
        {
            get
            {
                return GetIssueReasonText(this.IssueReason);
            }
        }
        public clsDetainedLicense DetainedInfo { set; get; }
        public bool IsDetained
        {
            get { return clsDetainedLicense.IsLicenseDetained(this.LicenseID); }
        }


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
            this.LicenseID = licenseID;
           this. ApplicationID = applicationID;
            this.DriverID = driverID;
            this.LicenseClassID = licenseClass;
            this.DriverInfo = clsDriver.GetDriverByID(this.DriverID);
            this.LicenseClassIfo = clsLicenseClasses.FindClassByClassID(this.LicenseClassID);
            this.IssueDate = issueDate;
            this.ExpirationDate = expirationDate;
            this.Notes = notes;
            this.PaidFees = paidFees;
            this.IsActive = isActive;
            this.IssueReason = issueReason;
            this.CreatedByUserID = createdByUserID;
            this.DetainedInfo = clsDetainedLicense.GetDetainedLicense(licenseID);


            _Mode = enMode.Update;
        }


        public static string GetIssueReasonText(enIssueReason IssueReason)
        {

            switch (IssueReason)
            {
                case enIssueReason.FirstTime:
                    return "First Time";
                case enIssueReason.Renew:
                    return "Renew";
                case enIssueReason.DamagedReplacement:
                    return "Replacement for Damaged";
                case enIssueReason.LostReplacement:
                    return "Replacement for Lost";
                default:
                    return "First Time";
            }
        }
        private bool _AddNewLicense()
        {
            this.LicenseID = LicenseDataAccess.AddNewLicense(this.ApplicationID, this.DriverID, this.LicenseClassID, this.IssueDate,
                                            this.ExpirationDate, this.Notes, this.PaidFees, this.IsActive, (byte)this.IssueReason, this.CreatedByUserID
            );

            return this.LicenseID != -1;
        }

        private bool _UpdateLicense()
        {
            return LicenseDataAccess.UpdateLicense(this.LicenseID, this.ApplicationID, this.DriverID, this.LicenseClassID, this.IssueDate,
                this.ExpirationDate, this.Notes, this.PaidFees, this.IsActive, (byte)this.IssueReason, this.CreatedByUserID
            );
        }

        public static bool DoesPersonHasLicnese(int PersonID, int ClassID)
        {
            return LicenseDataAccess.IsPersonHasLicense(PersonID, ClassID) > 0;
        }

        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {
            return LicenseDataAccess.GetActiveLicenseIDByPersonID(PersonID, LicenseClassID);
        }

        public  bool DoesLicenseExpired()
        {
        
            return (this.ExpirationDate < DateTime.Now);

        }
        public static clsLicense Find(int LicenseID)
        {
            int ApplicationID = -1, DriverID = -1, LicenseClass = -1, CreatedByUserID = -1;
            DateTime IssueDate = DateTime.Now, ExpirationDate = DateTime.Now;
            string Notes = "";
            byte IssueReason = 0;
            decimal PaidFees = 0;
            bool IsActive = false;

            if (LicenseDataAccess.GetLicenseByID(LicenseID, ref ApplicationID, ref DriverID, ref LicenseClass, ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees, ref IsActive, ref IssueReason, ref CreatedByUserID))
            {
                return new clsLicense(LicenseID, ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, (enIssueReason)IssueReason, CreatedByUserID);
            }

            return null;
        }
        
        public clsLicense RenewLicense(string note, int createdByUserID)
        {
            clsApplication application = new clsApplication();
            application.PersonID = this.DriverInfo.PersonID;
            application.CreatedByUserID = createdByUserID;
            application.ApplicationDate = DateTime.Now;
            application.ApplicationTypeID = (int)clsApplication.enApplicationType.RenewDrivingLicense;
            application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            application.LastApplicationStatus = DateTime.Now;
            application.Fees = clsApplicationTypes.Find((int)clsApplication.enApplicationType.RenewDrivingLicense).ApplicationFees;

            if(!application.Save())
            {
                return null;
            }

            clsLicense license = new clsLicense();


            license.ApplicationID = application.ApplicationID;
            license.DriverID = this.DriverID;
            license.LicenseClassID = this.LicenseClassID;
            license.IssueDate = DateTime.Now;
            license.ExpirationDate = DateTime.Now.AddYears(this.LicenseClassIfo.ValidityLength);
            license.Notes = note;
            license.PaidFees = this.LicenseClassIfo.Fees;
            license.IsActive = true;
            license.IssueReason = clsLicense.enIssueReason.Renew;
            license.CreatedByUserID = createdByUserID;

            if(!license.Save())
            {
                return null;
            }
            DeactivateCurrentLicense();

            return license;
        }

        public  bool DeactivateCurrentLicense()
        {
            return LicenseDataAccess.DeactiveLicense(this.LicenseID);
        }

<<<<<<< HEAD
=======
        public static DataTable GetDriverLicenses(int DriverID)
        {
            return LicenseDataAccess.GetDriverLicenses(DriverID);
        }

>>>>>>> 5cfb768 (Implment Detain and Release License)
        public clsLicense ReplaceDamagedOrLostLicense(int ApplicationType, clsLicense.enIssueReason issueReason, int createdByUserID)
        {
            clsApplication application = new clsApplication();
            application.PersonID = this.DriverInfo.PersonID;
            application.CreatedByUserID = createdByUserID;
            application.ApplicationDate = DateTime.Now;
            application.ApplicationTypeID = ApplicationType;
            application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            application.LastApplicationStatus = DateTime.Now;
            application.Fees = clsApplicationTypes.Find(ApplicationType).ApplicationFees;

            if (!application.Save())
            {
                return null;
            }

            clsLicense license = new clsLicense();


            license.ApplicationID = application.ApplicationID;
            license.DriverID = this.DriverID;
            license.LicenseClassID = this.LicenseClassID;
            license.IssueDate = DateTime.Now;
            license.ExpirationDate = DateTime.Now.AddYears(this.LicenseClassIfo.ValidityLength);
            license.Notes = this.Notes;
            license.PaidFees = 0; //no fees for replacement 
            license.IsActive = true;
            license.IssueReason = issueReason;
            license.CreatedByUserID = createdByUserID;

            if (!license.Save())
            {
                return null;
            }
            DeactivateCurrentLicense();

            return license;
        }
<<<<<<< HEAD
=======

        public int DetainLicense(decimal FineFees, int createdByUserID)
        {
            clsDetainedLicense Detain = new clsDetainedLicense();
            Detain.LicenseID = this.LicenseID;
            Detain.DetainDate = DateTime.Now;
            Detain.FineFees = FineFees;
            Detain.CreatedByUserID = createdByUserID ;
            if(!Detain.Save())
            {
                return -1;
            }

            return Detain.DetainID;
        }

        public int ReleaseDetainedLicense(int createdByUserID)
        {
          
            clsApplication application = new clsApplication();
            application.PersonID = this.DriverInfo.PersonInfo.PersonID;
            application.CreatedByUserID = CreatedByUserID;
            application.ApplicationDate = DateTime.Now;
            application.ApplicationTypeID = (int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense;
            application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            application.LastApplicationStatus = DateTime.Now;
            application.Fees = clsApplicationTypes.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense).ApplicationFees;
            int releaseApplicationID = -1;

            if (application.Save())
            {

                releaseApplicationID = application.ApplicationID;
            }
            else
                return -1;

            bool success = this.DetainedInfo.ReleaseLicense (createdByUserID, releaseApplicationID);

            if(!success)
                { return -1; }
            return releaseApplicationID;
        }

>>>>>>> 5cfb768 (Implment Detain and Release License)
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
