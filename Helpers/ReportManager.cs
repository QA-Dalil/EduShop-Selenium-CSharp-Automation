using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using EduShopTest.Data;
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
            Directory.CreateDirectory(GlobalConstants.ReportPath);
            Directory.CreateDirectory(GlobalConstants.ScreenShotsPath);

            // Configure the HTML reporter using the report path defined in GlobalConstants
            var htmlReporter = new ExtentHtmlReporter(
                Path.Combine(GlobalConstants.ReportPath, GlobalConstants.ReportFileName));
            htmlReporter.Config.Encoding = "utf-8";
            htmlReporter.Config.DocumentTitle = "EduShop — Automation Test Report";
            htmlReporter.Config.ReportName = "EduShop Automated Test Results";
            htmlReporter.Config.Theme = Theme.Standard;

            Extent = new ExtentReports();
            Extent.AttachReporter(htmlReporter);
        }

        // Marks the test as failed and logs the exception message
        // Captures and attaches a screenshot to help investigate the failure
        public static void FailTest(ExtentTest test, Exception ex)
        {
            // Reporting must not replace the exception that the caller will rethrow or aggregate
            try
            {
                test.Fail(ex.Message);
            }
            catch (Exception reportException)
            {
                Console.Error.WriteLine(
                    $"Could not log the original test failure: {ex.Message}; reporting error: {reportException.Message}");
            }

            try
            {
                string screenshotPath = CommonMethods.TakeScreenShot();
                // Relative URLs keep failure evidence usable when the report folder is copied
                string relativePath = Path.GetRelativePath(GlobalConstants.ReportPath, screenshotPath)
                    .Replace(Path.DirectorySeparatorChar, '/');
                test.AddScreenCaptureFromPath(relativePath);
            }
            catch (Exception screenshotException)
            {
                string message = $"Failure screenshot could not be captured or attached: {screenshotException.Message}";
                try
                {
                    test.Warning(message);
                }
                catch (Exception)
                {
                    Console.Error.WriteLine(message);
                }
            }
        }

        // Writes all recorded test results and logs to the HTML report
        // Called from AssemblyCleanup after all test cases have finished
        public static void FlushReport()
        {
            if (Extent == null) return;
            Extent.Flush();

            // Version 4.1 always writes index.html even when the constructor receives another filename
            string generatedPath = Path.Combine(GlobalConstants.ReportPath, "index.html");
            string reportPath = Path.Combine(GlobalConstants.ReportPath, GlobalConstants.ReportFileName);
            string html = File.ReadAllText(generatedPath, Encoding.UTF8);

            // The existing dashboard is embedded in the SPA rather than a separate dashboard.html file
            html = html.Replace("href=\"dashboard.html\"", "href=\"#dashboard\"")
                .Replace("class=\"container-fluid p-4 dashboard-view\"",
                    "id=\"dashboard\" class=\"container-fluid p-4 dashboard-view\"")
                .Replace("href=\"index.html\"", $"href=\"{GlobalConstants.ReportFileName}\"");

            File.WriteAllText(reportPath, html, new UTF8Encoding(false));
            if (!string.Equals(generatedPath, reportPath, StringComparison.OrdinalIgnoreCase))
                File.Delete(generatedPath);
        }
    }
}
