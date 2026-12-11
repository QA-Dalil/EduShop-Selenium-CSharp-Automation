using ClosedXML.Excel;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduShopTest.AssistantMethods
{
    // Contains reusable login operations and Excel data-reading methods
    // Acts as a bridge between the LoginPage and the login test methods
    internal class LoginAssistantMethods
    {
        // Fills and submits the login form using the provided TestUser data
        public static void FillLoginForm(TestUser user)
        {
            LoginPage loginPage = new LoginPage(ManageDriver.driver);

            // Replace null values with empty strings to support empty-field test cases
            loginPage.EnterEmail(user.Email ?? "");
            loginPage.EnterPassword(user.Password ?? "");
            loginPage.ClickSubmitButton();
        }

        // Reads login test data from a specific Excel row
        // and returns it as a TestUser object for data-driven testing
        public static TestUser ReadLoginDataFromExcel(int row)
        {
            IXLWorksheet worksheet = CommonMethods.ReadExcel(GlobalConstants.LoginSheet);

            // Dispose of the workbook automatically after reading the required data
            using var workbook = worksheet.Workbook;

            string testCaseName = worksheet.Cell(row, 5).GetString().Trim();
            if (string.IsNullOrWhiteSpace(testCaseName))
                throw new InvalidDataException($"Login row {row} requires TestCaseName");


            // Map Excel columns to TestUser properties:
            // Column 1: Test Case ID
            // Column 2: Email
            // Column 3: Password
            // Column 4: Expected Result
            // Column 5: Test Case Name
            return new TestUser
            {
                TestCaseId = worksheet.Cell(row, 1).GetString(),
                TestCaseName = testCaseName,
                Email = worksheet.Cell(row, 2).GetString(),
                Password = worksheet.Cell(row, 3).GetString(),
                ExpectedResult = worksheet.Cell(row, 4).GetString().Trim()
            };
        }
    }
}
