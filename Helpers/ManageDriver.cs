
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduShopTest.Helpers
{
    // Manages the WebDriver lifecycle throughout the automation project
    // Responsible for initializing, maximizing, and closing the browser
    internal class ManageDriver
    {
        // Shared WebDriver instance used by page objects and helper methods
        public static IWebDriver driver = null!;

        // Initializes a new Chrome browser instance using ChromeOptions
        public static void InitDriver()
        {
            ChromeOptions options = new ChromeOptions();
            driver = new ChromeDriver(options);
        }

        // Initializes the browser and maximizes the window
        // Provides a consistent browser window size during test execution
        public static void MaximizeDriver()
        {
            InitDriver();
            driver.Manage().Window.Maximize();
        }

        // Closes all browser windows and terminates the WebDriver session
        // Used during test cleanup to release browser resources
        public static void CloseDriver()
        {
            if (driver != null)
            {
                driver.Quit();

                // Reset the driver reference after closing the browser
                driver = null!;
            }
        }
    }
}
