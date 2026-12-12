using System.Globalization;
using System.Text.RegularExpressions;
using EduShopTest.Data;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ClosedXML.Excel;

namespace EduShopTest.Helpers
{
    // Contains reusable helper methods for browser navigation, session management,
    // explicit waits, Excel data reading, and screenshot capturing
    internal class CommonMethods
    {
        // Navigates the shared WebDriver instance to the specified URL
        public static void NavigateToURL(string url)
        {
            ManageDriver.driver.Navigate().GoToUrl(url);
        }

        // Clears the current browser session to prevent previous test data
        // and authentication state from affecting the next test case
        public static void ClearSession()
        {
            NavigateToURL(GlobalConstants.baseUrl);
            ManageDriver.driver.Manage().Cookies.DeleteAllCookies();

            // Clear local storage and session storage using JavaScript
            ((IJavaScriptExecutor)ManageDriver.driver)
                .ExecuteScript("window.localStorage.clear(); window.sessionStorage.clear();");
        }

        // Shares Fluent Wait timing and transient DOM exception handling
        public static DefaultWait<IWebDriver> CreateFluentWait(IWebDriver driver)
        {
            var fluentWait = new DefaultWait<IWebDriver>(driver)
            {
                Timeout = TimeSpan.FromSeconds(10),
                PollingInterval = TimeSpan.FromMilliseconds(500)
            };
            fluentWait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException));
            return fluentWait;
        }

        // Presence is sufficient for containers that may legitimately be empty
        public static IWebElement WaitAndFindElement(By by)
        {
            return CreateFluentWait(ManageDriver.driver).Until(d => d.FindElement(by));
        }

        public static IWebElement WaitForVisibleElement(By by)
        {
            return CreateFluentWait(ManageDriver.driver).Until(d =>
            {
                var element = d.FindElement(by);
                return element.Displayed ? element : null;
            })!;
        }

        // Re-find on every poll so replaced, hidden or disabled elements are retried
        public static IWebElement WaitForInteractableElement(By by)
        {
            return CreateFluentWait(ManageDriver.driver).Until(d =>
            {
                var element = d.FindElement(by);
                return element.Displayed && element.Enabled ? element : null;
            })!;
        }

        // Scroll before clicking and retry only interaction failures where no click was delivered
        public static void ClickWhenReady(By by)
        {
            var fluentWait = CreateFluentWait(ManageDriver.driver);
            fluentWait.IgnoreExceptionTypes(
                typeof(ElementClickInterceptedException),
                typeof(ElementNotInteractableException));

            fluentWait.Until(d =>
            {
                var element = d.FindElement(by);
                if (!element.Displayed || !element.Enabled)
                    return false;

                ((IJavaScriptExecutor)d).ExecuteScript(
                    "arguments[0].scrollIntoView({block: 'center', behavior: 'instant'});", element);
                element.Click();
                return true;
            });
        }

        // Cart mutations are clicked once because a delivered request must never be repeated
        public static void ClickOnce(By by)
        {
            var element = WaitForInteractableElement(by);
            ((IJavaScriptExecutor)ManageDriver.driver).ExecuteScript(
                "arguments[0].scrollIntoView({block:'center',behavior:'instant'});", element);
            element.Click();
        }

        // Parse displayed dollar amounts consistently before independent test calculations
        public static decimal ParseMoney(string text)
        {
            var match = Regex.Match(text, @"\$([\d,]+\.\d{2})");
            if (!match.Success)
                throw new FormatException("A dollar amount with two decimal places was expected");
            return decimal.Parse(match.Groups[1].Value, NumberStyles.Number, CultureInfo.InvariantCulture);
        }

        public static bool WaitForUrl(string expectedUrl)
        {
            try
            {
                return CreateFluentWait(ManageDriver.driver).Until(d => d.Url == expectedUrl);
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        // Ignore formatting-only and empty rows without skipping incomplete scenarios
        public static List<int> GetTestDataRows(string sheetName)
        {
            IXLWorksheet worksheet = ReadExcel(sheetName);
            using var workbook = worksheet.Workbook;
            return GetTestDataRows(worksheet);
        }

        // Keep row discovery independent of file access and preserve physical Excel row numbers
        public static List<int> GetTestDataRows(IXLWorksheet worksheet)
        {
            var rows = worksheet.RowsUsed(XLCellsUsedOptions.Contents)
                .Where(row => row.RowNumber() > 1)
                .Select(row => row.RowNumber())
                .ToList();

            if (rows.Count == 0)
                throw new InvalidDataException($"Worksheet '{worksheet.Name}' contains no test cases");

            return rows;
        }

        // Opens the Excel test data file using ClosedXML
        // Returns the requested worksheet by name for data-driven testing
        public static IXLWorksheet ReadExcel(string sheetName)
        {
            var workbook = new XLWorkbook(GlobalConstants.TestDataPath);
            if (!workbook.TryGetWorksheet(sheetName, out var worksheet))
            {
                workbook.Dispose();
                throw new InvalidDataException($"Worksheet '{sheetName}' was not found");
            }
            return worksheet;
        }

        // Captures a browser screenshot and returns its full file path
        // Used by ReportManager to attach screenshots to failed test cases
        public static string TakeScreenShot()
        {
            // Ensure the screenshots directory exists before saving the image
            Directory.CreateDirectory(GlobalConstants.ScreenShotsPath);

            Screenshot screenshot = ((ITakesScreenshot)ManageDriver.driver).GetScreenshot();

            // Generate a unique screenshot name using GUID to prevent overwriting
            string fullPath = Path.Combine(GlobalConstants.ScreenShotsPath, Guid.NewGuid() + "_image.png");
            screenshot.SaveAsFile(fullPath);

            return fullPath;
        }
    }
}
