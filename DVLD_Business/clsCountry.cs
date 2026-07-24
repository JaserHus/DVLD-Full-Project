using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DVLD_Business
{
    public class clsCountry
    {

        public int ID { set; get; }
        public string CountryName { set; get; }


        private clsCountry(int ID, string CountryName)

        {
            this.ID = ID;
            this.CountryName = CountryName;




        }

        public static DataTable GetAllCountries()
        {
            return clsCountryAccess.GetAllCountries();
        }


        public static clsCountry Find(string CountryName)
        {

            int ID = -1;



            if (clsCountryAccess.GetCountryInfoByName(CountryName, ref ID))

                return new clsCountry(ID, CountryName);
            else
                return null;

        }

        public static clsCountry Find(int ID)
        {

            string CountryName = "";



            if (clsCountryAccess.GetCountryInfoByID(ID, ref CountryName))

                return new clsCountry(ID, CountryName);
            else
                return null;

        }

    }
}
