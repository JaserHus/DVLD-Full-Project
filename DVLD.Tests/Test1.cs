using DVLD_DataAccess;

namespace DVLD.Tests
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            int TestAppointmentID = -1;
            bool TestResult = false;
            string Notes = "";
            int CreatedByUserID = -1;

            bool isfound = TestDataAccess.GetTestByID(30, ref TestAppointmentID, ref TestResult, ref Notes, ref CreatedByUserID);
     
            
               
            
            Console.WriteLine( isfound);
        }
    }
}
