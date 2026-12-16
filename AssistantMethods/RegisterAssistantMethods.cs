using ClosedXML.Excel;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.AssistantMethods
{
    // Builds unique registration data from Excel and fills the registration form
    internal class RegisterAssistantMethods
    {
        public static TestUser ReadRegisterDataFromExcel(int row)
        {
            IXLWorksheet worksheet = CommonMethods.ReadExcel(GlobalConstants.RegisterSheet);

            using var workbook = worksheet.Workbook;

            string email = worksheet.Cell(row, 3).GetString();
            string password = worksheet.Cell(row, 4).GetString();

            return new TestUser
            {
                FirstName = worksheet.Cell(row, 1).GetString(),
                LastName = worksheet.Cell(row, 2).GetString(),
                Email = GenerateUniqueEmail(email),
                Password = password,
                ConfirmPassword = password
            };
        }

        public static string GenerateUniqueEmail(string email)
        {
            string[] parts = email.Split('@');

            return $"{parts[0]}_{Guid.NewGuid():N}@{parts[1]}";
        }

        public static void FillRegisterForm(TestUser user)
        {
            RegisterPage registerPage = new RegisterPage();

            registerPage.EnterFirstName(user.FirstName);
            registerPage.EnterLastName(user.LastName);
            registerPage.EnterEmail(user.Email);
            registerPage.EnterPassword(user.Password);
            registerPage.EnterConfirmPassword(user.ConfirmPassword);

            registerPage.ClickSubmitButton();
        }
    }
}
