using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using EduShopTest.Data;
using System.Text;
using AventStack.ExtentReports.Reporter.Configuration;

namespace EduShopTest.Helpers
{
    // Owns report setup, scenario entries, failure evidence and final output
    internal class ReportManager
    {
        public static ExtentReports Extent { get; private set; } = null!;

        private static readonly Dictionary<string, ExtentTest> scenarios = new();

        // Group independent Excel cases beneath one scenario entry
        public static ExtentTest CreateDataCase(string scenario, string caseName, int row)
        {
            if (!scenarios.TryGetValue(scenario, out var parent))
            {
                parent = Extent.CreateTest(scenario);
                scenarios.Add(scenario, parent);
            }
            var node = parent.CreateNode(caseName);
            node.Info($"Source Excel row: {row}");
            return node;
        }

        public static void InitReport()
        {
            scenarios.Clear();
            Directory.CreateDirectory(GlobalConstants.ReportPath);
            Directory.CreateDirectory(GlobalConstants.ScreenShotsPath);

            var htmlReporter = new ExtentHtmlReporter(
                Path.Combine(GlobalConstants.ReportPath, GlobalConstants.ReportFileName));
            htmlReporter.Config.Encoding = "utf-8";
            htmlReporter.Config.DocumentTitle = "EduShop — Automation Test Report";
            htmlReporter.Config.ReportName = "EduShop Automated Test Results";
            htmlReporter.Config.Theme = Theme.Standard;

            Extent = new ExtentReports();
            Extent.AttachReporter(htmlReporter);
        }

        public static void FailTest(ExtentTest test, Exception ex)
        {
            // Preserve the original failure if reporting or screenshot capture also fails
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
                // Relative image paths keep the complete report folder portable
                string relativePath = Path.GetRelativePath(GlobalConstants.ReportPath, screenshotPath)
                    .Replace(
                        Path.DirectorySeparatorChar,
                        '/'
                    );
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

        public static void FlushReport()
        {
            if (Extent == null) return;
            Extent.Flush();

            // ExtentReports 4.1 writes index.html regardless of the requested filename
            string generatedPath = Path.Combine(GlobalConstants.ReportPath, "index.html");
            string reportPath = Path.Combine(GlobalConstants.ReportPath, GlobalConstants.ReportFileName);
            string html = File.ReadAllText(generatedPath, Encoding.UTF8);

            // The summary dashboard is embedded in the report rather than a separate file
            html = html.Replace("href=\"dashboard.html\"", "href=\"#dashboard\"")
                .Replace("class=\"container-fluid p-4 dashboard-view\"",
                    "id=\"dashboard\" class=\"container-fluid p-4 dashboard-view\"")
                .Replace(
                    "href=\"index.html\"",
                    $"href=\"{GlobalConstants.ReportFileName}\""
                );

            File.WriteAllText(reportPath, html, new UTF8Encoding(false));
            if (!string.Equals(generatedPath, reportPath, StringComparison.OrdinalIgnoreCase))
                File.Delete(generatedPath);
        }
    }
}
