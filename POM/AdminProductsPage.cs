using EduShopTest.Data;
using EduShopTest.Helpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Globalization;
using System.Text.Json;

namespace EduShopTest.POM
{
    // Creates and removes uniquely named products through the admin UI
    internal class AdminProductsPage
    {
        private readonly By add = By.XPath("//app-admin-dashboard//button[contains(normalize-space(),'Add Product')]");
        private readonly By name = By.CssSelector("app-admin-dashboard input[formcontrolname='name']");
        private readonly By description = By.CssSelector("app-admin-dashboard textarea[formcontrolname='description']");
        private readonly By price = By.CssSelector("app-admin-dashboard input[formcontrolname='price']");
        private readonly By stock = By.CssSelector("app-admin-dashboard input[formcontrolname='stock']");
        private readonly By category = By.CssSelector("app-admin-dashboard select[formcontrolname='categoryId']");
        private readonly By save = By.CssSelector("app-admin-dashboard form button[type='submit']");
        private readonly By idCell = By.CssSelector("td:first-child");

        private By DeleteButton(int id) => By.XPath($"//app-admin-dashboard//tbody/tr[td[1][normalize-space()='{id}']]//button[contains(@class,'btn-outline-danger')]");

        private By ProductRow(int id) => By.XPath($"//app-admin-dashboard//tbody/tr[td[1][normalize-space()='{id}']]");

        private By ProductRow(string value) => By.XPath($"//app-admin-dashboard//tbody/tr[td[2][normalize-space()='{value}']]");

        public void Open()
        {
            new AdminDashboardPage().OpenProducts();
            CommonMethods.WaitForVisibleElement(add);
            CommonMethods.WaitForVisibleElement(By.CssSelector("app-admin-dashboard tbody tr"));
        }

        public int Create(TestAdminProduct data)
        {
            CommonMethods.ClickOnce(add);
            Enter(name, data.Name);
            Enter(description, data.Description);
            Enter(price, data.Price.ToString(CultureInfo.InvariantCulture));
            Enter(stock, data.Stock.ToString(CultureInfo.InvariantCulture));
            CommonMethods.CreateFluentWait(ManageDriver.driver).Until(
                d => new SelectElement(d.FindElement(category)).Options.Any(o => o.Text.Trim() == data.Category)
            );
            new SelectElement(CommonMethods.WaitForInteractableElement(category)).SelectByText(data.Category);
            using var observer = new UiResponseObserver(ManageDriver.driver, GlobalConstants.ProductApi);
            CommonMethods.ClickOnce(save);
            var response = observer.WaitForResponse(GlobalConstants.ProductApi, "POST");
            Assert.AreEqual(201, response.Status, "Creating a product must return HTTP 201");
            using var json = JsonDocument.Parse(response.Body);
            // Record ownership before waiting for the UI row, so a rendering failure can still be cleaned up
            data.Id = json.RootElement.GetProperty("id").GetInt32();
            int displayedId = int.Parse(CommonMethods.WaitForVisibleElement(ProductRow(data.Name)).FindElement(idCell).Text);
            Assert.AreEqual(data.Id, displayedId, "The created response and admin row must identify the same product");
            return data.Id;
        }

        public void DeleteIfPresent(TestAdminProduct data)
        {
            // Recover only the generated product name if the creation response was unavailable
            if (data.Id == 0)
            {
                CommonMethods.WaitAndFindElement(By.CssSelector("app-admin-dashboard tbody tr"));
                var matches = ManageDriver.driver.FindElements(ProductRow(data.Name));
                if (matches.Count == 0)
                    return;
                Assert.AreEqual(1, matches.Count, "A generated product name must be unique");
                data.Id = int.Parse(matches.Single().FindElement(idCell).Text);
            }

            Delete(data.Id);
        }

        public void Delete(int id)
        {
            CommonMethods.ClickOnce(DeleteButton(id));
            CommonMethods.CreateFluentWait(ManageDriver.driver).Until(d =>
            {
                try
                {
                    d.SwitchTo().Alert().Accept();
                    return true;
                }
                catch (NoAlertPresentException)
                {
                    return false;
                }
            });
            CommonMethods.CreateFluentWait(ManageDriver.driver).Until(d => d.FindElements(ProductRow(id)).Count == 0);
        }

        private static void Enter(By by, string value)
        {
            var element = CommonMethods.WaitForInteractableElement(by);
            element.Clear();
            element.SendKeys(value);
        }
    }
}
