using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using DVLD_DataAccess;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsPerson
    {
        public enum enMode { AddNew = 0, Update = 1};
        enMode Mode = enMode.AddNew;

        public int PersonID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public string FullName
        {
            get
            {
              return FirstName + " " + SecondName + " " + ThirdName + " " + LastName;  
            }
        }
        public  DateTime DateOfBirth { get; set; }
        public int Gender {  get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }    
        public string Email { get; set; }
        public int NationalityCountryID { get; set; }
        public string ImagePath { get; set; }

        public clsPerson()
        {
            this.PersonID = -1;
            this.NationalNo = "";
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.Now;
            this.Address = "";
            this.Gender = -1;
            this.Phone = "";
            this.Email = "";
            this.NationalityCountryID = -1;
            this.ImagePath = "";
            Mode = enMode.AddNew;

        }

        private clsPerson(int PersonID,string nationalNo,string firstName,string secondName, string thirdName,string lastName,DateTime dateOfBirth,
                            int gender,string address,string phone,string email,int nationalityCountryID,string imagePath)
        {
            this.PersonID = PersonID;
            this.NationalNo = nationalNo;
            this.FirstName = firstName;
            this.SecondName = secondName;
            this.ThirdName = thirdName;
            this.LastName = lastName;
            this.DateOfBirth = dateOfBirth;
            this.Gender = gender;
            this.Address = address;
            this.Phone = phone;
            this.Email = email;
            this.NationalityCountryID = nationalityCountryID;
            this.ImagePath = imagePath;

            Mode = enMode.Update;
        }

        private bool _AddNewPerson()
        {
            this.PersonID = clsPersonAccess.ADDNewPerson(this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName,
                                                            this.DateOfBirth, this.Gender, this.Address, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);
            return (PersonID > 0);
        }

        public static DataTable GetAllPeople()
        {
            return clsPersonAccess.GetAllPeople();
        }


        public static clsPerson FindPerson(int PersonID)
        {
            string NationalNo = "", FirstName = "", SecondName = "", ThirdName = "", LastName = "", Address = "", Phone = "", ImagePath = "", Email = "";
            DateTime DateOfBirht = DateTime.Now; 
            int Gender = -1,  NationalityCountryID = -1;

            if (clsPersonAccess.FindPersonByPersonID(PersonID, ref NationalNo, ref FirstName, ref SecondName, ref ThirdName, ref LastName, ref DateOfBirht, ref Gender, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
                return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirht, Gender, Address, Phone, Email, NationalityCountryID, ImagePath);

            else
                return null;



        }

        public static clsPerson FindPerson(string NationalNo)
        {
            string  FirstName = "", SecondName = "", ThirdName = "", LastName = "", Address = "", Phone = "", ImagePath = "", Email = "";
            DateTime DateOfBirht = DateTime.Now;
            int PersonID = -1,  Gender = -1, NationalityCountryID = -1;

            if (clsPersonAccess.FindPersonInfoByNationalNo(NationalNo, ref PersonID, ref FirstName, ref SecondName, ref ThirdName, ref LastName, ref DateOfBirht, ref Gender, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
                return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirht, Gender, Address, Phone, Email, NationalityCountryID, ImagePath);

            else
                return null;



        }

        private bool _UpdatePerson()
        {
            return clsPersonAccess.UpdatePerson(this.PersonID, this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName,
                                                            this.DateOfBirth, this.Gender, this.Address, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);
        }

        public static bool DeletePerson(int PersonID)
        {
            return clsPersonAccess.DeletePerson(PersonID);
        }

        public static bool ISPersonExist(string NationalNo)
        {
            return clsPersonAccess.isPersonExist(NationalNo);
        }
        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        Mode = enMode.Update;
                        return true;

                    }
                    else
                        return false;

                case enMode.Update:
                    return (_UpdatePerson());

            }
            return false;
        }

    }
}
