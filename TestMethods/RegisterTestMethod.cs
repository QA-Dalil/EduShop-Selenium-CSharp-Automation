using AventStack.ExtentReports;
using EduShopTest.AssistantMethods;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduShopTest.TestMethods
{
    // Implements SEL-02 Customer Registration and Login
    // Verifies account creation using a unique email
    // and subsequent login using the newly registered credentials
    [TestClass]
    public class RegisterTestMethod
    {
        // Clears the browser session before executing the registration test
        [TestInitialize]
        public void StartClean()
        {
            CommonMethods.ClearSession();
        }

        [TestMethod]
        public void TestCustomerRegistrationAndLogin_SEL02()
        {
            // Create the main ExtentReports entry for the SEL-02 scenario
            var test = ReportManager.Extent.CreateTest(
                "SEL-02 – Customer Registration and Login",
                "Verify customer registration with a unique email and subsequent login.");

            try
            {
                // Read registration data from Excel and generate a unique email
                TestUser user = RegisterAssistantMethods.ReadRegisterDataFromExcel(2);

                test.Log(Status.Info, "Loaded customer registration data from Excel.");
                test.Log(Status.Info, $"Generated unique email: {user.Email}");

                // Navigate to the customer registration page
                CommonMethods.NavigateToURL(GlobalConstants.registerLink);
                test.Log(Status.Info, "Navigated to the registration page.");

                // Fill and submit the registration form
                RegisterAssistantMethods.FillRegisterForm(user);
                test.Log(Status.Info, "Submitted the customer registration form.");

                // Verify successful registration through the home page redirect
                // The application automatically logs in newly registered customers
                Assert.IsTrue(
                    CommonMethods.WaitForUrl(GlobalConstants.homePageUrl),
                    $"Expected the home page after registration, but got {ManageDriver.driver.Url}.");

                test.Log(Status.Info, "Redirected to the home page after registration.");

                // Verify that the newly registered customer is authenticated
                var navbar = new NavbarPage(ManageDriver.driver);

                Assert.IsTrue(
                    navbar.IsUserLoggedIn(),
                    "The account dropdown should appear after registration.");

                Assert.AreEqual(
                    user.FirstName,
                    navbar.GetLoggedInUserName(),
                    "The displayed customer name should match the registered first name.");

                test.Log(Status.Info, "Verified the registered customer account.");

                // Clear the automatic login session before testing login separately
                CommonMethods.ClearSession();
                test.Log(Status.Info, "Cleared the automatic login session.");

                // Navigate to the login page
                CommonMethods.NavigateToURL(GlobalConstants.loginLink);
                test.Log(Status.Info, "Navigated to the login page.");

                // Reuse the existing login assistant with the newly registered credentials
                LoginAssistantMethods.FillLoginForm(user);
                test.Log(Status.Info, "Submitted the login form using the new customer credentials.");

                // Verify successful login through the home page redirect
                Assert.IsTrue(
                    CommonMethods.WaitForUrl(GlobalConstants.homePageUrl),
                    $"Expected the home page after login, but got {ManageDriver.driver.Url}.");

                test.Log(Status.Info, "Redirected to the home page after login.");

                // Verify that the authenticated user is the newly registered customer
                Assert.IsTrue(
                    navbar.IsUserLoggedIn(),
                    "The account dropdown should appear after login.");

                Assert.AreEqual(
                    user.FirstName,
                    navbar.GetLoggedInUserName(),
                    "The logged-in customer name should match the registered first name.");

                test.Log(Status.Info, "Verified the logged-in customer identity.");

                // Mark the scenario as passed after all assertions succeed
                test.Pass("Customer registration and subsequent login completed successfully.");
            }
            catch (Exception ex)
            {
                // Record the failure and attach a screenshot to the HTML report
                ReportManager.FailTest(test, ex);

                // Rethrow the exception so MSTest also marks the scenario as failed
                throw;
            }
        }
    }
}
