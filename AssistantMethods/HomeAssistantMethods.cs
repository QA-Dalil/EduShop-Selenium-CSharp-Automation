
using ClosedXML.Excel;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduShopTest.AssistantMethods
{
    // Contains reusable product search operations and Excel data-reading methods
    // Acts as a bridge between HomePage and product search test methods
    internal class HomeAssistantMethods
    {
        // Reads product search test data from the specified Excel row
        public static TestSearch ReadSearchDataFromExcel(int row)
        {
            IXLWorksheet worksheet = CommonMethods.ReadExcel(GlobalConstants.SearchSheet);

            // Dispose of the workbook automatically after reading the required data
            using var workbook = worksheet.Workbook;

            // Map Excel columns to TestSearch properties
            // Column 1: Test Case ID
            // Column 2: Search Keyword
            // Column 3: Expected Result
            return new TestSearch
            {
                TestCaseId = worksheet.Cell(row, 1).GetString(),
                Keyword = worksheet.Cell(row, 2).GetString(),
                ExpectedResult = worksheet.Cell(row, 3).GetString().Trim()
            };
        }

        // Performs a product search and waits for the updated search results
        public static void SearchForProduct(string keyword)
        {
            HomePage homePage = new HomePage(ManageDriver.driver);

            // Wait for the initial product grid before submitting a new search
            homePage.WaitForSearchResults();
            var previousGrid = homePage.GetProductGrid();

            // Enter the keyword and submit the search request
            homePage.EnterSearchKeyword(keyword);
            homePage.ClickSearchButton();

            // Wait for the previous grid to disappear and the updated results to load
            homePage.WaitForPreviousGridToDisappear(previousGrid);
            homePage.WaitForSearchResults();
        }

    }
}
