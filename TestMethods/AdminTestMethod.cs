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

        private static AventStack.ExtentReports.ExtentTest? orderStatusScenario;

        [TestMethod]
        [DataRow(1)]
        [DataRow(3)]
        [DataRow(4)]
        public void TestAdminUpdatesCustomerOrder_SEL12(int productCount)
        {
            orderStatusScenario ??= ReportManager.Extent.CreateTest("SEL-12 – Admin Order Status Visible to Customer");
            var test = orderStatusScenario.CreateNode($"{productCount} distinct products");
            var additional = Enumerable.Range(1, productCount - 1).Select(_ => new TestAdminProduct()).ToList();
            ShoppingAssistantMethods.Run(test, (product, customer, cart) =>
            {
                var products = new[] { product }.Concat(additional).ToList();
                var order = CheckoutAssistantMethods.PlaceOrder(test, products, cart!);
                CheckoutAssistantMethods.VerifyOrder(order, GlobalConstants.InitialOrderStatus);
                CustomerAssistantMethods.LoginAdmin(test);
                var adminOrders = new AdminOrdersPage();
                adminOrders.Open();
                string adminStatus = adminOrders.SetStatus(order.Id, GlobalConstants.UpdatedOrderStatus);
                test.Info($"Order #{order.Id}: requested {GlobalConstants.UpdatedOrderStatus}; admin persisted {adminStatus}");
                CustomerAssistantMethods.Login(customer, test);
                var customerOrders = new OrdersPage();
                customerOrders.Open();
                customerOrders.WaitForOrder(order.Id);
                string customerStatus = customerOrders.GetStatus(order.Id);
                string contents = customerOrders.GetContents(order.Id);
                Assert.AreEqual(order.Total, customerOrders.GetTotal(order.Id));
                foreach (var owned in products)
                    StringAssert.Contains(contents, owned.Name);
                test.Info($"Verified the same customer's {productCount} products and total; actual status {customerStatus}");
                Assert.AreEqual(
                    GlobalConstants.UpdatedOrderStatus, customerStatus,
                    $"BUG-03: Order with {productCount} distinct products must retain requested status {GlobalConstants.UpdatedOrderStatus}; admin saved {adminStatus}, customer sees {customerStatus}"
                );
                Assert.AreEqual(GlobalConstants.UpdatedOrderStatus, adminStatus);
            }, useCart: true, additionalProducts: additional);
        }
    }
}
