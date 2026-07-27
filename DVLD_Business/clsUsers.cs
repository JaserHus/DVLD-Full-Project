using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using DVLD_DataAccess;

namespace DVLD_Business
{
    public class clsUsers
    {

        public enum enMode { AddNew = 0, Update = 1 };
    private enMode _Mode = enMode.AddNew;

        public int PersonID { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }

        public clsUsers()
        {

            this.PersonID = -1;
            this.UserID = -1;
            this.UserName = "";
            this.Password = "";
            this.IsActive = false;
            _Mode = enMode.AddNew;
        }


        private clsUsers(int personID, int UserID, string userName, string password, bool isActive)
        {


            this.PersonID = personID;
            this.UserID = UserID;
            this.UserName = userName;
            this.Password = password;
            this.IsActive = isActive;
            _Mode = enMode.Update;
        }

        public static DataTable GetAllUsers()
        {
            return UserDataAccess.GetAllUsers();

        }

        private bool _AddNewUser()
        {
            this.UserID = UserDataAccess.AddNewUser(this.PersonID, this.UserName, this.Password, this.IsActive);
            return (UserID != -1);


        }

        private bool _UpdateUSer()
        {
            return UserDataAccess.UpdateUser(this.UserID, this.PersonID, this.UserName, this.Password, this.IsActive);
        }

        public  bool Save()
        {
            switch(_Mode)
            {
                case enMode.AddNew:
                    {
                        _Mode = enMode.AddNew;
                        return _AddNewUser();
                    }
                    case enMode.Update:
                    {
                       
                        return _UpdateUSer();
                    }

            }
            return false;
        }

    }
}
