using ClosedXML.Excel;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.AssistantMethods
{
    // Reads login cases and prepares an independent customer for each credentials case
    internal class LoginAssistantMethods
    {
        public static void FillLoginForm(TestUser user)
        {
            LoginPage loginPage = new LoginPage();
            loginPage.EnterEmail(user.Email ?? "");
            loginPage.EnterPassword(user.Password ?? "");
            loginPage.ClickSubmitButton();
        }

        public static TestUser PrepareLoginCustomer(TestUser scenario)
        {
            var customer = RegisterAssistantMethods.ReadRegisterDataFromExcel(CommonMethods.GetTestDataRows(GlobalConstants.RegisterSheet).First());
            customer.Email = RegisterAssistantMethods.GenerateUniqueEmail(scenario.Email);
            string correctPassword = scenario.Password;
            // Create the account with the valid Excel password while retaining the incorrect login input
            if (scenario.ExpectedResult == "InvalidCredentials")
            {
                var valid = CommonMethods.GetTestDataRows(GlobalConstants.LoginSheet).Select(ReadLoginDataFromExcel).FirstOrDefault(
                    x => x.ExpectedResult == "Success"
                );
                if (valid == null || string.IsNullOrWhiteSpace(valid.Password))
                    throw new InvalidDataException("Login data requires a valid customer password to prepare the incorrect-password case");
                correctPassword = valid.Password;
                if (correctPassword == scenario.Password)
                    throw new InvalidDataException("The incorrect-password case must differ from the valid password");
            }

            customer.Password = correctPassword;
            customer.ConfirmPassword = correctPassword;
            CustomerAssistantMethods.RegisterCustomer(customer);
            return customer;
        }

        public static TestUser ReadLoginDataFromExcel(int row)
        {
            IXLWorksheet worksheet = CommonMethods.ReadExcel(GlobalConstants.LoginSheet);
            using var workbook = worksheet.Workbook;
            string testCaseName = worksheet.Cell(row, 5).GetString().Trim();
            if (string.IsNullOrWhiteSpace(testCaseName))
                throw new InvalidDataException($"Login row {row} requires TestCaseName");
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
