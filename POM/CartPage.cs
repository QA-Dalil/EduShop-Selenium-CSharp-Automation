using EduShopTest.Data;
using EduShopTest.Helpers;
using OpenQA.Selenium;
using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace EduShopTest.POM
{
    // Owns cart UI operations and observes their completion without issuing API requests
    internal class CartPage : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly INetwork network;
        private readonly ConcurrentQueue<(string Path, int Status, string Body)> responses = new();
        private readonly By rows = By.CssSelector(
            "app-cart .col-md-8 .card-body > .d-flex.align-items-center.py-3.border-bottom");
        private readonly By quantity = By.CssSelector(".gap-2.me-3 > span.fw-bold");
        private readonly By emptyMessage = By.CssSelector("app-cart h4.mt-3.text-muted");
        private readonly By itemsLabel = By.XPath("//app-cart//span[starts-with(normalize-space(.),'Items (')]");

        // Observe only responses initiated by genuine UI operations without issuing API requests
        public CartPage(IWebDriver driver)
        {
            this.driver = driver;
            network = driver.Manage().Network;
            network.NetworkResponseReceived += OnResponse;
            try { network.StartMonitoring().GetAwaiter().GetResult(); }
            catch
            {
                network.NetworkResponseReceived -= OnResponse;
                throw;
            }
        }

        private void OnResponse(object? sender, NetworkResponseReceivedEventArgs e)
        {
            // All cart actions return JSON while CORS preflight returns an empty HTTP 204
            if (e.ResponseStatusCode == 204) return;
            if (Uri.TryCreate(e.ResponseUrl, UriKind.Absolute, out var url) &&
                url.AbsolutePath.StartsWith("/api/cart", StringComparison.Ordinal))
                responses.Enqueue((url.AbsolutePath, Convert.ToInt32(e.ResponseStatusCode), e.ResponseBody ?? ""));
        }

        public void BeginOperation()
        {
            while (responses.TryDequeue(out _)) { }
        }

        // Completion requires a real response so unchanged UI is never proof of rejection
        // A trailing slash matches the server-generated item ID used by quantity updates
        public (int Status, string Body) WaitForResponse(string path)
        {
            (int Status, string Body)? result = null;
            CommonMethods.CreateFluentWait(driver).Until(d =>
            {
                while (responses.TryDequeue(out var response))
                    if (response.Path == path ||
                        (path.EndsWith('/') && response.Path.StartsWith(path, StringComparison.Ordinal)))
                    {
                        result = (response.Status, response.Body);
                        return true;
                    }
                return false;
            });
            return result!.Value;
        }

        public void Open()
        {
            BeginOperation();
            CommonMethods.NavigateToURL(GlobalConstants.cartPageUrl);
            var response = WaitForResponse("/api/cart");
            if (response.Status != 200)
                throw new InvalidOperationException($"Cart load returned HTTP {response.Status}");
            using var json = JsonDocument.Parse(response.Body);
            int count = json.RootElement.GetProperty("items").GetArrayLength();
            int totalItems = json.RootElement.GetProperty("totalItems").GetInt32();
            CommonMethods.CreateFluentWait(driver).Until(d =>
                d.FindElements(By.CssSelector("app-cart .spinner-overlay")).Count == 0 &&
                GetRowCount() == count && (count > 0 || IsEmpty()));
            new NavbarPage(driver).WaitForCartCount(totalItems);
        }

        public int GetRowCount() => driver.FindElements(rows).Count;
        private IWebElement GetRow() => driver.FindElements(rows).Single();
        public string GetProductName() => GetRow().FindElement(By.CssSelector(".flex-grow-1 h6.mb-0")).Text.Trim();
        public int GetQuantity() => int.Parse(GetRow().FindElement(quantity).Text.Trim());
        public decimal GetUnitPrice() => CommonMethods.ParseMoney(GetRow().FindElement(By.CssSelector(".flex-grow-1 > small.text-muted")).Text);
        public decimal GetSubtotal() => CommonMethods.ParseMoney(GetRow().FindElement(By.CssSelector(".text-end.me-3 > .fw-bold")).Text);
        public int GetSummaryCount() => int.Parse(Regex.Match(driver.FindElement(itemsLabel).Text, @"\d+").Value);
        public decimal GetSummaryAmount() => CommonMethods.ParseMoney(driver.FindElement(By.XPath(
            "//app-cart//span[starts-with(normalize-space(.),'Items (')]/following-sibling::span")).Text);
        public string GetShipping() => driver.FindElement(By.XPath(
            "//app-cart//span[normalize-space(.)='Shipping']/following-sibling::span")).Text.Trim();
        public decimal GetTotal() => CommonMethods.ParseMoney(driver.FindElement(By.CssSelector(
            "app-cart .col-md-4 .fw-bold.fs-5 > span:last-child")).Text);
        public bool IsMinusDisabled() => !GetRow().FindElement(By.CssSelector(
            ".gap-2.me-3 > button:first-child")).Enabled;
        public bool IsEmpty() => driver.FindElements(emptyMessage).Any(e => e.Displayed && e.Text.Trim() == "Your cart is empty");

        // Confirm clearing through DELETE and a fresh successful GET as well as the rendered empty state
        public void Clear()
        {
            Open();
            if (GetRowCount() > 0)
            {
                BeginOperation();
                CommonMethods.ClickOnce(By.CssSelector("app-cart .card-footer button.btn-outline-danger"));
                var response = WaitForResponse("/api/cart");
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
            CommonMethods.ClickOnce(By.CssSelector(
                "app-cart .col-md-8 .card-body .gap-2.me-3 > button:last-child"));
            return WaitForResponse("/api/cart/items/");
        }

        public void WaitForQuantity(int expected)
        {
            CommonMethods.CreateFluentWait(driver).Until(d => GetRowCount() == 1 && GetQuantity() == expected);
            new NavbarPage(driver).WaitForCartCount(expected);
        }

        public void Dispose()
        {
            try { network.StopMonitoring().GetAwaiter().GetResult(); }
            finally { network.NetworkResponseReceived -= OnResponse; }
        }
    }
}
