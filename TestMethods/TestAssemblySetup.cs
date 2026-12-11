
using EduShopTest.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduShopTest.TestMethods
{
    // Manages the global setup and cleanup of the automation test assembly
    // Ensures that the browser and reporting system are initialized and closed properly
    [TestClass]
    public class TestAssemblySetup
    {
        // Runs once before executing any test method in the assembly
        // Prepares the browser and reporting environment for all test scenarios
        [AssemblyInitialize]
        public static void AssemblyInit(TestContext context)
        {
            // Initialize the Chrome browser and maximize its window
            ManageDriver.MaximizeDriver();

            // Initialize ExtentReports to record the results of the current test run
            ReportManager.InitReport();
        }

        // Runs once after all test methods in the assembly have finished
        // Releases browser resources and saves the final test execution report
        [AssemblyCleanup]
        public static void AssemblyCleanup()
        {
            try
            {
                ManageDriver.CloseDriver();
            }
            finally
            {
                // Attempt to save results even when the browser session can no longer close normally
                ReportManager.FlushReport();
            }
        }
    }
}
