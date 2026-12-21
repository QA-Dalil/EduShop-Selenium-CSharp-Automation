using EduShopTest.Helpers;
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

        public void SetStatus(int id, string status)
        {
            var row = CommonMethods.WaitForVisibleElement(Order(id));
            new SelectElement(row.FindElement(select)).SelectByText(status);
            CommonMethods.CreateFluentWait(ManageDriver.driver).Until(
                d => d.FindElement(Order(id)).FindElement(badge).Text.Trim() == status
            );
        }
    }
}
