using EduShopTest.Data;
using EduShopTest.Helpers;
using OpenQA.Selenium;

namespace EduShopTest.POM
{
    // Loads customer orders and reads the matching order details
    internal class OrdersPage
    {
        private readonly By loading = By.CssSelector("app-orders .spinner-overlay");
        private readonly By heading = By.CssSelector("app-orders h2");
        private readonly By status = By.CssSelector(".card-header .badge");
        private readonly By total = By.CssSelector(".card-body .fs-5.fw-bold");
        private readonly By cards = By.CssSelector("app-orders .order-card");
        private readonly By contents = By.CssSelector(".card-body");

        private By Order(int id) => By.XPath($"//app-orders//div[contains(@class,'order-card')][.//strong[normalize-space()='Order #{id}']]");

        public void Open()
        {
            using var observer = new UiResponseObserver(ManageDriver.driver, GlobalConstants.OrderApi);
            CommonMethods.NavigateToURL(GlobalConstants.ordersPageUrl);
            var response = observer.WaitForResponse(GlobalConstants.OrderApi, "GET");
            Assert.AreEqual(200, response.Status, "My Orders must load successfully");
            using var json = System.Text.Json.JsonDocument.Parse(response.Body);
            int count = json.RootElement.GetArrayLength();
            CommonMethods.CreateFluentWait(ManageDriver.driver).Until(d => d.FindElements(cards).Count == count);
            CommonMethods.WaitForVisibleElement(heading);
            CommonMethods.CreateFluentWait(ManageDriver.driver).Until(d => d.FindElements(loading).Count == 0);
        }

        public int GetCount() => ManageDriver.driver.FindElements(cards).Count;

        public void WaitForOrder(int id) => CommonMethods.WaitForVisibleElement(Order(id));

        public string GetStatus(int id) => CommonMethods.WaitForVisibleElement(CommonMethods.WaitForVisibleElement(Order(id)), status).Text.Trim();

        public decimal GetTotal(int id) => CommonMethods.ParseMoney(CommonMethods.WaitForVisibleElement(CommonMethods.WaitForVisibleElement(Order(id)), total).Text);

        public string GetContents(int id) => CommonMethods.WaitForVisibleElement(CommonMethods.WaitForVisibleElement(Order(id)), contents).Text;
    }
}
