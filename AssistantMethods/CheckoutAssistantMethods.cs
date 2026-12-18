using AventStack.ExtentReports;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.AssistantMethods
{
    // Verifies checkout confirmation and the customer order details
    internal class CheckoutAssistantMethods
    {

        public static (int Id, decimal Total, string ProductName) PlaceOrder(ExtentTest test, TestAdminProduct ownedProduct, CartPage cart)
        {
            cart.Clear();
            var product = CartAssistantMethods.AddOneFromHome(cart, ownedProduct.Id);
            Assert.AreEqual(product.Price, cart.GetTotal(), "One item must have its independently read product price");
            test.Info("Added one product and verified the cart total before checkout");
            var page = new CheckoutPage();
            page.Open();
            Assert.AreEqual(product.Price, page.GetTotal(), "Checkout must preserve the independently calculated total");
            page.Fill(new TestCheckout { ShippingAddress = GlobalConstants.ShippingAddress });
            test.Info("Entered shipping information and selected cash on delivery");
            page.Submit();
            Assert.AreEqual("Order Placed Successfully!", page.GetConfirmation());
            int id = page.GetOrderId();
            Assert.IsTrue(id > 0, "Confirmation must identify the created order");
            test.Info($"Order #{id} confirmed; expected total {product.Price:F2}");
            return (id, product.Price, product.Name);
        }

        public static void VerifyOrder((int Id, decimal Total, string ProductName) order, string status)
        {
            var orders = new OrdersPage();
            orders.Open();
            orders.WaitForOrder(order.Id);
            Assert.AreEqual(order.Total, orders.GetTotal(order.Id), "My Orders total must match the price read before checkout");
            Assert.AreEqual(status, orders.GetStatus(order.Id), "My Orders status must match the expected state");
            string contents = orders.GetContents(order.Id);
            StringAssert.Contains(contents, order.ProductName);
            StringAssert.Contains(contents, "Qty: 1");
            StringAssert.Contains(contents, GlobalConstants.ShippingAddress);
        }
    }
}
