
using EduShopTest.Helpers;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduShopTest.POM
{
    // Represents the customer registration page using the Page Object Model pattern
    // Encapsulates registration form locators and customer registration actions
    internal class RegisterPage
    {
        // WebDriver instance associated with the registration page
        private IWebDriver driver;

        // Initializes the page object with the provided WebDriver instance
        public RegisterPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        // Locators for the five required registration fields
        // Scoped to the registration component to avoid matching unrelated elements
        private By firstName = By.CssSelector("app-register input[formcontrolname='firstName']");
        private By lastName = By.CssSelector("app-register input[formcontrolname='lastName']");
        private By email = By.CssSelector("app-register input[formcontrolname='email']");
        private By password = By.CssSelector("app-register input[formcontrolname='password']");
        private By confirmPassword = By.CssSelector("app-register input[formcontrolname='confirmPassword']");

        // Locator for the Create Account submit button
        private By registerButton = By.CssSelector("app-register button[type='submit']");

        // Waits for the first name input and enters the customer's first name
        public void EnterFirstName(string value)
        {
            CommonMethods.WaitForInteractableElement(firstName).SendKeys(value);
        }

        // Waits for the last name input and enters the customer's last name
        public void EnterLastName(string value)
        {
            CommonMethods.WaitForInteractableElement(lastName).SendKeys(value);
        }

        // Enters the unique email address used to create a new customer account
        public void EnterEmail(string value)
        {
            CommonMethods.WaitForInteractableElement(email).SendKeys(value);
        }

        // Enters the password that satisfies the application password requirements
        public void EnterPassword(string value)
        {
            CommonMethods.WaitForInteractableElement(password).SendKeys(value);
        }

        // Enters the confirmation password which must match the original password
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
