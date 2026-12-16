using EduShopTest.Helpers;
using OpenQA.Selenium;

namespace EduShopTest.POM
{
    // Adds home-page search controls to the shared product list
    internal class HomePage : ProductListPage
    {
        private readonly By searchInput = By.CssSelector("app-home .hero-search input[type='text']");
        private readonly By searchButton = By.CssSelector("app-home .hero-search button.btn-primary");

        public HomePage(IWebDriver driver) : base(driver)
        {
        }

        public void EnterSearchKeyword(string keyword)
        {
            var input = CommonMethods.WaitForInteractableElement(searchInput);
            input.Clear();
            input.SendKeys(keyword);
        }

        public void ClickSearchButton() => CommonMethods.ClickWhenReady(searchButton);
    }
}
