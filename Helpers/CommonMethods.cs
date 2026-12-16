using System.Globalization;
using System.Text.RegularExpressions;
using EduShopTest.Data;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ClosedXML.Excel;

namespace EduShopTest.Helpers
{
    // Shares browser waits, session cleanup, Excel discovery and screenshots
    internal class CommonMethods
    {
        public static void NavigateToURL(string url)
        {
            ManageDriver.driver.Navigate().GoToUrl(url);
        }

        public static void ClearSession()
        {
            NavigateToURL(GlobalConstants.baseUrl);
            ManageDriver.driver.Manage().Cookies.DeleteAllCookies();
            ((IJavaScriptExecutor)ManageDriver.driver).ExecuteScript("window.localStorage.clear(); window.sessionStorage.clear();");
        }

        public static DefaultWait<IWebDriver> CreateFluentWait(IWebDriver driver)
        {
            var fluentWait = new DefaultWait<IWebDriver>(
                driver
            )
            {
                Timeout = TimeSpan.FromSeconds(GlobalConstants.WaitSeconds),
                PollingInterval = TimeSpan.FromMilliseconds(GlobalConstants.PollMilliseconds)
            };
            fluentWait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            return fluentWait;
        }

        // Presence is enough for containers that can legitimately be empty
        public static IWebElement WaitAndFindElement(By by)
        {
            return CreateFluentWait(ManageDriver.driver).Until(d => d.FindElement(by));
        }

        public static IWebElement WaitForVisibleElement(IWebElement parent, By by)
        {
            return CreateFluentWait(ManageDriver.driver).Until(_ =>
            {
                var element = parent.FindElement(by);
                return element.Displayed ? element : null;
            })!;
        }

        public static IWebElement WaitForVisibleElement(By by)
        {
            return CreateFluentWait(ManageDriver.driver).Until(d =>
            {
                var element = d.FindElement(by);
                return element.Displayed ? element : null;
            })!;
        }

        public static IWebElement WaitForInteractableElement(By by)
        {
            return CreateFluentWait(ManageDriver.driver).Until(d =>
            {
                var element = d.FindElement(by);
                return element.Displayed && element.Enabled ? element : null;
            })!;
        }

        // Retry only interaction errors where the browser did not deliver the click
        public static void ClickWhenReady(By by)
        {
            var fluentWait = CreateFluentWait(ManageDriver.driver);
            fluentWait.IgnoreExceptionTypes(typeof(ElementClickInterceptedException), typeof(ElementNotInteractableException));
            fluentWait.Until(d =>
            {
                var element = d.FindElement(by);
                if (!element.Displayed || !element.Enabled)
                    return false;
                ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].scrollIntoView({block: 'center', behavior: 'instant'});", element);
                element.Click();
                return true;
            });
        }

        // Do not repeat a delivered mutation such as Add to Cart
        public static void ClickOnce(By by)
        {
            var element = WaitForInteractableElement(by);
            ((IJavaScriptExecutor)ManageDriver.driver).ExecuteScript(
                "arguments[0].scrollIntoView({block:'center',behavior:'instant'});",
                element
            );
            element.Click();
        }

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

        public static List<int> GetTestDataRows(string sheetName)
        {
            IXLWorksheet worksheet = ReadExcel(sheetName);
            using var workbook = worksheet.Workbook;
            return GetTestDataRows(worksheet);
        }

        // Ignore blank and formatting-only rows, but retain incomplete cases for validation
        public static List<int> GetTestDataRows(IXLWorksheet worksheet)
        {
            var rows = worksheet.RowsUsed(XLCellsUsedOptions.Contents).Where(row => row.RowNumber() > 1).Select(row => row.RowNumber()).ToList();
            if (rows.Count == 0)
                throw new InvalidDataException($"Worksheet '{worksheet.Name}' contains no test cases");
            return rows;
        }

        // Discovery exposes row labels instead of serializing credentials into test names
        public static IEnumerable<object[]> GetExcelCases(string sheetName, int nameColumn)
        {
            var cases = new List<object[]>();
            try
            {
                var worksheet = ReadExcel(sheetName);
                using var workbook = worksheet.Workbook;
                foreach (int row in GetTestDataRows(worksheet))
                {
                    string id = worksheet.Cell(row, 1).GetString().Trim();
                    string name = worksheet.Cell(row, nameColumn).GetString().Trim();
                    string label = string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name) ? $"Excel row {row} - Invalid test data" : $"{id} - {name}";
                    cases.Add(new object[] { row, label });
                }
            }
            catch (Exception)
            {
                // Read again during execution so discovery failures receive a report entry and screenshot
                cases.Add(new object[] { 0, $"{sheetName} - Unable to read Excel data" });
            }

            return cases;
        }

        public static string ExcelCaseDisplayName(System.Reflection.MethodInfo method, object[] data) => $"{method.Name} - {data[1]}";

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

        public static string TakeScreenShot()
        {
            Directory.CreateDirectory(GlobalConstants.ScreenShotsPath);
            Screenshot screenshot = ((ITakesScreenshot)ManageDriver.driver).GetScreenshot();
            string fullPath = Path.Combine(GlobalConstants.ScreenShotsPath, Guid.NewGuid() + "_image.png");
            screenshot.SaveAsFile(fullPath);
            return fullPath;
        }
    }
}
