
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using EduShopTest.Data;
using System;
using System.Collections.Generic;
using System.Text;
using AventStack.ExtentReports.Reporter.Configuration;

namespace EduShopTest.Helpers
{
    // Manages the ExtentReports lifecycle throughout the automation project
    // Responsible for report initialization, failure logging, screenshot attachments,
    // and generating the final HTML report after test execution
    internal class ReportManager
    {
        // Shared ExtentReports instance used by all test classes
        public static ExtentReports Extent { get; private set; } = null!;

        // Initializes the HTML report before test execution
        // Called from AssemblyInitialize once before running all test cases
        public static void InitReport()
        {
            // Create the report and screenshots directories if they do not exist
            Directory.CreateDirectory(GlobalConstants.ReportPath);
            Directory.CreateDirectory(GlobalConstants.ScreenShotsPath);

            // Configure the HTML reporter using the report path defined in GlobalConstants
            var htmlReporter = new ExtentHtmlReporter(GlobalConstants.ReportPath + Path.DirectorySeparatorChar);
            htmlReporter.Config.DocumentTitle = "EduShop — Automation Test Report";
            htmlReporter.Config.ReportName = "EduShop Automated Test Results";
            htmlReporter.Config.Theme = Theme.Dark;

            // Create the ExtentReports instance and attach the configured HTML reporter
            Extent = new ExtentReports();
            Extent.AttachReporter(htmlReporter);
        }

        // Marks the test as failed and logs the exception message
        // Captures and attaches a screenshot to help investigate the failure
        public static void FailTest(ExtentTest test, Exception ex)
        {
            test.Fail(ex.Message);
            test.AddScreenCaptureFromPath(CommonMethods.TakeScreenShot());
        }

        // Writes all recorded test results and logs to the HTML report
        // Called from AssemblyCleanup after all test cases have finished
        public static void FlushReport()
        {
            Extent?.Flush();
        }
    }
}
