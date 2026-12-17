using EduShopTest.AssistantMethods;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.TestMethods
{
    // Verifies wishlist persistence with independent test data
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
    }
}
