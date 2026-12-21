using EduShopTest.AssistantMethods;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.TestMethods
{
    // Verifies admin changes from both admin and customer sessions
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

        [TestMethod]
        public void TestAdminUpdatesCustomerOrder_SEL12()
        {
            var test = ReportManager.Extent.CreateTest("SEL-12 – Admin Order Status Visible to Customer");
            ShoppingAssistantMethods.Run(test, (product, customer, cart) =>
            {
                var order = CheckoutAssistantMethods.PlaceOrder(test, product, cart!);
                CheckoutAssistantMethods.VerifyOrder(order, GlobalConstants.InitialOrderStatus);
                CustomerAssistantMethods.LoginAdmin(test);
                var orders = new AdminOrdersPage();
                orders.Open();
                orders.SetStatus(order.Id, GlobalConstants.UpdatedOrderStatus);
                test.Info($"Changed this customer's order #{order.Id} to {GlobalConstants.UpdatedOrderStatus}");
                CustomerAssistantMethods.Login(customer, test);
                CheckoutAssistantMethods.VerifyOrder(order, GlobalConstants.UpdatedOrderStatus);
                test.Info("Verified the same customer's order total, contents and updated status");
            }, useCart: true);
        }
    }
}
