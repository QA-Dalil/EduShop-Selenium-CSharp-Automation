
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
    // Implements SEL-01 Data-Driven Login using test data from Excel
    // Verifies successful login, invalid credentials, and required field validation
    [TestClass]
    public class LoginTestMethod
    {
        // Clears the browser session before executing each test method
        // Prevents previous authentication state from affecting the test results
        [TestInitialize]
        public void StartClean()
        {
            CommonMethods.ClearSession();
        }

        // Executes multiple login test cases using Excel data
        // Validates the actual behavior against the expected result of each row
        [TestMethod]
        public void TestDataDrivenLogin_SEL01()
        {
            // Create the main ExtentReports entry for the SEL-01 scenario
            var test = ReportManager.Extent.CreateTest(
                "SEL-01 – Data-Driven Login",
                "Verify login behavior for valid, invalid, and empty credentials.");

            // Collect failed test cases so all Excel rows can be executed
            var failures = new List<string>();

            List<int> dataRows;
            try
            {
                dataRows = CommonMethods.GetTestDataRows(GlobalConstants.LoginSheet);
            }
            catch (Exception ex)
            {
                ReportManager.FailTest(test, ex);
                throw;
            }

            foreach (int row in dataRows)
            {
                // Create exactly one descriptive node, or a fallback when Excel data is invalid
                ExtentTest? node = null;

                try
                {
                    // Read the customer credentials and expected result from Excel
                    TestUser user = LoginAssistantMethods.ReadLoginDataFromExcel(row);

                    if (string.IsNullOrWhiteSpace(user.TestCaseId) ||
                        string.IsNullOrWhiteSpace(user.ExpectedResult))
                        throw new InvalidDataException($"Login row {row} requires TestCaseId and ExpectedResult");

                    // Blank credentials are intentional only for required-field validation
                    if ((user.ExpectedResult == "Success" || user.ExpectedResult == "InvalidCredentials") &&
                        (string.IsNullOrWhiteSpace(user.Email) || string.IsNullOrWhiteSpace(user.Password)))
                        throw new InvalidDataException($"Login row {row} requires email and password for {user.ExpectedResult}");

                    node = test.CreateNode($"{user.TestCaseId} - {user.TestCaseName}");
                    node.Log(Status.Info, $"Source Excel row: {row}");
                    node.Log(Status.Info, $"Loaded test case {user.TestCaseId}.");

                    // Start each iteration with a clean browser session
                    // Navigate to the login page before submitting the credentials
                    CommonMethods.ClearSession();
                    CommonMethods.NavigateToURL(GlobalConstants.loginLink);
                    node.Log(Status.Info, "Navigated to login page.");

                    // Fill and submit the login form using the current test data
                    LoginAssistantMethods.FillLoginForm(user);
                    node.Log(Status.Info, "Attempted to submit the login form.");

                    // Select the appropriate assertions based on the expected result
                    switch (user.ExpectedResult)
                    {
                        // Valid credentials should redirect the customer to the home page
                        // and display the user account dropdown
                        case "Success":
                            Assert.IsTrue(
                                CommonMethods.WaitForUrl(GlobalConstants.homePageUrl),
                                $"Expected the home page, but got {ManageDriver.driver.Url}.");

                            node.Log(Status.Info, "Redirected to the home page.");

                            var navbar = new NavbarPage(ManageDriver.driver);
                            Assert.IsTrue(navbar.IsUserLoggedIn(),
                                "The account dropdown should appear after login.");
                            break;

                        // Invalid credentials should display a non-empty login error message
                        case "InvalidCredentials":
                            var loginPage = new LoginPage(ManageDriver.driver);
                            string actualError = loginPage.GetErrorMessage();

                            Assert.IsFalse(string.IsNullOrWhiteSpace(actualError),
                                "An error message should appear for invalid credentials.");
                            break;

                        // Empty credentials should display the expected validation message
                        // for both the email and password fields
                        case "RequiredFields":
                            var requiredFieldsPage = new LoginPage(ManageDriver.driver);

                            Assert.AreEqual("Valid email is required.",
                                requiredFieldsPage.GetEmailValidationMessage());

                            Assert.AreEqual("Password is required.",
                                requiredFieldsPage.GetPasswordValidationMessage());
                            break;

                        // Fail the current test case if Excel contains an unsupported expected result
                        default:
                            Assert.Fail($"Unknown ExpectedResult: '{user.ExpectedResult}'.");
                            break;
                    }

                    // Mark the current report node as passed after all assertions succeed
                    node.Pass("The actual result matched the expected result.");
                }
                catch (Exception ex)
                {
                    if (node == null)
                    {
                        node = test.CreateNode($"Excel row {row} - Invalid test data");
                        node.Log(Status.Info, $"Source Excel row: {row}");
                    }

                    // Log the failure and attach a screenshot to the current report node
                    ReportManager.FailTest(node, ex);

                    // Store the failure details and continue executing the remaining Excel rows
                    failures.Add($"Excel row {row}: {ex.Message}");
                }
            }

            // Fail the overall MSTest scenario if any Excel test case has failed
            // Display all collected failure messages in the final test result
            Assert.AreEqual(0, failures.Count,
                string.Join(Environment.NewLine, failures));
        }
    }
}
