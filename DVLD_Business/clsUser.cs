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
    public class clsUser
    {

        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode = enMode.AddNew;

        public int PersonID { get; set; }
        public clsPerson PersonInfo;
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }

        public clsUser()
        {

            this.PersonID = -1;
            this.UserID = -1;
            this.UserName = "";
            this.Password = "";
            this.IsActive = true;
            _Mode = enMode.AddNew;
        }


        private clsUser (int UserID,int personID, string userName, string password, bool isActive)
        {

            this.PersonID = personID;
            this.PersonInfo = clsPerson.FindPerson(PersonID);  // this will give an access to the each attribute in person class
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
            this.Password = clsPasswordHasher.HashPassword(this.Password);
            this.UserID = UserDataAccess.AddNewUser(this.PersonID, this.UserName, this.Password, this.IsActive);
            return (UserID != -1);

        }

        private bool _UpdateUSer()
        {
            this.Password = clsPasswordHasher.HashPassword(this.Password);
            return UserDataAccess.UpdateUser(this.UserID, this.PersonID, this.UserName, this.Password, this.IsActive);
        }

        public static bool DeleteUser(int UserID)
        {
            return UserDataAccess.DeleteUser(UserID);
        }

        public static clsUser FindUser(int UserID)
        {
            int PersonID = -1;
            bool IsActive = false;
            string UserName = "", Password = "";
            if (UserDataAccess.FindUserByUserID(UserID, ref PersonID, ref UserName, ref Password, ref IsActive))
                return new clsUser( UserID, PersonID, UserName, Password, IsActive);

            else
                return null;
      
        }
        public static clsUser FindUser(string UserName)
        {
            int PersonID = -1, UserID = -1;
            bool IsActive = false;
            string  Password = "";
            if (UserDataAccess.FindUserByUserName(ref UserID, ref PersonID, UserName, ref Password, ref IsActive))
                return new clsUser(UserID, PersonID, UserName, Password, IsActive);

            else
                return null;
        }
        public static bool IsUserExistByPersonID(int PersonID)
        {
            return UserDataAccess.IsUserExistByPersonID(PersonID);
        }
        // this method will be used to check if the username is available 
        public static bool IsUserExistByUserName(string UserName)
        {
            return UserDataAccess.IsUserExistByUserName(UserName);
        }

        //this method in case update mode, it checks if the username exists with the other users.
        public static bool IsUserExistByUserName(string UserName, int UserID)
        {
            return UserDataAccess.IsUserExistByUserName(UserName, UserID);
        }

        public bool Save()
        {
            switch (_Mode)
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

        public bool ChangePassword(string NewPassword)
        {
     
            if (UserDataAccess.ChangePassword(this.UserID, clsPasswordHasher.HashPassword(NewPassword)))
            {
                return true;
            }
            return false;
        }

        public static  clsUser Login(string UserName, string Password)
        {
            clsUser User = FindUser(UserName);

            if (User != null && ( clsPasswordHasher.VerifyPassword(Password, User.Password)))
            {
                return User;
            }
            return null;

        }
    }
}
