using EduShopTest.Data;
using EduShopTest.Helpers;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Text.RegularExpressions;

namespace EduShopTest.POM
{
    // Models shipping inputs, checkout feedback and order confirmation
    internal class CheckoutPage
    {
        private readonly By address = By.CssSelector("app-checkout textarea[formcontrolname='shippingAddress']");
        private readonly By payment = By.CssSelector("app-checkout select[formcontrolname='paymentMethod']");
        private readonly By submit = By.CssSelector("app-checkout button[type='submit']");
        private readonly By required = By.CssSelector("app-checkout .invalid-feedback");
        private readonly By error = By.CssSelector("app-checkout .alert-danger");
        private readonly By confirmation = By.CssSelector("app-checkout h3");
        private readonly By orderNumber = By.CssSelector("app-checkout .text-center p.text-muted");
        private readonly By total = By.CssSelector("app-checkout .col-md-5 .fw-bold span:last-child");

        public void Open()
        {
            CommonMethods.NavigateToURL(GlobalConstants.checkoutPageUrl);
            CommonMethods.WaitForInteractableElement(submit);
        }

        public void Fill(TestCheckout data)
        {
            var input = CommonMethods.WaitForInteractableElement(address);
            input.Clear();
            input.SendKeys(data.ShippingAddress);
            new SelectElement(CommonMethods.WaitForInteractableElement(payment)).SelectByValue(data.PaymentMethod);
        }

        public decimal GetTotal() => CommonMethods.ParseMoney(CommonMethods.WaitForVisibleElement(total).Text);

        public void Submit() => CommonMethods.ClickOnce(submit);

        public bool IsFormInvalid() => CommonMethods.WaitAndFindElement(address).GetDomAttribute("class")?.Split(' ').Contains("ng-invalid") == true;

        public (int Status, string Body) SubmitAndGetResponse()
        {
            using var observer = new UiResponseObserver(ManageDriver.driver, GlobalConstants.OrderApi);
            Submit();
            return observer.WaitForResponse(GlobalConstants.OrderApi, "POST");
        }

        public string GetRequiredMessage() => CommonMethods.WaitForVisibleElement(required).Text.Trim();

        public string GetErrorMessage() => CommonMethods.WaitForVisibleElement(error).Text.Trim();

        public string GetConfirmation() => CommonMethods.WaitForVisibleElement(confirmation).Text.Trim();

        public int GetOrderId()
        {
            string text = CommonMethods.WaitForVisibleElement(orderNumber).Text;
            return int.Parse(Regex.Match(text, @"#(\d+)").Groups[1].Value);
        }
    }
}
