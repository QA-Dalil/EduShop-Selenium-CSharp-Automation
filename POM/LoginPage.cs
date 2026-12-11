
using EduShopTest.Helpers;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduShopTest.POM
{
    // Represents the login page using the Page Object Model pattern
    // Encapsulates element locators, login actions, and validation messages
    internal class LoginPage
    {
        // WebDriver instance associated with the login page
        IWebDriver driver;

        // Initializes the page object with the provided WebDriver instance
        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        // Locators for login input fields, submit button, and error alert
        private By email = By.XPath("//input[@type='email']");
        private By password = By.XPath("//input[@type='password']");
        private By loginButton = By.XPath("//button[@type='submit']");
        private By errorAlert = By.CssSelector(".alert-danger");

        // Waits for the email input field and enters the provided email address
        public void EnterEmail(string value)
        {
            CommonMethods.WaitForInteractableElement(email).SendKeys(value);
        }

        // Waits for the password input field and enters the provided password
        public void EnterPassword(string value)
        {
            CommonMethods.WaitForInteractableElement(password).SendKeys(value);
        }

        // Clicks the submit button to attempt customer authentication
        public void ClickSubmitButton()
        {
            CommonMethods.ClickWhenReady(loginButton);
        }

        // Retrieves the login error message displayed after an unsuccessful login attempt
        // Used by test methods to compare the actual and expected error messages
        public string GetErrorMessage()
        {
            return CommonMethods.WaitForVisibleElement(errorAlert).Text;
        }

        // Locators for field-level validation messages displayed below the input fields
        private readonly By emailValidation = By.XPath(
            "//input[@formcontrolname='email']/following-sibling::div[@class='invalid-feedback']");

        private readonly By passwordValidation = By.XPath(
            "//input[@formcontrolname='password']/following-sibling::div[@class='invalid-feedback']");

        // Retrieves the email validation message for empty or invalid email input
        public string GetEmailValidationMessage()
        {
            return CommonMethods.WaitForVisibleElement(emailValidation).Text;
        }

        // Retrieves the password validation message for empty or invalid password input
        public string GetPasswordValidationMessage()
        {
            return CommonMethods.WaitForVisibleElement(passwordValidation).Text;
        }
    }
}
