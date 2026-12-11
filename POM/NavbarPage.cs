using EduShopTest.Helpers;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduShopTest.POM
{
    // Represents the navigation bar using the Page Object Model pattern
    // Provides reusable methods for verifying authentication and customer identity
    internal class NavbarPage
    {
        private IWebDriver _driver;

        // Initializes the page object with the provided WebDriver instance
        public NavbarPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // Locator for the authenticated user account dropdown
        // Scoped to the navbar component to avoid matching unrelated dropdowns
        private By userDropdown = By.CssSelector(
            "app-navbar #navbarMain a.dropdown-toggle[data-bs-toggle='dropdown']");

        // Checks whether the authenticated user account dropdown is displayed
        public bool IsUserLoggedIn()
        {
            return CommonMethods.WaitForVisibleElement(userDropdown).Displayed;
        }

        // Retrieves the first name of the currently authenticated user
        // Used to verify the customer identity after registration and login
        public string GetLoggedInUserName()
        {
            return CommonMethods.WaitForVisibleElement(userDropdown).Text.Trim();
        }
    }
}
