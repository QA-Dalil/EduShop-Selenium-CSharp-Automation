using AventStack.ExtentReports;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.AssistantMethods
{
    // Reads checkout cases and verifies order creation and customer order details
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

        public static TestCheckout ReadCheckoutDataFromExcel(int row)
        {
            var sheet = CommonMethods.ReadExcel(GlobalConstants.CheckoutSheet);
            using var workbook = sheet.Workbook;
            string[] headers =
            {
                "TestCaseId",
                "ShippingAddress",
                "PaymentMethod",
                "ExpectedMessage",
                "TestCaseName"
            };
            for (int c = 0; c < headers.Length; c++)
                if (sheet.Cell(1, c + 1).GetString() != headers[c])
                    throw new InvalidDataException($"Checkout column {c + 1} must be {headers[c]}");
            var data = new TestCheckout
            {
                TestCaseId = sheet.Cell(row, 1).GetString().Trim(),
                ShippingAddress = sheet.Cell(row, 2).GetString(),
                PaymentMethod = sheet.Cell(row, 3).GetString().Trim(),
                ExpectedMessage = sheet.Cell(row, 4).GetString().Trim(),
                TestCaseName = sheet.Cell(row, 5).GetString().Trim()
            };
            if (string.IsNullOrWhiteSpace(data.TestCaseId)
                || string.IsNullOrWhiteSpace(data.TestCaseName)
                || string.IsNullOrWhiteSpace(data.PaymentMethod)
                || string.IsNullOrWhiteSpace(data.ExpectedMessage))
                throw new InvalidDataException($"Checkout row {row} requires ID, name, payment and expected message");
            return data;
        }
    }
}
