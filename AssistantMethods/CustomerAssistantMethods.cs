using AventStack.ExtentReports;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.AssistantMethods
{
    // Shares customer registration, login and admin session switching
    internal class CustomerAssistantMethods
    {
        public static TestUser RegisterCustomer(TestUser? customer = null, ExtentTest? test = null)
        {
            customer ??= RegisterAssistantMethods.ReadRegisterDataFromExcel(CommonMethods.GetTestDataRows(GlobalConstants.RegisterSheet).First());
            CommonMethods.ClearSession();
            CommonMethods.NavigateToURL(GlobalConstants.registerLink);
            test?.Info("Opened registration and submitted the unique customer form");
            RegisterAssistantMethods.FillRegisterForm(customer);
            VerifyCustomer(customer);
            test?.Info("Registered a unique customer and verified the authenticated account");
            return customer;
        }

        public static void Login(TestUser customer, ExtentTest? test = null)
        {
            CommonMethods.ClearSession();
            CommonMethods.NavigateToURL(GlobalConstants.loginLink);
            test?.Info("Cleared the session, opened login and submitted the customer credentials");
            LoginAssistantMethods.FillLoginForm(customer);
            VerifyCustomer(customer);
            test?.Info("Logged in separately and verified the same customer identity");
        }

        private static void VerifyCustomer(TestUser customer)
        {
            Assert.IsTrue(CommonMethods.WaitForUrl(GlobalConstants.homePageUrl), "The customer must reach home");
            var navbar = new NavbarPage(ManageDriver.driver);
            Assert.IsTrue(navbar.IsUserLoggedIn(), "The customer account dropdown must be visible");
            Assert.AreEqual(customer.FirstName, navbar.GetLoggedInUserName());
        }

        public static void LoginAdmin(ExtentTest? test = null)
        {
            string email = ReadSetting(GlobalConstants.AdminEmailVariable);
            string password = ReadSetting(GlobalConstants.AdminPasswordVariable);
            CommonMethods.ClearSession();
            CommonMethods.NavigateToURL(GlobalConstants.loginLink);
            LoginAssistantMethods.FillLoginForm(new TestUser { Email = email, Password = password });
            Assert.IsTrue(CommonMethods.WaitForUrl(GlobalConstants.adminPageUrl), "Admin login must reach the dashboard");
            new AdminDashboardPage().WaitForReady();
            test?.Info("Logged in as admin and verified the dashboard without reloading it");
        }

        private static string ReadSetting(string name)
        {
            string? value = Environment.GetEnvironmentVariable(name) ?? Environment.GetEnvironmentVariable(name, EnvironmentVariableTarget.User);
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException($"Configure the Windows user environment variable {name}");
            return value;
        }
    }
}
