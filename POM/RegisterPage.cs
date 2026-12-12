using EduShopTest.Helpers;
using OpenQA.Selenium;

namespace EduShopTest.POM
{
    // Represents the customer registration page using the Page Object Model pattern
    // Encapsulates registration form locators and customer registration actions
    internal class RegisterPage
    {
        // Locators for the five required registration fields
        // Scoped to the registration component to avoid matching unrelated elements
        private readonly By firstName = By.CssSelector("app-register input[formcontrolname='firstName']");
        private readonly By lastName = By.CssSelector("app-register input[formcontrolname='lastName']");
        private readonly By email = By.CssSelector("app-register input[formcontrolname='email']");
        private readonly By password = By.CssSelector("app-register input[formcontrolname='password']");
        private readonly By confirmPassword = By.CssSelector("app-register input[formcontrolname='confirmPassword']");

        // Locator for the Create Account submit button
        private readonly By registerButton = By.CssSelector("app-register button[type='submit']");

        public void EnterFirstName(string value)
        {
            CommonMethods.WaitForInteractableElement(firstName).SendKeys(value);
        }

        public void EnterLastName(string value)
        {
            CommonMethods.WaitForInteractableElement(lastName).SendKeys(value);
        }

        public void EnterEmail(string value)
        {
            CommonMethods.WaitForInteractableElement(email).SendKeys(value);
        }

        public void EnterPassword(string value)
        {
            CommonMethods.WaitForInteractableElement(password).SendKeys(value);
        }

        public void EnterConfirmPassword(string value)
        {
            CommonMethods.WaitForInteractableElement(confirmPassword).SendKeys(value);
        }

        // Submits the registration form by clicking the Create Account button
        // Successful registration automatically authenticates the customer
        // and redirects to the home page
        public void ClickSubmitButton()
        {
            CommonMethods.ClickWhenReady(registerButton);
        }
    }
}
