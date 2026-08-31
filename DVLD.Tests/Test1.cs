using Microsoft.VisualStudio.TestTools.UnitTesting;
using DVLD_DataAccess;

namespace DVLD.Tests
{
    [TestClass]
    public sealed class Test1

    {
        public TestContext TestContext { get; set; }
        [TestMethod]
        public void TestMethod1()
        {



            int testAppointmentID = 82; 
            bool testResult = true;
            string notes = "Passed with no issues";
            int createdByUserID = 1;

            int newTestID = TestDataAccess.AddNewTest(testAppointmentID, testResult, notes, createdByUserID);

            TestContext.WriteLine("New Test ID: " + newTestID);


        }
    }
}
