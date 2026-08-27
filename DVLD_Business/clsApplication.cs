using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsApplication
    {
        public enum enMode { AddNew = 1, Update = 2 };
        private enMode _Mode = enMode.AddNew;
        public enum enApplicationStatus { New = 1, Canceled = 2, Completed = 3 };
        public string ApplicationStatusTotext
        {
            get
            {
                switch (ApplicationStatus)
                {
                    case enApplicationStatus.New:

                        return "New";

                    case enApplicationStatus.Completed:

                        return "Completed";

                    case enApplicationStatus.Canceled:
                        return "Canceld";
                    default:
                        return "Unkown";


                }
            }
        }
        public enum enApplicationType
        {
            NewLocalDrivingLicense = 1,
            RenewDrivingLicense = 2,
            ReplaceLostedDrivingLicense = 3,
            ReplaceDamagedDrivingLicense = 4,
            ReleaseDetainedDrivingLicsense = 5,
            NewInternationalLicense = 6,
            RetakeTest = 7
        }

        public clsApplicationTypes ApplicationTypeInfo;
        public enApplicationStatus ApplicationStatus { get; set; }


        public int ApplicationTypeID { get; set; }
        public int ApplicationID { get; set; }

        public int PersonID { get; set; }
        public clsPerson PersonInfo {  get; set; }

        public string ApplicantFullName
        {
            get
            {
                return PersonInfo.FullName;
            }
        }

        public int CreatedByUserID { get; set; } // the user who creates this application.
        public clsUser UserInfo { get; set; }

        public DateTime ApplicationDate { get; set; }

        public DateTime LastApplicationStatus { get; set; }
        public decimal Fees { get; set; }

      

        public clsApplication()
        {
            ApplicationID = -1;
            PersonID = -1;
            CreatedByUserID = -1;
            ApplicationDate = DateTime.Now;
            LastApplicationStatus = DateTime.Now;
            Fees = 0;
            _Mode = enMode.AddNew;
            ApplicationStatus = enApplicationStatus.New;


        }

        private clsApplication(int ApplicationID, int PersonID, int UserID, DateTime ApplicationDate, DateTime LastApplicationStatus, int ApplicationTypeID, enApplicationStatus ApplicationStatus, decimal Fees)
        {
            this.ApplicationID = ApplicationID;
            this.PersonID = PersonID;
            this.PersonInfo = clsPerson.FindPerson(PersonID);
            this.CreatedByUserID = UserID;
            this.UserInfo = clsUser.FindUser(UserID);
            this.ApplicationDate = ApplicationDate;
            this.LastApplicationStatus = LastApplicationStatus;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationTypeInfo = clsApplicationTypes.Find(ApplicationTypeID);
            this.ApplicationStatus = ApplicationStatus;
            this.Fees = Fees;
        }



        private bool _AddNewApplication()
        {
            this.ApplicationID = ApplicationDataAccess.AddNewApplication(this.PersonID, this.ApplicationDate, this.ApplicationTypeID, (byte)this.ApplicationStatus, this.LastApplicationStatus, this.Fees, this.CreatedByUserID);
            return ApplicationID > 0;
        }

        public static clsApplication GetApplicationByID(int ApplicationID)
        {
            int PersonID = -1, UserID = -1, ApplicationTypeID = -1;
            byte ApplicationStatus = 0;
            DateTime ApplicationDate = DateTime.Now;
            DateTime LastApplicationStatus = DateTime.Now;
            decimal Fees = 0;

            if (ApplicationDataAccess.GetApplicationByID(ApplicationID, ref PersonID, ref UserID, ref ApplicationDate, ref ApplicationTypeID, ref ApplicationStatus, ref LastApplicationStatus, ref Fees))
                return new clsApplication(ApplicationID, PersonID, UserID, ApplicationDate, LastApplicationStatus, ApplicationTypeID, (clsApplication.enApplicationStatus)ApplicationStatus, Fees);

            else
                return null;
        }

        private bool _UpdateApplication()
        {
            return ApplicationDataAccess.UpdateApplication(this.ApplicationID, (byte)this.ApplicationStatus, this.LastApplicationStatus, this.Fees);
        }
        public bool Cancel()
        {
            return ApplicationDataAccess.UpdateApplicationStatus(this.ApplicationID, (byte)enApplicationStatus.Canceled);
        }

        public bool SetComplete()
        {
            return ApplicationDataAccess.UpdateApplicationStatus(this.ApplicationID, (byte)enApplicationStatus.Completed);
        }
        public  bool DeleteApplication()
        {
            return ApplicationDataAccess.DeleteApplication(ApplicationID);
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewApplication())
                        {
                            _Mode = enMode.Update;
                            return true;

                        }
                        else
                        { return false; }
                    }
                case enMode.Update:
                    return _UpdateApplication();
            }
            return false;
        }
    }
}
