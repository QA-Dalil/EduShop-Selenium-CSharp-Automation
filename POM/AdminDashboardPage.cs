using EduShopTest.Data;
using EduShopTest.Helpers;
using OpenQA.Selenium;

namespace EduShopTest.POM
{
    // Models dashboard readiness and navigation between admin sections
    internal class AdminDashboardPage
    {
        private readonly By heading = By.CssSelector("app-admin-dashboard main h3");
        private readonly By stats = By.CssSelector("app-admin-dashboard .stat-card");
        private readonly By products = By.XPath("//app-admin-dashboard//nav//button[normalize-space()='Products']");
        private readonly By orders = By.XPath("//app-admin-dashboard//nav//button[normalize-space()='Orders']");

        public void Open()
        {
            CommonMethods.NavigateToURL(GlobalConstants.adminPageUrl);
            WaitForReady();
        }

        public void WaitForReady()
        {
            CommonMethods.WaitForVisibleElement(heading);
            CommonMethods.WaitForVisibleElement(stats);
        }

        public void OpenProducts() => CommonMethods.ClickWhenReady(products);

        public void OpenOrders() => CommonMethods.ClickWhenReady(orders);

        public bool IsVisible() => ManageDriver.driver.FindElements(heading).Any(e => e.Displayed);
    }
}
