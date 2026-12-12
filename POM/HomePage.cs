using EduShopTest.Data;
using EduShopTest.Helpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace EduShopTest.POM
{
    // Represents the home page using the Page Object Model pattern
    // Encapsulates product search, category filtering, and product information retrieval
    internal class HomePage
    {
        private readonly IWebDriver driver;

        public HomePage(IWebDriver driver)
        {
            this.driver = driver;
        }

        // Locators for the product search input and search button
        private readonly By searchInput = By.CssSelector(
            "app-home .hero-search input[type='text']");

        private readonly By searchButton = By.CssSelector(
            "app-home .hero-search button.btn-primary");

        // Locators for the product grid and individual product cards
        private readonly By productGrid = By.CssSelector(
            "app-home .row.row-cols-1.row-cols-md-2.row-cols-lg-4.g-4");

        private readonly By productCards = By.CssSelector(
            "app-home .product-card");

        private readonly By productName = By.CssSelector(".card-title");
        private readonly By productDescription = By.CssSelector(".card-text");

        // Locators for the search result count and loading indicator
        private readonly By resultCount = By.CssSelector(
            "app-home .filter-bar .text-end");

        private readonly By loadingIndicator = By.CssSelector(
            "app-home .spinner-overlay");
        // Locator for the category dropdown within the product filter bar
        private readonly By categoryDropdown = By.XPath(
            "//app-home//div[contains(@class,'filter-bar')]//select[option[@value='']]");

        // Locator for the category label displayed within each product card
        private readonly By productCategory = By.CssSelector(".category-badge");

        private readonly By productDetailsLink = By.CssSelector("a[href^='/products/']");

        // Selects a product category using its option value
        // Selecting a category automatically reloads the product results
        public void SelectCategory(string categoryName)
        {
            var dropdown = CommonMethods.WaitForInteractableElement(categoryDropdown);
            var select = new SelectElement(dropdown);

            select.SelectByValue(categoryName);
        }

        // Retrieves the value of the currently selected category
        public string GetSelectedCategory()
        {
            var dropdown = CommonMethods.WaitForInteractableElement(categoryDropdown);
            var select = new SelectElement(dropdown);

            return select.SelectedOption.GetAttribute("value") ?? "";
        }

        // Retrieves the category label displayed on a specific product card
        public string GetProductCategory(IWebElement card)
        {
            return card.FindElement(productCategory).Text.Trim();
        }

        // Extracts the product identifier from the product details URL
        // Used to compare the displayed product with its database record
        public int GetProductId(IWebElement card)
        {
            string href = card.FindElement(productDetailsLink)
                .GetAttribute("href") ?? "";

            var productUri = new Uri(new Uri(GlobalConstants.baseUrl), href);

            return int.Parse(productUri.AbsolutePath.TrimEnd('/').Split('/').Last());
        }

        // Clears the previous search keyword and enters the new keyword
        public void EnterSearchKeyword(string keyword)
        {
            var input = CommonMethods.WaitForInteractableElement(searchInput);

            input.Clear();
            input.SendKeys(keyword);
        }

        // Clicks the search button to request matching products
        public void ClickSearchButton()
        {
            CommonMethods.ClickWhenReady(searchButton);
        }

        // Waits until loading has completed and the product grid exists in the DOM
        // Supports both matching product results and empty search results
        public void WaitForSearchResults()
        {
            var fluentWait = CommonMethods.CreateFluentWait(driver);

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

        // Read the untruncated description without navigating away from the search results
        public string GetFullProductDescription(int productId)
        {
            string originalWindow = driver.CurrentWindowHandle;
            string? detailsWindow = null;
            try
            {
                driver.SwitchTo().NewWindow(WindowType.Tab);
                detailsWindow = driver.CurrentWindowHandle;
                driver.Navigate().GoToUrl($"{GlobalConstants.baseUrl}/products/{productId}");

                var description = By.CssSelector(
                    "app-product-detail .col-md-7 > p.text-muted.mb-4");
                return CommonMethods.WaitForVisibleElement(description).Text.Trim();
            }
            finally
            {
                if (detailsWindow != null)
                {
                    try
                    {
                        driver.Close();
                    }
                    finally
                    {
                        driver.SwitchTo().Window(originalWindow);
                    }
                }
            }
        }

        // Select the product by its details link rather than its position in the grid
        public IWebElement GetCartProduct(int productId)
        {
            return CommonMethods.WaitForVisibleElement(By.CssSelector(
                $"app-home .product-card:has(a[href='/products/{productId}'])"));
        }

        public decimal GetUndiscountedPrice(int productId)
        {
            var card = GetCartProduct(productId);
            if (card.FindElements(By.CssSelector(".price-discounted")).Count != 0)
                throw new InvalidOperationException("The cart scenario requires an undiscounted product");
            return CommonMethods.ParseMoney(card.FindElement(By.CssSelector("span.fw-bold.fs-5")).Text);
        }

        public bool IsCartProductAvailable(int productId)
        {
            return GetCartProduct(productId).FindElement(
                By.CssSelector(".card-footer button.btn-primary")).Enabled;
        }

        // Deliver one click only because a repeated Add could increase the stored quantity
        public void AddCartProductOnce(int productId, string name)
        {
            CommonMethods.ClickOnce(By.CssSelector(
                $"app-home .product-card:has(a[href='/products/{productId}']) .card-footer button.btn-primary"));
            CommonMethods.CreateFluentWait(driver).Until(d =>
                d.FindElements(By.CssSelector("app-home .alert-success")).Any(e =>
                    e.Displayed && e.Text.Trim() == $"\"{name}\" added to cart!"));
        }

        // Retrieves the total search result count displayed by the application
        public string GetResultCountText()
        {
            return CommonMethods.WaitForVisibleElement(resultCount).Text.Trim();
        }

        // Waits until the previous product grid is removed after submitting a search
        // Prevents the test from reading results from the previous search request
        public void WaitForPreviousGridToDisappear(IWebElement previousGrid)
        {
            var fluentWait = CommonMethods.CreateFluentWait(driver);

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
