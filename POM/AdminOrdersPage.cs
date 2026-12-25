using EduShopTest.Helpers;
using EduShopTest.Data;
using System.Text.Json;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace EduShopTest.POM
{
    // Models the admin order table and its status selector
    internal class AdminOrdersPage
    {
        private readonly By select = By.CssSelector("select");
        private readonly By badge = By.CssSelector(".badge");

        private By Order(int id) => By.XPath($"//app-admin-dashboard//tbody/tr[td[1][normalize-space()='{id}']]");

        public void Open() => new AdminDashboardPage().OpenOrders();

        public string SetStatus(int id, string status)
        {
            var row = CommonMethods.WaitForVisibleElement(Order(id));
            using var observer = new UiResponseObserver(ManageDriver.driver, GlobalConstants.OrderApi);
            new SelectElement(row.FindElement(select)).SelectByText(status);
            var response = observer.WaitForResponse($"{GlobalConstants.OrderApi}/{id}/status", "PUT");
            Assert.AreEqual(200, response.Status, "Updating the order status must succeed");
            using var json = JsonDocument.Parse(response.Body);
            string actualStatus = json.RootElement.GetProperty("status").GetString()!;
            CommonMethods.CreateFluentWait(ManageDriver.driver).Until(
                d => d.FindElement(Order(id)).FindElement(badge).Text.Trim() == actualStatus
            );
            return actualStatus;
        }
    }
}
