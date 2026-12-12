using AventStack.ExtentReports;
using EduShopTest.AssistantMethods;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;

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
            var test = ReportManager.Extent.CreateTest(
                "SEL-03 – Data-Driven Product Search",
                "Verify matching products and no results behavior using Excel search keywords.");

            // Collect failures so all Excel test cases can be executed
            var failures = new List<string>();

            List<int> dataRows;
            try
            {
                dataRows = CommonMethods.GetTestDataRows(GlobalConstants.SearchSheet);
            }
            catch (Exception ex)
            {
                ReportManager.FailTest(test, ex);
                throw;
            }

            foreach (int row in dataRows)
            {
                ExtentTest? node = null;

                try
                {
                    // Read the keyword and expected result from Excel
                    TestSearch search = HomeAssistantMethods.ReadSearchDataFromExcel(row);

                    if (string.IsNullOrWhiteSpace(search.TestCaseId) ||
                        string.IsNullOrWhiteSpace(search.Keyword) ||
                        string.IsNullOrWhiteSpace(search.ExpectedResult))
                        throw new InvalidDataException($"Search row {row} requires TestCaseId, Keyword and ExpectedResult");

                    node = test.CreateNode($"{search.TestCaseId} - {search.TestCaseName}");
                    node.Log(Status.Info, $"Source Excel row: {row}");
                    node.Log(Status.Info, $"Loaded test case {search.TestCaseId}.");
                    node.Log(Status.Info, $"Search keyword: {search.Keyword}");

                    // Navigate to the home page before each search
                    CommonMethods.NavigateToURL(GlobalConstants.homePageUrl);
                    node.Log(Status.Info, "Navigated to the home page.");

                    // Perform the search and wait for updated results
                    HomeAssistantMethods.SearchForProduct(search.Keyword);
                    node.Log(Status.Info, "Submitted the product search.");

                    HomePage homePage = new HomePage(ManageDriver.driver);

                    var products = homePage.GetProductCards();

                    node.Log(Status.Info,
                        $"Number of displayed products: {products.Count}");

                    switch (search.ExpectedResult)
                    {
                        case "ResultsFound":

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

                                // Search includes the full description, but cards show only its first 80 characters
                                if (!matchesKeyword)
                                {
                                    int productId = homePage.GetProductId(product);
                                    string fullDescription = homePage.GetFullProductDescription(productId);
                                    matchesKeyword = fullDescription.Contains(
                                        search.Keyword, StringComparison.OrdinalIgnoreCase);
                                    node.Log(Status.Info,
                                        $"Checked the full description for product ID {productId}");
                                }

                                Assert.IsTrue(matchesKeyword,
                                    $"Product '{name}' does not match the search keyword '{search.Keyword}'.");

                                node.Log(Status.Info, $"Verified matching product: {name}");
                            }

                            break;

                        case "NoResults":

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

                    node.Pass("The actual search result matched the expected result.");
                }
                catch (Exception ex)
                {
                    if (node == null)
                    {
                        node = test.CreateNode($"Excel row {row} - Invalid test data");
                        node.Log(Status.Info, $"Source Excel row: {row}");
                    }

                    ReportManager.FailTest(node, ex);

                    // Store failure details and continue executing the remaining Excel rows
                    failures.Add($"Excel row {row}: {ex.Message}");
                }
            }

            // Fail the overall MSTest scenario if any search test case has failed
            Assert.AreEqual(0, failures.Count,
                string.Join(Environment.NewLine, failures));
        }

        // Implements SEL-04 Product Category Verification
        // Compares the displayed products with the actual PostgreSQL database records
        [TestMethod]
        public void TestProductCategoryVerification_SEL04()
        {
            var test = ReportManager.Extent.CreateTest(
                "SEL-04 – Product Category Verification",
                "Verify category filtering and compare displayed products with database records.");

            try
            {
                string categoryName = GlobalConstants.BooksCategory;

                test.Log(Status.Info, $"Selected test category: {categoryName}");

                // Retrieve the expected active products directly from the database
                List<TestProduct> expectedProducts =
                    DatabaseHelper.GetProductsByCategory(categoryName);

                test.Log(Status.Info,
                    $"Number of products retrieved from the database: {expectedProducts.Count}");

                // Ensure that the selected category contains active products
                Assert.IsTrue(expectedProducts.Count > 0,
                    "The selected category should contain active products in the database.");

                // Ensure that the selected category fits within a single results page
                Assert.IsTrue(expectedProducts.Count <= 12,
                    "The selected category exceeds the supported single-page test size.");

                // Navigate to the home page with the default search and filter settings
                CommonMethods.NavigateToURL(GlobalConstants.homePageUrl);
                test.Log(Status.Info, "Navigated to the home page.");

                // Apply the category filter and wait for the updated results
                HomeAssistantMethods.FilterByCategory(categoryName);
                test.Log(Status.Info, $"Applied the {categoryName} category filter.");

                HomePage homePage = new HomePage(ManageDriver.driver);

                Assert.AreEqual(
                    categoryName,
                    homePage.GetSelectedCategory(),
                    "The selected category does not match the expected category.");

                test.Log(Status.Info, "Verified the selected category.");

                var displayedProducts = homePage.GetProductCards();

                test.Log(Status.Info,
                    $"Number of displayed product cards: {displayedProducts.Count}");

                Assert.AreEqual(
                    expectedProducts.Count,
                    displayedProducts.Count,
                    "The displayed product count does not match the database count.");

                Assert.AreEqual(
                    $"{expectedProducts.Count} products found",
                    homePage.GetResultCountText(),
                    "The displayed result count does not match the database count.");

                test.Log(Status.Info, "Verified the UI product count against the database.");

                // Store displayed product IDs to detect duplicate or missing products
                var displayedProductIds = new List<int>();

                // Validate each displayed product against its corresponding database record
                foreach (var product in displayedProducts)
                {
                    int productId = homePage.GetProductId(product);
                    string productName = homePage.GetProductName(product);
                    string productCategory = homePage.GetProductCategory(product);

                    // Verify that the displayed product belongs to the selected category
                    Assert.IsTrue(
                        string.Equals(
                            categoryName,
                            productCategory,
                            StringComparison.OrdinalIgnoreCase),
                        $"Product '{productName}' belongs to an unexpected category.");

                    // Find the corresponding database record using the unique product ID
                    var expectedProduct = expectedProducts.FirstOrDefault(
                        p => p.ProductId == productId);

                    Assert.IsNotNull(expectedProduct,
                        $"Product ID {productId} was not found in the selected database category.");

                    Assert.AreEqual(
                        expectedProduct!.ProductName,
                        productName,
                        $"The displayed name does not match the database for product ID {productId}.");

                    displayedProductIds.Add(productId);

                    test.Log(Status.Info,
                        $"Verified product ID {productId}: {productName} — {productCategory}");
                }

                // Verify that the displayed product collection contains no duplicate IDs
                Assert.AreEqual(
                    displayedProductIds.Count,
                    displayedProductIds.Distinct().Count(),
                    "Duplicate products were found in the displayed results.");

                var expectedProductIds = expectedProducts
                    .Select(p => p.ProductId)
                    .ToList();

                // Verify that no expected products are missing and no unexpected products are displayed
                // Compare collections without requiring the same display order
                CollectionAssert.AreEquivalent(
                    expectedProductIds,
                    displayedProductIds,
                    "The displayed product IDs do not match the database product IDs.");

                test.Log(Status.Info,
                    "Verified that all displayed products exactly match the database records.");

                test.Pass("Product category verification completed successfully.");
            }
            catch (Exception ex)
            {
                ReportManager.FailTest(test, ex);

                throw;
            }
        }

    }
}
