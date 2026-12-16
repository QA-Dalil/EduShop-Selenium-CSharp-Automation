using EduShopTest.Helpers;

namespace EduShopTest.TestMethods
{
    // Initializes reporting and the shared browser, then closes both after the run
    [TestClass]
    public class TestAssemblySetup
    {
        [AssemblyInitialize]
        public static void AssemblyInit(TestContext context)
        {
            ReportManager.InitReport();
            try
            {
                ManageDriver.MaximizeDriver();
            }
            catch (Exception ex)
            {
                ReportManager.FailTest(ReportManager.Extent.CreateTest("Browser initialization"), ex);
                ReportManager.FlushReport();
                throw;
            }
        }

        [AssemblyCleanup]
        public static void AssemblyCleanup()
        {
            try
            {
                ManageDriver.CloseDriver();
            }
            finally
            {
                // Flush results even when browser shutdown fails
                ReportManager.FlushReport();
            }
        }
    }
}
