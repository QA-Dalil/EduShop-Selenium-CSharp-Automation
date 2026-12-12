using EduShopTest.Data;
using EduShopTest.Helpers;
using OpenQA.Selenium;
using System.Globalization;

namespace EduShopTest.POM
{
    // Uses the real product quantity input when a cart button cannot exercise an invalid value
    internal class ProductDetailsPage
    {
        private readonly IWebDriver driver;
        private readonly By quantity = By.CssSelector("app-product-detail input[type='number']");
        private readonly By add = By.CssSelector("app-product-detail .col-md-7 button.btn-primary.px-4");

        public ProductDetailsPage(IWebDriver driver) { this.driver = driver; }

        public void Open(int productId)
        {
            CommonMethods.NavigateToURL($"{GlobalConstants.baseUrl}/products/{productId}");
            CommonMethods.WaitForVisibleElement(quantity);
        }

        public string GetName() => CommonMethods.WaitForVisibleElement(By.CssSelector("app-product-detail h2")).Text.Trim();
        public int GetStock()
        {
            string? maximum = CommonMethods.WaitForVisibleElement(quantity).GetDomAttribute("max");
            if (!int.TryParse(maximum, NumberStyles.Integer, CultureInfo.InvariantCulture, out int stock))
                throw new InvalidOperationException("The product quantity input must expose a numeric stock maximum");
            return stock;
        }
        public decimal GetPrice() => CommonMethods.ParseMoney(CommonMethods.WaitForVisibleElement(
            By.CssSelector("app-product-detail span.fw-bold.fs-3")).Text);

        // Keyboard entry preserves the genuine Angular binding and HTML constraints
        public void EnterQuantity(int value)
        {
            var input = CommonMethods.WaitForInteractableElement(quantity);
            input.SendKeys(Keys.Control + "a");
            input.SendKeys(value.ToString(CultureInfo.InvariantCulture));
            input.SendKeys(Keys.Tab);
            CommonMethods.CreateFluentWait(driver).Until(d =>
                d.FindElement(quantity).GetDomProperty("value") == value.ToString(CultureInfo.InvariantCulture));
        }

        public void AddOnce()
        {
            CommonMethods.ClickOnce(add);
        }

        public string GetVisibleFeedback()
        {
            var messages = driver.FindElements(By.CssSelector("app-product-detail .alert"))
                .Where(e => e.Displayed).Select(e => e.Text.Trim()).ToList();
            return messages.Count == 0 ? "none" : string.Join("; ", messages);
        }

        public void WaitForSuccess()
        {
            CommonMethods.CreateFluentWait(driver).Until(d =>
                d.FindElements(By.CssSelector("app-product-detail .alert-success")).Any(e =>
                    e.Displayed && e.Text.Trim() == "Added to cart!"));
        }
    }
}
