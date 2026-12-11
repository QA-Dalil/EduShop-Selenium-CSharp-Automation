using Bytescout.Spreadsheet.COM;
using EduShopTest.Data;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;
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
            return workbook.Worksheet(sheetName);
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
