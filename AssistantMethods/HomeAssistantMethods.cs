using ClosedXML.Excel;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.AssistantMethods
{
    // Reads search cases and waits for product updates after search or filtering
    internal class HomeAssistantMethods
    {
        public static TestSearch ReadSearchDataFromExcel(int row)
        {
            IXLWorksheet worksheet = CommonMethods.ReadExcel(GlobalConstants.SearchSheet);

            using var workbook = worksheet.Workbook;

            string testCaseName = worksheet.Cell(row, 4).GetString().Trim();
            if (string.IsNullOrWhiteSpace(testCaseName))
                throw new InvalidDataException($"Search row {row} requires TestCaseName");

            return new TestSearch
            {
                TestCaseId = worksheet.Cell(row, 1).GetString(),
                TestCaseName = testCaseName,
                Keyword = worksheet.Cell(row, 2).GetString(),
                ExpectedResult = worksheet.Cell(row, 3).GetString().Trim()
            };
        }

        public static void SearchForProduct(string keyword)
        {
            HomePage homePage = new HomePage(ManageDriver.driver);

            homePage.WaitForSearchResults();
            var previousGrid = homePage.GetProductGrid();

            homePage.EnterSearchKeyword(keyword);
            homePage.ClickSearchButton();

            homePage.WaitForPreviousGridToDisappear(previousGrid);
            homePage.WaitForSearchResults();
        }

        public static void FilterByCategory(string categoryName)
        {
            HomePage homePage = new HomePage(ManageDriver.driver);

            homePage.WaitForSearchResults();

            var previousGrid = homePage.GetProductGrid();

            homePage.SelectCategory(categoryName);

            homePage.WaitForPreviousGridToDisappear(previousGrid);
            homePage.WaitForSearchResults();
        }

    }
}
