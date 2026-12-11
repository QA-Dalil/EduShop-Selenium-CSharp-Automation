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

        // Waits for a web element to be found using the provided locator
        // Checks every 500 milliseconds for a maximum of 10 seconds
        public static IWebElement WaitAndFindElement(By by)
        {
            var fluentWait = new DefaultWait<IWebDriver>(ManageDriver.driver)
            {
                Timeout = TimeSpan.FromSeconds(10),
                PollingInterval = TimeSpan.FromMilliseconds(500),
            };

            // Continue waiting if the element is not yet present in the DOM
            fluentWait.IgnoreExceptionTypes(typeof(NoSuchElementException));

            return fluentWait.Until(d => d.FindElement(by));
        }

        // Waits until the current browser URL exactly matches the expected URL
        // Used to verify navigation and successful login or registration redirects
        public static bool WaitForUrl(string expectedUrl)
        {
            var fluentWait = new DefaultWait<IWebDriver>(ManageDriver.driver)
            {
                Timeout = TimeSpan.FromSeconds(10),
                PollingInterval = TimeSpan.FromMilliseconds(500),
            };

            try
            {
                return fluentWait.Until(d => d.Url == expectedUrl);
            }
            catch (WebDriverTimeoutException)
            {
                // Return false if the expected URL is not reached within the timeout
                return false;
            }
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
