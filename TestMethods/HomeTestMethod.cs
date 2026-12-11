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
    // Implements SEL-03 Data-Driven Product Search
    // Verifies matching products and the empty search result state
    [TestClass]
    public class HomeTestMethod
    {
        // Clears the browser session before executing the test method
        [TestInitialize]
        public void StartClean()
        {
            CommonMethods.ClearSession();
        }

        // Executes multiple product search test cases using keywords from Excel
        [TestMethod]
        public void TestDataDrivenProductSearch_SEL03()
        {
            // Create the main ExtentReports entry for the SEL-03 scenario
            var test = ReportManager.Extent.CreateTest(
                "SEL-03 – Data-Driven Product Search",
                "Verify matching products and no results behavior using Excel search keywords.");

            // Collect failures so all Excel test cases can be executed
            var failures = new List<string>();

            // Iterate through the three search test cases stored in Excel
            for (int row = 2; row <= 4; row++)
            {
                var node = test.CreateNode($"Excel row {row}");

                try
                {
                    // Read the keyword and expected result from Excel
                    TestSearch search = HomeAssistantMethods.ReadSearchDataFromExcel(row);

                    node.Log(Status.Info, $"Loaded test case {search.TestCaseId}.");
                    node.Log(Status.Info, $"Search keyword: {search.Keyword}");

                    // Navigate to the home page before each search
                    CommonMethods.NavigateToURL(GlobalConstants.homePageUrl);
                    node.Log(Status.Info, "Navigated to the home page.");

                    // Perform the search and wait for updated results
                    HomeAssistantMethods.SearchForProduct(search.Keyword);
                    node.Log(Status.Info, "Submitted the product search.");

                    HomePage homePage = new HomePage(ManageDriver.driver);

                    // Retrieve the product cards from the updated search results
                    var products = homePage.GetProductCards();

                    node.Log(Status.Info,
                        $"Number of displayed products: {products.Count}");

                    // Select the appropriate assertions based on the expected result
                    switch (search.ExpectedResult)
                    {
                        case "ResultsFound":

                            // Verify that at least one matching product is displayed
                            Assert.IsTrue(products.Count > 0,
                                "At least one matching product should be displayed.");

                            // Verify that each product name or description contains the keyword
                            foreach (var product in products)
                            {
                                string name = homePage.GetProductName(product);
                                string description = homePage.GetProductDescription(product);

                                bool matchesKeyword =
                                    name.Contains(search.Keyword, StringComparison.OrdinalIgnoreCase) ||
                                    description.Contains(search.Keyword, StringComparison.OrdinalIgnoreCase);

                                Assert.IsTrue(matchesKeyword,
                                    $"Product '{name}' does not match the search keyword '{search.Keyword}'.");

                                node.Log(Status.Info, $"Verified matching product: {name}");
                            }

                            break;

                        case "NoResults":

                            // Verify that no product cards are displayed
                            Assert.AreEqual(0, products.Count,
                                "No products should be displayed for the search keyword.");

                            // Verify the actual empty-state text displayed by the application
                            Assert.AreEqual(
                                "0 products found",
                                homePage.GetResultCountText());

                            node.Log(Status.Info, "Verified that no products were found.");

                            break;

                        // Fail the current test case if Excel contains an unsupported expected result
                        default:
                            Assert.Fail($"Unknown ExpectedResult: '{search.ExpectedResult}'.");
                            break;
                    }

                    // Mark the current report node as passed
                    node.Pass("The actual search result matched the expected result.");
                }
                catch (Exception ex)
                {
                    // Record the failure and attach a screenshot to the report
                    ReportManager.FailTest(node, ex);

                    // Store failure details and continue executing the remaining Excel rows
                    failures.Add($"Excel row {row}: {ex.Message}");
                }
            }

            // Fail the overall MSTest scenario if any search test case has failed
            Assert.AreEqual(0, failures.Count,
                string.Join(Environment.NewLine, failures));
        }
    }
}
