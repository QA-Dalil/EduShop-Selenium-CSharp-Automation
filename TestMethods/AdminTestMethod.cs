using EduShopTest.AssistantMethods;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.TestMethods
{
    // Verifies that a customer can find the product created by admin
    [TestClass]
    public class AdminTestMethod
    {
        [TestMethod]
        public void TestAdminCreatesDiscoverableProduct_SEL11()
        {
            var test = ReportManager.Extent.CreateTest("SEL-11 – Admin Product Visible to Customer");
            ShoppingAssistantMethods.Run(test, (product, customer, _) =>
            {
                HomeAssistantMethods.SearchForProduct(product.Name);
                var page = new ProductListPage(ManageDriver.driver);
                var cards = page.GetProductCards();
                Assert.AreEqual(1, cards.Count);
                Assert.AreEqual(product.Id, page.GetProductId(cards.Single()));
                Assert.AreEqual(product.Name, page.GetProductName(cards.Single()));
                Assert.IsTrue(string.Equals(product.Category, page.GetProductCategory(cards.Single()), StringComparison.OrdinalIgnoreCase));
                Assert.AreEqual(product.Price, page.GetUndiscountedPrice(product.Id));
                test.Info("The customer found the product created by admin with its exact ID, name, category and price");
            });
        }
    }
}
