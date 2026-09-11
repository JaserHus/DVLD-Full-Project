using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsDriver
    {
        public enum enMode
        {
            AddNew = 0, Update = 1
        }

        private enMode _Mode = enMode.AddNew;

        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }

        public clsPerson PersonInfo { get; set; }
        public clsUser CreatedByUserInfo { get; set; }


        public clsDriver()
        {
            DriverID = -1;
            PersonID = -1;
            CreatedByUserID = -1;
            CreatedDate = DateTime.Now;

            _Mode = enMode.AddNew;
        }


        private clsDriver(int driverID,int personID, int createdByUserID, DateTime createdDate)
        {
            DriverID = driverID;
            PersonID = personID;
            CreatedByUserID = createdByUserID;
            CreatedDate = createdDate;

            PersonInfo = clsPerson.FindPerson(personID);
            CreatedByUserInfo = clsUser.FindUser(createdByUserID);

            _Mode = enMode.Update;
        }


        public static DataTable GetAllDrivers()
        {
            return DriverData.GetAllDrivers();
        }

        private bool _AddNewDriver()
        {
            this.DriverID = DriverData.AddNewDriver(this.PersonID,this.CreatedByUserID,this.CreatedDate);

            return this.DriverID != -1;
        }


        private bool _UpdateDriver()
        {
            return DriverData.UpdateDriver(this.DriverID,this.PersonID,this.CreatedByUserID,this.CreatedDate);
        }


        public static clsDriver GetDriverByID(int DriverID)
        {
            int PersonID = -1;
            int CreatedByUserID = -1;
            DateTime CreatedDate = DateTime.Now;

            if (DriverData.GetDriverByID(DriverID,ref PersonID,ref CreatedByUserID,ref CreatedDate))
            {
                return new clsDriver(DriverID,PersonID,CreatedByUserID,CreatedDate);
            }

            return null;
        }


        public static clsDriver GetDriverByPersonID(int PersonID)
        {
            int DriverID = -1;
            int CreatedByUserID = -1;
            DateTime CreatedDate = DateTime.Now;

            if (DriverData.GetDriverByPersonID(PersonID,ref DriverID,ref CreatedByUserID,ref CreatedDate))
            {
                return new clsDriver( DriverID,PersonID,CreatedByUserID,CreatedDate);
            }

            return null;
        }


        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewDriver())
                        {
                            _Mode = enMode.Update;
                            return true;
                        }

                        return false;
                    }

                case enMode.Update:
                    return _UpdateDriver();
            }

            return false;
        }
    }
}
