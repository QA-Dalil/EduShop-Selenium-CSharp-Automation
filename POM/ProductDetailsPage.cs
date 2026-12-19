using EduShopTest.Data;
using EduShopTest.Helpers;
using OpenQA.Selenium;
using System.Globalization;

namespace EduShopTest.POM
{
    // Models product quantity, wishlist actions and customer reviews
    internal class ProductDetailsPage
    {
        private readonly IWebDriver driver;
        private readonly By quantity = By.CssSelector("app-product-detail input[type='number']");
        private readonly By add = By.CssSelector("app-product-detail .col-md-7 button.btn-primary.px-4");
        private readonly By wishlist = By.CssSelector("app-product-detail .col-md-7 button.btn-outline-danger");
        private readonly By success = By.CssSelector("app-product-detail .alert-success");
        private readonly By reviewText = By.CssSelector("app-product-detail textarea[formcontrolname='comment']");
        private readonly By reviewRating = By.CssSelector("app-product-detail select[formcontrolname='rating']");
        private readonly By reviewForm = By.CssSelector("app-product-detail form");
        private readonly By reviewSubmit = By.CssSelector("app-product-detail form button[type='submit']");
        private readonly By reviews = By.CssSelector("app-product-detail .card.mb-2.p-3");
        private readonly By filledStars = By.CssSelector(".bi-star-fill");

        private By Review(string text) => By.XPath($"//app-product-detail//div[contains(@class,'card')][p[normalize-space()='{text}']]");

        // Wait for the response and rendered review count before making assertions
        public void OpenReviews(int productId)
        {
            using var observer = new UiResponseObserver(driver, GlobalConstants.ReviewApi(productId));
            Open(productId);
            var response = observer.WaitForResponse(GlobalConstants.ReviewApi(productId), "GET");
            Assert.AreEqual(200, response.Status, "The product reviews must load successfully");
            using var json = System.Text.Json.JsonDocument.Parse(response.Body);
            int count = json.RootElement.GetArrayLength();
            CommonMethods.CreateFluentWait(driver).Until(d => d.FindElements(reviews).Count == count);
        }

        public void AddToWishlist()
        {
            CommonMethods.ClickOnce(wishlist);
            CommonMethods.CreateFluentWait(driver).Until(d => d.FindElements(success).Any(e => e.Text.Trim() == "Added to wishlist!"));
        }

        public void SubmitReview(string text, string rating)
        {
            var input = CommonMethods.WaitForInteractableElement(reviewText);
            input.Clear();
            input.SendKeys(text);
            new OpenQA.Selenium.Support.UI.SelectElement(CommonMethods.WaitForInteractableElement(reviewRating)).SelectByValue(rating);
            CommonMethods.ClickOnce(reviewSubmit);
        }

        public bool IsReviewInvalid() => CommonMethods.WaitAndFindElement(reviewForm).GetDomAttribute("class")?.Split(' ').Contains("ng-invalid") == true;

        public int ReviewCount() => driver.FindElements(reviews).Count;

        public void WaitForReview(string text) => CommonMethods.WaitForVisibleElement(Review(text));

        public int GetRating(string text) => CommonMethods.WaitForVisibleElement(Review(text)).FindElements(filledStars).Count;

        public ProductDetailsPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public void Open(int productId)
        {
            CommonMethods.NavigateToURL(GlobalConstants.ProductUrl(productId));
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

        public decimal GetPrice() => CommonMethods.ParseMoney(CommonMethods.WaitForVisibleElement(By.CssSelector("app-product-detail span.fw-bold.fs-3")).Text);

        // Keyboard entry preserves Angular binding and native input constraints
        public void EnterQuantity(int value)
        {
            var input = CommonMethods.WaitForInteractableElement(quantity);
            input.SendKeys(Keys.Control + "a");
            input.SendKeys(value.ToString(CultureInfo.InvariantCulture));
            input.SendKeys(Keys.Tab);
            CommonMethods.CreateFluentWait(driver).Until(
                d => d.FindElement(quantity).GetDomProperty("value") == value.ToString(CultureInfo.InvariantCulture)
            );
        }

        public void AddOnce()
        {
            CommonMethods.ClickOnce(add);
        }

        public string GetVisibleFeedback()
        {
            var messages = driver.FindElements(By.CssSelector("app-product-detail .alert")).Where(e => e.Displayed).Select(e => e.Text.Trim()).ToList();
            return messages.Count == 0 ? "none" : string.Join("; ", messages);
        }

        public void WaitForSuccess()
        {
            CommonMethods.CreateFluentWait(driver).Until(
                d => d.FindElements(By.CssSelector("app-product-detail .alert-success")).Any(
                    e => e.Displayed && e.Text.Trim() == "Added to cart!"
                )
            );
        }
    }
}
