using EduShopTest.Data;
using EduShopTest.AssistantMethods;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.TestMethods
{
    // Verifies wishlist persistence, checkout and customer order details
    [TestClass]
    public class CustomerJourneyTestMethod
    {
        [TestMethod]
        public void TestWishlist_SEL07()
        {
            var test = ReportManager.Extent.CreateTest("SEL-07 – Add Product to Wishlist");
            var wishlist = new WishlistPage();
            ShoppingAssistantMethods.Run(test, (product, customer, _) =>
            {
                wishlist.Open();
                Assert.AreEqual(0, wishlist.GetNames().Count);
                var details = new ProductDetailsPage(ManageDriver.driver);
                details.Open(product.Id);
                details.AddToWishlist();
                test.Info("Verified the exact wishlist success message");
                wishlist.Open();
                wishlist.WaitForProduct(product.Name);
                CollectionAssert.AreEqual(new[] { product.Name }, wishlist.GetNames().ToArray());
                test.Info("Verified the same product in the persisted wishlist");
            }, cleanup: wishlist.ClearOwnedWishlist);
        }

        [TestMethod]
        public void TestCheckoutAndMyOrders_SEL08()
        {
            var test = ReportManager.Extent.CreateTest("SEL-08 – Checkout and My Orders");
            ShoppingAssistantMethods.Run(test, (product, customer, cart) =>
            {
                var order = CheckoutAssistantMethods.PlaceOrder(test, product, cart!);
                CheckoutAssistantMethods.VerifyOrder(order, GlobalConstants.InitialOrderStatus);
                test.Info($"Verified order #{order.Id}, its product, total, shipping address and Pending status");
            }, useCart: true);
        }
    }
}
