using DVLD_Business;
using DVLD_DataAccess;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DVLD.Tests
{
    [TestClass]
    public sealed class Test1

    {
        public TestContext TestContext { get; set; }
        [TestMethod]
        public void TestMethod1()
        {



            int localDrivingLicenseApplicationID = 39; // <-- replace with a real, eligible ID

            clsLocalDrivingLicenseApplications application =
                clsLocalDrivingLicenseApplications.GetLocalDrivingLicenseApplicationsByID(localDrivingLicenseApplicationID);
            if(application != null)
            {
                application.IssueLicenseForTheFirstTime("", 1);
            }




        }
    }
}
