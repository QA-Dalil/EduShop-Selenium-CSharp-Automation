using EduShopTest.Helpers;
using OpenQA.Selenium;

namespace EduShopTest.POM
{
    // Represents the navigation bar using the Page Object Model pattern
    // Provides reusable methods for verifying authentication and customer identity
    internal class NavbarPage
    {
        private IWebDriver _driver;

        public NavbarPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // Locator for the authenticated user account dropdown
        // Scoped to the navbar component to avoid matching unrelated dropdowns
        private readonly By userDropdown = By.CssSelector(
            "app-navbar #navbarMain a.dropdown-toggle[data-bs-toggle='dropdown']");

        private readonly By cartBadge = By.CssSelector("app-navbar a[href='/cart'] .badge");

        public int GetCartCount()
        {
            var badges = _driver.FindElements(cartBadge);
            return badges.Count == 0 ? 0 : int.Parse(badges.Single().Text.Trim());
        }

        public void WaitForCartCount(int expected)
        {
            CommonMethods.CreateFluentWait(_driver).Until(d => GetCartCount() == expected);
        }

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
