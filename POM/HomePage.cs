
using EduShopTest.Helpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduShopTest.POM
{
    // Represents the home page using the Page Object Model pattern
    // Encapsulates product search actions and search result elements
    internal class HomePage
    {
        private IWebDriver driver;

        // Initializes the page object with the provided WebDriver instance
        public HomePage(IWebDriver driver)
        {
            this.driver = driver;
        }

        // Locators for the product search input and search button
        private By searchInput = By.CssSelector(
            "app-home .hero-search input[type='text']");

        private By searchButton = By.CssSelector(
            "app-home .hero-search button.btn-primary");

        // Locators for the product grid and individual product cards
        private By productGrid = By.CssSelector(
            "app-home .row.row-cols-1.row-cols-md-2.row-cols-lg-4.g-4");

        private By productCards = By.CssSelector(
            "app-home .product-card");

        // Locators for the product name and description within each card
        private By productName = By.CssSelector(".card-title");
        private By productDescription = By.CssSelector(".card-text");

        // Locators for the search result count and loading indicator
        private By resultCount = By.CssSelector(
            "app-home .filter-bar .text-end");

        private By loadingIndicator = By.CssSelector(
            "app-home .spinner-overlay");

        // Clears the previous search keyword and enters the new keyword
        public void EnterSearchKeyword(string keyword)
        {
            var input = CommonMethods.WaitAndFindElement(searchInput);

            input.Clear();
            input.SendKeys(keyword);
        }

        // Clicks the search button to request matching products
        public void ClickSearchButton()
        {
            CommonMethods.WaitAndFindElement(searchButton).Click();
        }

        // Waits until loading has completed and the product grid exists in the DOM
        // Supports both matching product results and empty search results
        public void WaitForSearchResults()
        {
            var fluentWait = new DefaultWait<IWebDriver>(driver)
            {
                Timeout = TimeSpan.FromSeconds(10),
                PollingInterval = TimeSpan.FromMilliseconds(500)
            };

            fluentWait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException));

            fluentWait.Until(d =>
                d.FindElements(loadingIndicator).Count == 0 &&
                d.FindElements(productGrid).Count > 0);
        }

        // Returns all product cards currently displayed in the search results
        // FindElements returns an empty collection when no products are found
        public IReadOnlyCollection<IWebElement> GetProductCards()
        {
            return driver.FindElements(productCards);
        }

        // Retrieves the name of a specific product card
        public string GetProductName(IWebElement card)
        {
            return card.FindElement(productName).Text.Trim();
        }

        // Retrieves the visible description of a specific product card
        public string GetProductDescription(IWebElement card)
        {
            return card.FindElement(productDescription).Text.Trim();
        }

        // Retrieves the total search result count displayed by the application
        public string GetResultCountText()
        {
            return CommonMethods.WaitAndFindElement(resultCount).Text.Trim();
        }

        // Waits until the previous product grid is removed after submitting a search
        // Prevents the test from reading results from the previous search request
        public void WaitForPreviousGridToDisappear(IWebElement previousGrid)
        {
            var fluentWait = new DefaultWait<IWebDriver>(driver)
            {
                Timeout = TimeSpan.FromSeconds(10),
                PollingInterval = TimeSpan.FromMilliseconds(500)
            };

            fluentWait.Until(d =>
            {
                try
                {
                    return !previousGrid.Displayed;
                }
                catch (StaleElementReferenceException)
                {
                    return true;
                }
            });
        }

        // Returns the current product grid before submitting a new search
        public IWebElement GetProductGrid()
        {
            return CommonMethods.WaitAndFindElement(productGrid);
        }
    }
}
