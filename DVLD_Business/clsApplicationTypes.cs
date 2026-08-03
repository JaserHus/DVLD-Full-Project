using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsApplicationTypes
    {

        public int ApplicationTypeID { get; set; }
        public string ApplicationTypeTitle { get; set; }
        public decimal ApplicationFees { get; set; }

        //constructor with parameters for updating
        public clsApplicationTypes(int applicationTypeID, string applicationTypeTitle, decimal applicationTypeFees)
        {
            this.ApplicationTypeID = applicationTypeID;
            this.ApplicationTypeTitle = applicationTypeTitle;
            this.ApplicationFees = applicationTypeFees;
        }

        public static DataTable GetAllApplicationTypes()
        {
            return ApplicationTypeDataAccess.GetAllApplicationTypes();
        }



        private bool _UpdateApplicationType()
        {
            return ApplicationTypeDataAccess.UpdateApplicationTypes(this.ApplicationTypeID, this.ApplicationTypeTitle, this.ApplicationFees);
        }

        public static  clsApplicationTypes Find(int ApplicationTypeID)
        {
            string ApplicationTypeTitle = "";
            decimal ApplicationFees = 0;

            if(ApplicationTypeDataAccess.FindApplicationType(ApplicationTypeID, ref ApplicationTypeTitle, ref ApplicationFees))
            {
                return new clsApplicationTypes(ApplicationTypeID, ApplicationTypeTitle, ApplicationFees);
            }
            else
                return null;
        }
        public bool Save()
        {
            return _UpdateApplicationType();
        }
    }
}
