using AventStack.ExtentReports;
using EduShopTest.AssistantMethods;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.TestMethods
{
    // Verifies valid login, incorrect passwords and required fields from Excel
    [TestClass]
    public class LoginTestMethod
    {
        public static IEnumerable<object[]> LoginCases => CommonMethods.GetExcelCases(GlobalConstants.LoginSheet, 5);

        public static string CaseDisplayName(System.Reflection.MethodInfo method, object[] data) => CommonMethods.ExcelCaseDisplayName(method, data);

        [TestMethod]
        [DynamicData(nameof(LoginCases), DynamicDataDisplayName = nameof(CaseDisplayName))]
        public void TestDataDrivenLogin_SEL01(int row, string caseName)
        {
            var node = ReportManager.CreateDataCase("SEL-01 – Data-Driven Login", caseName, row);
            try
            {
                if (row == 0)
                {
                    CommonMethods.GetTestDataRows(GlobalConstants.LoginSheet);
                    throw new InvalidDataException("Excel data could not be discovered");
                }

                TestUser user = LoginAssistantMethods.ReadLoginDataFromExcel(row);
                if (string.IsNullOrWhiteSpace(user.TestCaseId) || string.IsNullOrWhiteSpace(user.ExpectedResult))
                    throw new InvalidDataException($"Login row {row} requires TestCaseId and ExpectedResult");
                // Blank credentials are intentional only for required-field validation
                if ((user.ExpectedResult == "Success" || user.ExpectedResult == "InvalidCredentials")
                    && (string.IsNullOrWhiteSpace(user.Email) || string.IsNullOrWhiteSpace(user.Password)))
                    throw new InvalidDataException($"Login row {row} requires email and password for {user.ExpectedResult}");
                node.Log(Status.Info, $"Loaded test case {user.TestCaseId}.");
                if (user.ExpectedResult == "Success" || user.ExpectedResult == "InvalidCredentials")
                {
                    var customer = LoginAssistantMethods.PrepareLoginCustomer(user);
                    user.Email = customer.Email;
                    user.FirstName = customer.FirstName;
                    node.Info(
                        "Used the Excel email as a unique-address template and created this case's customer; retained the Excel login password"
                    );
                }

                CommonMethods.ClearSession();
                CommonMethods.NavigateToURL(GlobalConstants.loginLink);
                node.Log(Status.Info, "Navigated to login page.");
                LoginAssistantMethods.FillLoginForm(user);
                node.Log(Status.Info, "Attempted to submit the login form.");
                switch (user.ExpectedResult)
                {
                    case "Success":
                        Assert.IsTrue(
                            CommonMethods.WaitForUrl(GlobalConstants.homePageUrl),
                            $"Expected the home page, but got {ManageDriver.driver.Url}."
                        );
                        node.Log(Status.Info, "Redirected to the home page.");
                        var navbar = new NavbarPage(ManageDriver.driver);
                        Assert.IsTrue(navbar.IsUserLoggedIn(), "The account dropdown should appear after login.");
                        Assert.AreEqual(user.FirstName, navbar.GetLoggedInUserName());
                        break;
                    case "InvalidCredentials":
                        var loginPage = new LoginPage();
                        string actualError = loginPage.GetErrorMessage();
                        Assert.AreEqual(
                            "Invalid email or password.",
                            actualError.Trim(),
                            $"Expected the invalid-credentials message, actual: '{actualError}'"
                        );
                        node.Log(Status.Info, $"Verified login error: {actualError}");
                        break;
                    case "RequiredFields":
                        var requiredFieldsPage = new LoginPage();
                        Assert.AreEqual("Valid email is required.", requiredFieldsPage.GetEmailValidationMessage());
                        Assert.AreEqual("Password is required.", requiredFieldsPage.GetPasswordValidationMessage());
                        break;
                    default:
                        Assert.Fail($"Unknown ExpectedResult: '{user.ExpectedResult}'.");
                        break;
                }

                node.Pass("The actual result matched the expected result");
            }
            catch (Exception ex)
            {
                ReportManager.FailTest(node, ex);
                throw;
            }
        }
    }
}
