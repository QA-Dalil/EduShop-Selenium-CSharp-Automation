using ClosedXML.Excel;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduShopTest.AssistantMethods
{
    // Contains reusable registration operations and Excel data-reading methods
    // Acts as a bridge between RegisterPage and the registration test methods
    internal class RegisterAssistantMethods
    {
        // Reads customer registration data from the specified Excel row
        // Returns a TestUser object containing the new customer's information
        public static TestUser ReadRegisterDataFromExcel(int row)
        {
            IXLWorksheet worksheet = CommonMethods.ReadExcel(GlobalConstants.RegisterSheet);

            // Dispose of the workbook automatically after reading the required data
            using var workbook = worksheet.Workbook;

            // Read the base email and password from the Excel worksheet
            string email = worksheet.Cell(row, 3).GetString();
            string password = worksheet.Cell(row, 4).GetString();

            // Map Excel columns to TestUser properties
            // Column 1: First Name
            // Column 2: Last Name
            // Column 3: Base Email
            // Column 4: Password
            // Generate a unique email and reuse the password for confirmation
            return new TestUser
            {
                FirstName = worksheet.Cell(row, 1).GetString(),
                LastName = worksheet.Cell(row, 2).GetString(),
                Email = GenerateUniqueEmail(email),
                Password = password,
                ConfirmPassword = password
            };
        }

        // Generates a unique email address for every registration test run
        // Preserves the original email domain and appends a GUID to the username
        // Prevents registration failures caused by previously registered email addresses
        public static string GenerateUniqueEmail(string email)
        {
            string[] parts = email.Split('@');

            return $"{parts[0]}_{Guid.NewGuid():N}@{parts[1]}";
        }

        // Fills and submits the registration form using the provided TestUser data
        public static void FillRegisterForm(TestUser user)
        {
            RegisterPage registerPage = new RegisterPage(ManageDriver.driver);

            // Enter all required customer registration details
            registerPage.EnterFirstName(user.FirstName);
            registerPage.EnterLastName(user.LastName);
            registerPage.EnterEmail(user.Email);
            registerPage.EnterPassword(user.Password);
            registerPage.EnterConfirmPassword(user.ConfirmPassword);

            // Submit the registration form to create the new customer account
            registerPage.ClickSubmitButton();
        }
    }
}
