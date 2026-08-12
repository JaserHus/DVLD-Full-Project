using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public  class clsLicenses
    {


        public static bool DoesPersonHasLicnese(int PersonID, int ClassID)
        {
            return LicensesDataAccess.IsPersonHasLicense(PersonID, ClassID) > 0;
        }
    }
}
