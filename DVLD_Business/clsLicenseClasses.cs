using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsLicenseClasses
    {
        public int LicenseClassID { get; set; }
        public string LicenseClassName { get; set; }
        public string ClassDescription { get; set; }
        public byte MiniAllowedAge { get; set; }
        public byte ValidityLength { get; set; }
        public decimal Fees {  get; set; }


        private clsLicenseClasses( int LicenseClassID, string LicenseClassName, string ClassDescription,byte MiniAllowedAge, byte ValidityLength, decimal Fees)
        {
            this.LicenseClassID = LicenseClassID;
            this.LicenseClassName = LicenseClassName;
            this.ClassDescription = ClassDescription;
            this.MiniAllowedAge = MiniAllowedAge;
            this.ValidityLength = ValidityLength;
            this.Fees = Fees;
        }

        public static clsLicenseClasses FindClassByClassName(string className)
        {
            int LicenseClassID = -1; byte MiniAllowedAge = 0, ValidityLength = 0;
            string ClassDescription = "";
            decimal Fees = 0;
            if (LicenseClassDataAccess.FindLicenseClassByName(ref LicenseClassID, className, ref ClassDescription, ref MiniAllowedAge, ref ValidityLength, ref Fees))
                return new clsLicenseClasses(LicenseClassID, className, ClassDescription, MiniAllowedAge, ValidityLength, Fees);
            else
                return null;

        }
        public static clsLicenseClasses FindClassByClassID(int LicenseClassID)
        {
            byte  MiniAllowedAge = 0, ValidityLength = 0;
            string ClassName = "", ClassDescription = "";
            decimal Fees = 0;
            if (LicenseClassDataAccess.FindLicenseClassByID( LicenseClassID,ref ClassName, ref ClassDescription, ref MiniAllowedAge, ref ValidityLength, ref Fees))
                return new clsLicenseClasses(LicenseClassID, ClassName, ClassDescription, MiniAllowedAge, ValidityLength, Fees);
            else
                return null;

        }
        public static DataTable GetAllLicenseClasses()
        {
            return LicenseClassDataAccess.GetAllLicenseClasses();

        }
    }
}
