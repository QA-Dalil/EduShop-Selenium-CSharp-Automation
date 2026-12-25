using EduShopTest.Data;
using EduShopTest.Helpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace EduShopTest.POM
{
    // Models category filters, product cards and result counts
    internal class ProductListPage
    {
        private readonly IWebDriver driver;

        public ProductListPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private readonly By nextPage = By.CssSelector("app-home .pagination li:last-child:not(.disabled) button");
        private readonly By activePage = By.CssSelector("app-home .pagination li.active button");

        private readonly By productGrid = By.CssSelector("app-home .row.row-cols-1.row-cols-md-2.row-cols-lg-4.g-4");
        private readonly By productCards = By.CssSelector("app-home .product-card");
        private readonly By productName = By.CssSelector(".card-title");
        private readonly By productDescription = By.CssSelector(".card-text");
        private readonly By resultCount = By.CssSelector("app-home .filter-bar .text-end");
        private readonly By loadingIndicator = By.CssSelector("app-home .spinner-overlay");
        private readonly By categoryDropdown = By.XPath("//app-home//div[contains(@class,'filter-bar')]//select[option[@value='']]");
        private readonly By productCategory = By.CssSelector(".category-badge");
        private readonly By productDetailsLink = By.CssSelector($"a[href^='{GlobalConstants.ProductPathPrefix}']");

        public void SelectCategory(string categoryName)
        {
            var dropdown = CommonMethods.WaitForInteractableElement(categoryDropdown);
            var select = new SelectElement(dropdown);
            select.SelectByValue(categoryName);
        }

        public string GetSelectedCategory()
        {
            var dropdown = CommonMethods.WaitForInteractableElement(categoryDropdown);
            var select = new SelectElement(dropdown);
            return select.SelectedOption.GetAttribute("value") ?? "";
        }

        public string GetProductCategory(IWebElement card)
        {
            return CommonMethods.WaitForVisibleElement(card, productCategory).Text.Trim();
        }

        public int GetProductId(IWebElement card)
        {
            string href = CommonMethods.WaitForVisibleElement(card, productDetailsLink).GetAttribute("href") ?? "";
            var productUri = new Uri(new Uri(GlobalConstants.baseUrl), href);
            return int.Parse(productUri.AbsolutePath.TrimEnd('/').Split('/').Last());
        }

        public void WaitForSearchResults()
        {
            var fluentWait = CommonMethods.CreateFluentWait(driver);
            fluentWait.Until(d => d.FindElements(loadingIndicator).Count == 0 && d.FindElements(productGrid).Count > 0);
        }

        public IReadOnlyCollection<IWebElement> GetProductCards()
        {
            WaitForSearchResults();
            return driver.FindElements(productCards);
        }

        // Read values before navigation invalidates the elements from the previous page
        public List<TestProduct> GetProductsFromAllPages()
        {
            var products = new List<TestProduct>();
            int page = 1;
            while (true)
            {
                foreach (var card in GetProductCards())
                    products.Add(new TestProduct
                    {
                        ProductId = GetProductId(card),
                        ProductName = GetProductName(card),
                        CategoryName = GetProductCategory(card)
                    });
                if (driver.FindElements(nextPage).Count == 0)
                    return products;
                var previousGrid = GetProductGrid();
                CommonMethods.ClickOnce(nextPage);
                WaitForPreviousGridToDisappear(previousGrid);
                WaitForSearchResults();
                page++;
                if (page <= 5)
                    CommonMethods.CreateFluentWait(driver).Until(d =>
                        d.FindElement(activePage).Text.Trim() == page.ToString());
            }
        }

        public string GetProductName(IWebElement card)
        {
            return CommonMethods.WaitForVisibleElement(card, productName).Text.Trim();
        }

        public string GetProductDescription(IWebElement card)
        {
            return CommonMethods.WaitForVisibleElement(card, productDescription).Text.Trim();
        }

        // Cards truncate descriptions, so inspect the full text in a temporary tab
        public string GetFullProductDescription(int productId)
        {
            string originalWindow = driver.CurrentWindowHandle;
            string? detailsWindow = null;
            try
            {
                driver.SwitchTo().NewWindow(WindowType.Tab);
                detailsWindow = driver.CurrentWindowHandle;
                driver.Navigate().GoToUrl(GlobalConstants.ProductUrl(productId));
                var description = By.CssSelector("app-product-detail .col-md-7 > p.text-muted.mb-4");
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

        public IWebElement GetCartProduct(int productId)
        {
            return CommonMethods.WaitForVisibleElement(
                By.CssSelector($"app-home .product-card:has(a[href='{GlobalConstants.ProductPath(productId)}'])")
            );
        }

        public decimal GetUndiscountedPrice(int productId)
        {
            var card = GetCartProduct(productId);
            if (card.FindElements(By.CssSelector(".price-discounted")).Count != 0)
                throw new InvalidOperationException("The cart scenario requires an undiscounted product");
            return CommonMethods.ParseMoney(CommonMethods.WaitForVisibleElement(card, By.CssSelector("span.fw-bold.fs-5")).Text);
        }

        public bool IsCartProductAvailable(int productId)
        {
            return CommonMethods.WaitForVisibleElement(GetCartProduct(productId), By.CssSelector(".card-footer button.btn-primary")).Enabled;
        }

        // One Add click must correspond to one server mutation
        public void AddCartProductOnce(int productId, string name)
        {
            CommonMethods.ClickOnce(
                By.CssSelector(
                    $"app-home .product-card:has(a[href='{GlobalConstants.ProductPath(productId)}']) .card-footer button.btn-primary"
                )
            );
            CommonMethods.CreateFluentWait(driver).Until(
                d => d.FindElements(By.CssSelector("app-home .alert-success")).Any(
                    e => e.Displayed && e.Text.Trim() == $"\"{name}\" added to cart!"
                )
            );
        }

        public string GetResultCountText()
        {
            return CommonMethods.WaitForVisibleElement(resultCount).Text.Trim();
        }

        // Wait for the previous grid to be replaced before reading updated results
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

        public IWebElement GetProductGrid()
        {
            return CommonMethods.WaitAndFindElement(productGrid);
        }
    }
}
