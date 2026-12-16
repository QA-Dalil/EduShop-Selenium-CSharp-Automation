using EduShopTest.Data;
using EduShopTest.Helpers;
using OpenQA.Selenium;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace EduShopTest.POM
{
    // Models cart controls and verifies their completion through browser responses
    internal class CartPage : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly UiResponseObserver observer;
        private readonly By rows = By.CssSelector("app-cart .col-md-8 .card-body > .d-flex.align-items-center.py-3.border-bottom");
        private readonly By quantity = By.CssSelector(".gap-2.me-3 > span.fw-bold");
        private readonly By emptyMessage = By.CssSelector("app-cart h4.mt-3.text-muted");
        private readonly By itemsLabel = By.XPath("//app-cart//span[starts-with(normalize-space(.),'Items (')]");

        public CartPage(IWebDriver driver)
        {
            this.driver = driver;
            observer = new UiResponseObserver(driver, GlobalConstants.CartApi);
        }

        public void BeginOperation() => observer.Clear();

        public (int Status, string Body) WaitForResponse(string path) => observer.WaitForResponse(path);

        public void Open()
        {
            BeginOperation();
            CommonMethods.NavigateToURL(GlobalConstants.cartPageUrl);
            var response = WaitForResponse(GlobalConstants.CartApi);
            if (response.Status != 200)
                throw new InvalidOperationException($"Cart load returned HTTP {response.Status}");
            using var json = JsonDocument.Parse(response.Body);
            int count = json.RootElement.GetProperty("items").GetArrayLength();
            int totalItems = json.RootElement.GetProperty("totalItems").GetInt32();
            CommonMethods.CreateFluentWait(driver).Until(
                d => d.FindElements(By.CssSelector("app-cart .spinner-overlay")).Count == 0
                && GetRowCount() == count
                && (count > 0 || IsEmpty())
            );
            new NavbarPage(driver).WaitForCartCount(totalItems);
        }

        public int GetRowCount() => driver.FindElements(rows).Count;

        private IWebElement GetRow() => CommonMethods.CreateFluentWait(driver).Until(d =>
        {
            var matches = d.FindElements(rows);
            return matches.Count == 1 && matches[0].Displayed ? matches[0] : null;
        })!;

        public string GetProductName() => CommonMethods.WaitForVisibleElement(GetRow(), By.CssSelector(".flex-grow-1 h6.mb-0")).Text.Trim();

        public int GetQuantity() => int.Parse(CommonMethods.WaitForVisibleElement(GetRow(), quantity).Text.Trim());

        public decimal GetUnitPrice() => CommonMethods.ParseMoney(
            CommonMethods.WaitForVisibleElement(GetRow(), By.CssSelector(".flex-grow-1 > small.text-muted")).Text
        );

        public decimal GetSubtotal() => CommonMethods.ParseMoney(CommonMethods.WaitForVisibleElement(GetRow(), By.CssSelector(".text-end.me-3 > .fw-bold")).Text);

        public int GetSummaryCount() => int.Parse(Regex.Match(CommonMethods.WaitForVisibleElement(itemsLabel).Text, @"\d+").Value);

        public decimal GetSummaryAmount() => CommonMethods.ParseMoney(
            CommonMethods.WaitForVisibleElement(
                By.XPath("//app-cart//span[starts-with(normalize-space(.),'Items (')]/following-sibling::span")
            ).Text
        );

        public string GetShipping() => CommonMethods.WaitForVisibleElement(By.XPath("//app-cart//span[normalize-space(.)='Shipping']/following-sibling::span")).Text.Trim();

        public decimal GetTotal() => CommonMethods.ParseMoney(
            CommonMethods.WaitForVisibleElement(By.CssSelector("app-cart .col-md-4 .fw-bold.fs-5 > span:last-child")).Text
        );

        public bool IsMinusDisabled() => !CommonMethods.WaitForVisibleElement(GetRow(), By.CssSelector(".gap-2.me-3 > button:first-child")).Enabled;

        public bool IsEmpty() => driver.FindElements(emptyMessage).Any(e => e.Displayed && e.Text.Trim() == "Your cart is empty");

        // Confirm cleanup with a fresh successful cart load, not only an empty-looking screen
        public void Clear()
        {
            Open();
            if (GetRowCount() > 0)
            {
                BeginOperation();
                CommonMethods.ClickOnce(By.CssSelector("app-cart .card-footer button.btn-outline-danger"));
                var response = WaitForResponse(GlobalConstants.CartApi);
                if (response.Status != 200)
                    throw new InvalidOperationException($"Clear Cart returned HTTP {response.Status}");
                CommonMethods.CreateFluentWait(driver).Until(d => IsEmpty());
                Open();
            }

            if (GetRowCount() != 0 || !IsEmpty() || new NavbarPage(driver).GetCartCount() != 0)
                throw new InvalidOperationException("The dedicated cart was not verified empty");
        }

        public (int Status, string Body) IncreaseOnce()
        {
            BeginOperation();
            CommonMethods.ClickOnce(By.CssSelector("app-cart .col-md-8 .card-body .gap-2.me-3 > button:last-child"));
            return WaitForResponse(GlobalConstants.CartItemsApi + "/");
        }

        public void WaitForQuantity(int expected)
        {
            CommonMethods.CreateFluentWait(driver).Until(d => GetRowCount() == 1 && GetQuantity() == expected);
            new NavbarPage(driver).WaitForCartCount(expected);
        }

        public void Dispose() => observer.Dispose();
    }
}
