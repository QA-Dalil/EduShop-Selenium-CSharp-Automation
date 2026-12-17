using EduShopTest.Data;
using EduShopTest.Helpers;
using OpenQA.Selenium;

namespace EduShopTest.POM
{
    // Reads the persisted wishlist and removes the case-owned item
    internal class WishlistPage
    {
        private readonly By names = By.CssSelector("app-wishlist .card-title");
        private readonly By loading = By.CssSelector("app-wishlist .spinner-overlay");
        private readonly By heading = By.CssSelector("app-wishlist h2");
        private readonly By remove = By.CssSelector("app-wishlist .card-footer button.btn-outline-danger");

        public void Open()
        {
            using var observer = new UiResponseObserver(ManageDriver.driver, GlobalConstants.WishlistApi);
            CommonMethods.NavigateToURL(GlobalConstants.wishlistPageUrl);
            var response = observer.WaitForResponse(GlobalConstants.WishlistApi, "GET");
            Assert.AreEqual(200, response.Status, "The wishlist must load successfully");
            using var json = System.Text.Json.JsonDocument.Parse(response.Body);
            int count = json.RootElement.GetProperty("items").GetArrayLength();
            CommonMethods.CreateFluentWait(ManageDriver.driver).Until(d => d.FindElements(names).Count == count);
            CommonMethods.WaitForVisibleElement(heading);
            CommonMethods.CreateFluentWait(ManageDriver.driver).Until(d => d.FindElements(loading).Count == 0);
        }

        public void WaitForProduct(string name) => CommonMethods.CreateFluentWait(ManageDriver.driver).Until(
            d => d.FindElements(names).Any(e => e.Displayed && e.Text.Trim() == name)
        );

        public IReadOnlyList<string> GetNames() => ManageDriver.driver.FindElements(names).Select(e => e.Text.Trim()).ToList();

        public void ClearOwnedWishlist()
        {
            Open();
            if (GetNames().Count > 0)
                RemoveOnlyProduct();
        }

        public void RemoveOnlyProduct()
        {
            Assert.AreEqual(1, ManageDriver.driver.FindElements(remove).Count, "Remove only the single test-created wishlist item");
            CommonMethods.ClickOnce(remove);
            CommonMethods.CreateFluentWait(ManageDriver.driver).Until(d => d.FindElements(names).Count == 0);
        }
    }
}
