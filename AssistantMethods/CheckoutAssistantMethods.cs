using AventStack.ExtentReports;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.AssistantMethods
{
    // Reads checkout cases and verifies order creation and customer order details
    internal class CheckoutAssistantMethods
    {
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

        // Adds distinct owned products without relying on seeded stock or another test
        public static (int Id, decimal Total, string ProductName) PlaceOrder(
            ExtentTest test, IReadOnlyList<TestAdminProduct> products, CartPage cart)
        {
            cart.Clear();
            decimal expectedTotal = 0;
            for (int i = 0; i < products.Count; i++)
            {
                var product = products[i];
                CommonMethods.NavigateToURL(GlobalConstants.homePageUrl);
                HomeAssistantMethods.SearchForProduct(product.Name);
                var list = new ProductListPage(ManageDriver.driver);
                decimal price = list.GetUndiscountedPrice(product.Id);
                Assert.AreEqual(product.Price, price, "The product price must match the admin input");
                expectedTotal += price;
                cart.BeginOperation();
                list.AddCartProductOnce(product.Id, product.Name);
                Assert.AreEqual(200, cart.WaitForResponse(GlobalConstants.CartItemsApi).Status);
                new NavbarPage(ManageDriver.driver).WaitForCartCount(i + 1);
            }

            cart.Open();
            Assert.AreEqual(products.Count, cart.GetRowCount());
            Assert.AreEqual(products.Count, cart.GetSummaryCount());
            Assert.AreEqual(expectedTotal, cart.GetTotal());
            test.Info($"Verified {products.Count} distinct products and independently calculated total {expectedTotal:F2}");
            var checkout = new CheckoutPage();
            checkout.Open();
            Assert.AreEqual(expectedTotal, checkout.GetTotal());
            checkout.Fill(new TestCheckout { ShippingAddress = GlobalConstants.ShippingAddress });
            checkout.Submit();
            Assert.AreEqual("Order Placed Successfully!", checkout.GetConfirmation());
            int id = checkout.GetOrderId();
            Assert.IsTrue(id > 0);
            test.Info($"Order #{id} confirmed with {products.Count} distinct products; expected total {expectedTotal:F2}");
            return (id, expectedTotal, products[0].Name);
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
