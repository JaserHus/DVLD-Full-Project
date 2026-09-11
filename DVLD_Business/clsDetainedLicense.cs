using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_Business
{
    public class clsDetainedLicense
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode = enMode.AddNew;

        public int DetainID { get; set; }
        public int LicenseID { get; set; }
        public DateTime DetainDate { get; set; }
        public decimal FineFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsReleased { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public int ReleasedByUserID { get; set; }
        private clsUser _CreatedByUserInfo;
        public clsUser CreatedByUserInfo
        {

            get
            {
                if (CreatedByUserID != 0)
                {



                    _CreatedByUserInfo = clsUser.FindUser(ReleasedByUserID);
                        }
                return _CreatedByUserInfo;
            }
        }
        public int ReleaseApplicationID { get; set; }
        private clsApplication _ApplicationInfo;
        public clsApplication ApplicationInfo
        {
            get
            {
                if (ReleaseApplicationID != -1)
                {
                    _ApplicationInfo = clsApplication.GetApplicationByID(ReleaseApplicationID);
                }
                return _ApplicationInfo;
            }
        }
        //? Allow null

        public clsDetainedLicense()
        {
            DetainID = -1;
            LicenseID = -1;
            DetainDate = DateTime.Now;
            FineFees = 0;
            CreatedByUserID = -1;
            IsReleased = false;
            ReleaseDate = null;
            ReleasedByUserID = -1;
            ReleaseApplicationID = -1;

            _Mode = enMode.AddNew;
        }

        private clsDetainedLicense(int detainID, int licenseID, DateTime detainDate, decimal fineFees, int createdByUserID, bool isReleased, DateTime? releaseDate, int releasedByUserID, int releaseApplicationID)
        {
            this.DetainID = detainID;
            this.LicenseID = licenseID;

            this.DetainDate = detainDate;
            this.FineFees = fineFees;
            this.CreatedByUserID = createdByUserID;
            this.IsReleased = isReleased;
            this.ReleaseDate = releaseDate;
            this.ReleasedByUserID = releasedByUserID;
            this.ReleaseApplicationID = releaseApplicationID;


            _Mode = enMode.Update;
        }

        public static bool IsLicenseDetained(int LicenseID)
        {
            return DetainedLicenseData.IsLicenseDetained(LicenseID);
        }

        public static clsDetainedLicense GetDetainedLicense(int licenseID)
        {
            int detainID = -1;
            DateTime detainDate = DateTime.Now;
            decimal fineFees = 0;
            int createdByUserID = -1;
            bool isReleased = false;
            DateTime? releaseDate = null;
            int releasedByUserID = -1;
            int releaseApplicationID = -1;

            if (DetainedLicenseData.GetDetainedLicense(licenseID, ref detainID, ref detainDate, ref fineFees,
                ref createdByUserID, ref isReleased, ref releaseDate, ref releasedByUserID, ref releaseApplicationID))
            {
                return new clsDetainedLicense(detainID, licenseID, detainDate, fineFees, createdByUserID,
                    isReleased, releaseDate, releasedByUserID, releaseApplicationID);
            }

            return null;
        }

        private bool _AddNewDetainedLicense()
        {
            this.DetainID = DetainedLicenseData.AddNewDetainedLicense(this.LicenseID, this.DetainDate, this.FineFees, this.CreatedByUserID);
            return this.DetainID != -1;
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewDetainedLicense())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return false; // no general update,, instead we have   ReleaseLicense()
            }

            return false;
        }

        public bool ReleaseLicense(int releasedByUserID, int ReleaseApplicationID)
        {
            return DetainedLicenseData.ReleaseDetainedLicense(this.DetainID, DateTime.Now, releasedByUserID, ReleaseApplicationID);
        }




        public static DataTable GetAllDetainedLicense()
        {
            return DetainedLicenseData.GetAllDetainedLicense();
        }

    }
}
