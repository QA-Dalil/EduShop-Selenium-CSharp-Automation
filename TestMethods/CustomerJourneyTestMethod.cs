using EduShopTest.AssistantMethods;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;
using System.Text.Json;

namespace EduShopTest.TestMethods
{
    // Verifies wishlist, checkout, reviews and customer access control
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

        public static IEnumerable<object[]> CheckoutCases => CommonMethods.GetExcelCases(GlobalConstants.CheckoutSheet, 5);

        public static string CaseDisplayName(System.Reflection.MethodInfo method, object[] data) => CommonMethods.ExcelCaseDisplayName(method, data);

        [TestMethod]
        [DynamicData(nameof(CheckoutCases), DynamicDataDisplayName = nameof(CaseDisplayName))]
        public void TestCheckoutValidation_SEL09(int row, string caseName)
        {
            var test = ReportManager.CreateDataCase("SEL-09 – Checkout Field Validation", caseName, row);
            ShoppingAssistantMethods.Run(test, (product, customer, cart) =>
            {
                if (row == 0)
                {
                    CommonMethods.GetTestDataRows(GlobalConstants.CheckoutSheet);
                    throw new InvalidDataException("Excel discovery failed");
                }

                var data = CheckoutAssistantMethods.ReadCheckoutDataFromExcel(row);
                CartAssistantMethods.AddOneFromHome(cart!, product.Id);
                var checkout = new CheckoutPage();
                checkout.Open();
                checkout.Fill(data);
                string actual;
                if (data.ShippingAddress.Length == 0)
                {
                    checkout.Submit();
                    Assert.IsTrue(checkout.IsFormInvalid(), "A missing address must invalidate the shipping field");
                    actual = checkout.GetRequiredMessage();
                }
                else
                {
                    var response = checkout.SubmitAndGetResponse();
                    Assert.AreEqual(400, response.Status, "Invalid shipping data must return validation HTTP 400, not a server error");
                    using var json = JsonDocument.Parse(response.Body);
                    Assert.IsTrue(
                        json.RootElement.TryGetProperty("errors", out var errors)
                        && errors.TryGetProperty("ShippingAddress", out var messages)
                        && messages.ValueKind == JsonValueKind.Array
                        && messages.GetArrayLength() > 0,
                        "The response must identify ShippingAddress validation errors"
                    );
                    actual = checkout.GetErrorMessage();
                    test.Info("Verified HTTP 400 and the ShippingAddress validation field in the genuine checkout response");
                }

                Assert.AreEqual(data.ExpectedMessage, actual);
                Assert.AreEqual(GlobalConstants.checkoutPageUrl, ManageDriver.driver.Url);
                test.Info($"Verified the exact displayed validation message: {actual}");
                cart!.Open();
                Assert.AreEqual(1, cart.GetQuantity());
                Assert.AreEqual(product.Price, cart.GetTotal());
                var orders = new OrdersPage();
                orders.Open();
                Assert.AreEqual(0, orders.GetCount(), "Invalid checkout must not create an order");
                test.Info("Verified that no order was created and the valid cart was preserved");
            }, useCart: true);
        }

        [TestMethod]
        public void TestProductReviews_SEL10()
        {
            var test = ReportManager.Extent.CreateTest("SEL-10 – Product Review Validation");
            ShoppingAssistantMethods.Run(test, (product, customer, _) =>
            {
                var details = new ProductDetailsPage(ManageDriver.driver);
                details.OpenReviews(product.Id);
                Assert.AreEqual(0, details.ReviewCount(), "This case's new product must have no historical reviews");
                string comment = $"Rahaf review {Guid.NewGuid():N}";
                details.SubmitReview(comment, "4");
                details.WaitForReview(comment);
                Assert.AreEqual(4, details.GetRating(comment));
                details.OpenReviews(product.Id);
                details.WaitForReview(comment);
                Assert.AreEqual(1, details.ReviewCount());
                Assert.AreEqual(4, details.GetRating(comment));
                test.Info("Verified the valid review text and rating persisted after reload");
                details.SubmitReview("", "4");
                Assert.IsTrue(details.IsReviewInvalid(), "The subsequent empty comment must invalidate the review form");
                details.OpenReviews(product.Id);
                details.WaitForReview(comment);
                Assert.AreEqual(1, details.ReviewCount(), "The rejected review must not add another record");
                Assert.AreEqual(4, details.GetRating(comment));
                test.Info("Submitted the invalid review after the valid review and verified the persisted list was unchanged");
            });
        }

        [TestMethod]
        public void TestCustomerCannotAccessAdmin_SEL13()
        {
            var test = ReportManager.Extent.CreateTest("SEL-13 – Customer Admin Access Denied");
            try
            {
                CustomerAssistantMethods.RegisterCustomer(test: test);
                CommonMethods.NavigateToURL(GlobalConstants.adminPageUrl);
                Assert.IsTrue(CommonMethods.WaitForUrl(GlobalConstants.homePageUrl), "The customer must be redirected away from admin");
                Assert.IsFalse(new AdminDashboardPage().IsVisible());
                Assert.IsTrue(new NavbarPage(ManageDriver.driver).IsUserLoggedIn());
                test.Pass("Direct admin access was denied while preserving the customer session");
            }
            catch (Exception ex)
            {
                ReportManager.FailTest(test, ex);
                throw;
            }
        }
    }
}
