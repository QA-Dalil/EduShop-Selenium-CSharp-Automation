using AventStack.ExtentReports;
using EduShopTest.AssistantMethods;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.TestMethods
{
    // Verifies Excel-driven searches and category results against the database
    [TestClass]
    public class HomeTestMethod
    {
        [TestInitialize]
        public void StartClean()
        {
            CommonMethods.ClearSession();
        }

        public static IEnumerable<object[]> SearchCases =>
            CommonMethods.GetExcelCases(GlobalConstants.SearchSheet, 4);

        public static string CaseDisplayName(System.Reflection.MethodInfo method, object[] data)
            => CommonMethods.ExcelCaseDisplayName(method, data);

        [TestMethod]
        [DynamicData(nameof(SearchCases), DynamicDataDisplayName = nameof(CaseDisplayName))]
        public void TestDataDrivenProductSearch_SEL03(int row, string caseName)
        {
            var node = ReportManager.CreateDataCase("SEL-03 – Data-Driven Product Search", caseName, row);
            try
            {
                if (row == 0)
                {
                    CommonMethods.GetTestDataRows(GlobalConstants.SearchSheet);
                    throw new InvalidDataException("Excel data could not be discovered");
                }
                TestSearch search = HomeAssistantMethods.ReadSearchDataFromExcel(row);

                if (string.IsNullOrWhiteSpace(search.TestCaseId) ||
                    string.IsNullOrWhiteSpace(search.Keyword) ||
                    string.IsNullOrWhiteSpace(search.ExpectedResult))
                    throw new InvalidDataException($"Search row {row} requires TestCaseId, Keyword and ExpectedResult");

                node.Log(Status.Info, $"Loaded test case {search.TestCaseId}.");
                node.Log(Status.Info, $"Search keyword: {search.Keyword}");

                CommonMethods.NavigateToURL(GlobalConstants.homePageUrl);
                node.Log(Status.Info, "Navigated to the home page.");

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

                        foreach (var product in products)
                        {
                            string name = homePage.GetProductName(product);
                            string description = homePage.GetProductDescription(product);

                            bool matchesKeyword =
                                name.Contains(search.Keyword, StringComparison.OrdinalIgnoreCase) ||
                                description.Contains(search.Keyword, StringComparison.OrdinalIgnoreCase);

                            // Search includes the full description even when the card preview does not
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

                        Assert.AreEqual(
                            "0 products found",
                            homePage.GetResultCountText());

                        node.Log(Status.Info, "Verified that no products were found.");

                        break;

                    default:
                        Assert.Fail($"Unknown ExpectedResult: '{search.ExpectedResult}'.");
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

        [TestMethod]
        public void TestProductCategoryVerification_SEL04()
        {
            var test = ReportManager.Extent.CreateTest(
                "SEL-04 – Product Category Verification",
                "Verify category filtering and compare displayed products with database records.");

            var paginationProducts = new List<TestAdminProduct>();
            bool failed = false;
            try
            {
                string categoryName = GlobalConstants.BooksCategory;

                test.Log(Status.Info, $"Selected test category: {categoryName}");

                List<TestProduct> expectedProducts =
                    DatabaseHelper.GetProductsByCategory(categoryName);

                test.Log(Status.Info,
                    $"Number of products retrieved from the database: {expectedProducts.Count}");

                Assert.IsTrue(expectedProducts.Count > 0,
                    "The selected category should contain active products in the database.");

                // Exercise a real second page even immediately after a seed reset
                int required = Math.Max(0, GlobalConstants.ProductPageSize + 1 - expectedProducts.Count);
                if (required > 0)
                {
                    CustomerAssistantMethods.LoginAdmin(test);
                    var adminProducts = new AdminProductsPage();
                    adminProducts.Open();
                    for (int i = 0; i < required; i++)
                    {
                        if (i > 0)
                        {
                            new AdminDashboardPage().Open();
                            adminProducts.Open();
                        }
                        var product = new TestAdminProduct();
                        paginationProducts.Add(product);
                        adminProducts.Create(product);
                    }
                    expectedProducts = DatabaseHelper.GetProductsByCategory(categoryName);
                }
                test.Info($"Prepared {expectedProducts.Count} category products to verify multiple result pages");

                CommonMethods.NavigateToURL(GlobalConstants.homePageUrl);
                test.Log(Status.Info, "Navigated to the home page.");

                HomeAssistantMethods.FilterByCategory(categoryName);
                test.Log(Status.Info, $"Applied the {categoryName} category filter.");

                HomePage homePage = new HomePage(ManageDriver.driver);

                Assert.AreEqual(
                    categoryName,
                    homePage.GetSelectedCategory(),
                    "The selected category does not match the expected category.");

                test.Log(Status.Info, "Verified the selected category.");

                var displayedProducts = homePage.GetProductsFromAllPages();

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

                var displayedProductIds = new List<int>();

                foreach (var product in displayedProducts)
                {
                    int productId = product.ProductId;
                    string productName = product.ProductName;
                    string productCategory = product.CategoryName;

                    Assert.IsTrue(
                        string.Equals(
                            categoryName,
                            productCategory,
                            StringComparison.OrdinalIgnoreCase),
                        $"Product '{productName}' belongs to an unexpected category.");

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

                Assert.AreEqual(
                    displayedProductIds.Count,
                    displayedProductIds.Distinct().Count(),
                    "Duplicate products were found in the displayed results.");

                var expectedProductIds = expectedProducts
                    .Select(p => p.ProductId)
                    .ToList();

                // Compare membership without depending on product display order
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
                failed = true;
                ReportManager.FailTest(test, ex);

                throw;
            }
            finally
            {
                if (paginationProducts.Count > 0)
                {
                    var cleanupErrors = new List<Exception>();
                    try
                    {
                        CustomerAssistantMethods.LoginAdmin();
                        var adminProducts = new AdminProductsPage();
                        adminProducts.Open();
                        foreach (var product in paginationProducts.AsEnumerable().Reverse())
                        {
                            try
                            {
                                adminProducts.DeleteIfPresent(product);
                            }
                            catch (Exception ex)
                            {
                                ReportManager.FailTest(test, ex);
                                cleanupErrors.Add(ex);
                            }
                        }
                        test.Info("Cleaned up the products created to exercise category pagination");
                    }
                    catch (Exception ex)
                    {
                        ReportManager.FailTest(test, ex);
                        cleanupErrors.Add(ex);
                    }
                    if (!failed && cleanupErrors.Count > 0)
                        throw new AggregateException("Category pagination cleanup failed", cleanupErrors);
                }
            }
        }

    }
}
