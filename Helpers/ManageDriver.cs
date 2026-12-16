using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace EduShopTest.Helpers
{
    // Starts and closes the single Chrome instance used by the test run
    internal class ManageDriver
    {
        public static IWebDriver driver = null!;

        public static void InitDriver()
        {
            // Fluent Wait controls UI readiness without waiting for external images
            ChromeOptions options = new ChromeOptions { PageLoadStrategy = PageLoadStrategy.Eager };
            driver = new ChromeDriver(options);
        }

        public static void MaximizeDriver()
        {
            InitDriver();
            driver.Manage().Window.Maximize();
        }

        public static void CloseDriver()
        {
            if (driver != null)
            {
                driver.Quit();

                driver = null!;
            }
        }
    }
}
