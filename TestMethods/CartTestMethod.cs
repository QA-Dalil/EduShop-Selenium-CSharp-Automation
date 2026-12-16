using AventStack.ExtentReports;
using EduShopTest.AssistantMethods;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.TestMethods
{
    // Verifies cart amounts and Excel-driven quantity behavior with owned data
    [TestClass]
    public class CartTestMethod
    {
        [TestMethod]
        public void TestShoppingCartVerification_SEL05()
        {
            var test = ReportManager.Extent.CreateTest("SEL-05 – Shopping Cart Verification");
            ShoppingAssistantMethods.Run(test, (owned, customer, cart) =>
            {
                var product = CartAssistantMethods.AddOneFromHome(cart!, owned.Id);
                test.Info("Added the owned product exactly once and verified its response, success message and navbar count");
                VerifyCart(test, cart!, product.Name, product.Price, 1);
            }, useCart: true);
        }

        public static IEnumerable<object[]> QuantityCases => CommonMethods.GetExcelCases(GlobalConstants.CartQuantitySheet, 4);

        public static string CaseDisplayName(System.Reflection.MethodInfo method, object[] data) => CommonMethods.ExcelCaseDisplayName(method, data);

        [TestMethod]
        [DynamicData(nameof(QuantityCases), DynamicDataDisplayName = nameof(CaseDisplayName))]
        public void TestDataDrivenCartQuantityValidation_SEL06(int row, string caseName)
        {
            var node = ReportManager.CreateDataCase("SEL-06 – Data-Driven Cart Quantity Validation", caseName, row);
            ShoppingAssistantMethods.Run(node, (owned, customer, ownedCart) =>
            {
                if (row == 0)
                {
                    CommonMethods.GetTestDataRows(GlobalConstants.CartQuantitySheet);
                    throw new InvalidDataException("Excel discovery failed");
                }

                var data = CartAssistantMethods.ReadQuantityDataFromExcel(row);
                var cart = ownedCart!;
                var product = CartAssistantMethods.ReadProduct(owned.Id);
                int requested = CartAssistantMethods.ResolveQuantity(data, product.Stock);
                node.Info($"Product ID {owned.Id}: {product.Name}; current stock: {product.Stock}; expected unit price: {product.Price:F2}");
                node.Info($"Excel quantity: {data.Quantity}; requested quantity: {requested}; expected behavior: {data.ExpectedResult}");
                if (data.ExpectedResult == "Valid")
                {
                    Assert.IsTrue(
                        requested >= 1 && requested <= product.Stock && requested <= 100,
                        $"Valid quantity {requested} requires enough stock and API range 1..100; stock {product.Stock}"
                    );
                    CartAssistantMethods.AddOneFromHome(cart, owned.Id);
                    for (int next = 2; next <= requested; next++)
                    {
                        var response = cart.IncreaseOnce();
                        Assert.AreEqual(200, response.Status, $"Updating quantity to {next} must succeed");
                        cart.WaitForQuantity(next);
                    }

                    node.Info($"Completed the genuine cart updates to quantity {requested}");
                    VerifyCart(node, cart, product.Name, product.Price, requested);
                }
                else
                {
                    Assert.IsTrue(
                        requested <= 0 || requested > product.Stock || requested > 100,
                        "An invalid test quantity must be outside the supported range or stock"
                    );
                    VerifyInvalidQuantity(node, cart, owned.Id, product.Name, product.Price, product.Stock, requested);
                }
            }, useCart: true);
        }

        // Log actual and expected amounts before the first price assertion can fail
        private static void VerifyCart(ExtentTest test, CartPage cart, string name, decimal price, int quantity)
        {
            decimal expectedSubtotal = Math.Round(price * quantity, 2);
            decimal expectedTotal = expectedSubtotal;
            int rowCount = cart.GetRowCount();
            Assert.AreEqual(1, rowCount, $"Expected 1 product row, actual {rowCount}");
            int actualQuantity = cart.GetQuantity();
            int badge = new NavbarPage(ManageDriver.driver).GetCartCount();
            int summaryCount = cart.GetSummaryCount();
            decimal actualPrice = cart.GetUnitPrice();
            decimal subtotal = cart.GetSubtotal();
            decimal amount = cart.GetSummaryAmount();
            decimal total = cart.GetTotal();
            test.Log(Status.Info, $"Expected product: {name}; actual product: {cart.GetProductName()}");
            test.Log(
                Status.Info,
                $"Expected quantity: {quantity}; actual quantity: {actualQuantity}; navbar count: {badge}; summary item count: {summaryCount}"
            );
            test.Log(Status.Info, $"Expected unit price: {price:F2}; actual unit price: {actualPrice:F2}");
            test.Log(
                Status.Info,
                $"Expected subtotal: {expectedSubtotal:F2}; actual subtotal: {subtotal:F2}; summary amount: {amount:F2}"
            );
            test.Log(Status.Info, $"Expected total: {expectedTotal:F2}; actual total: {total:F2}; shipping: {cart.GetShipping()}");
            Assert.AreEqual(name, cart.GetProductName(), "The selected product name must match the cart product");
            Assert.AreEqual(quantity, actualQuantity, $"Expected quantity {quantity}, actual {actualQuantity}");
            Assert.AreEqual(quantity, badge, $"Expected navbar count {quantity}, actual {badge}");
            Assert.AreEqual(quantity, summaryCount, $"Expected summary item count {quantity}, actual {summaryCount}");
            Assert.AreEqual(price, actualPrice, $"Expected unit price {price:F2}, actual {actualPrice:F2}");
            Assert.AreEqual(
                expectedSubtotal,
                subtotal,
                $"{(quantity > 10 ? "BUG-02: " : "")}Expected subtotal {expectedSubtotal:F2}, actual {subtotal:F2}"
            );
            Assert.AreEqual(expectedSubtotal, amount, $"Expected summary amount {expectedSubtotal:F2}, actual {amount:F2}");
            Assert.AreEqual("Free", cart.GetShipping(), "Shipping should be Free");
            Assert.AreEqual(expectedTotal, total, $"Expected total {expectedTotal:F2}, actual {total:F2}");
        }

        private static void VerifyInvalidQuantity(ExtentTest node, CartPage cart, int productId, string name, decimal price, int stock, int requested)
        {
            if (requested == 0)
            {
                CartAssistantMethods.AddOneFromHome(cart, productId);
                node.Log(Status.Info, "Initial quantity: 1; attempted zero is prevented by the disabled cart Minus control");
                Assert.IsTrue(cart.IsMinusDisabled(), "Minus must be disabled at quantity 1 to prevent a zero update");
                cart.Open();
                VerifyCart(node, cart, name, price, 1);
                node.Log(Status.Info, "Validation outcome: UI prevention verified; no zero request was submitted");
                return;
            }

            if (requested == stock + 1 && stock < 100)
            {
                CartAssistantMethods.SeedQuantityFromDetails(cart, productId, stock);
                decimal beforeSubtotal = cart.GetSubtotal();
                decimal beforeTotal = cart.GetTotal();
                node.Log(
                    Status.Info,
                    $"Initial quantity: {stock}; initial displayed subtotal: {beforeSubtotal:F2}; initial displayed total: {beforeTotal:F2}; independently correct initial amount: {price * stock:F2}"
                );
                var response = cart.IncreaseOnce();
                if (response.Status == 200)
                    cart.WaitForQuantity(stock + 1);
                cart.Open();
                node.Log(
                    Status.Info,
                    $"Cart Plus request completed with HTTP {response.Status}; expected preserved quantity: {stock}; actual quantity: {cart.GetQuantity()}; navbar count: {new NavbarPage(ManageDriver.driver).GetCartCount()}; summary count: {cart.GetSummaryCount()}"
                );
                node.Log(
                    Status.Info,
                    $"Expected unit price: {price:F2}; actual unit price: {cart.GetUnitPrice():F2}; independently expected subtotal for retained quantity: {Math.Round(price * stock, 2):F2}; actual subtotal: {cart.GetSubtotal():F2}; independently expected total: {Math.Round(price * stock, 2):F2}; actual total: {cart.GetTotal():F2}"
                );
                Assert.IsTrue(
                    IsQuantityRejection(response),
                    $"BUG-01: Quantity {requested} exceeds stock {stock} and must be rejected; actual HTTP {response.Status}, persisted quantity {cart.GetQuantity()}"
                );
                Assert.AreEqual(stock, cart.GetQuantity(), "Rejected quantity update must preserve the original quantity");
                Assert.AreEqual(beforeSubtotal, cart.GetSubtotal(), "Rejected update must preserve the previous subtotal");
                Assert.AreEqual(beforeTotal, cart.GetTotal(), "Rejected update must preserve the previous total");
                VerifyCart(node, cart, name, price, stock);
                node.Log(
                    Status.Info,
                    "Validation outcome: a quantity-specific rejected response and unchanged persisted cart were verified"
                );
                return;
            }

            // Use the details input for invalid values that cart buttons cannot enter
            var details = new ProductDetailsPage(ManageDriver.driver);
            details.Open(productId);
            details.EnterQuantity(requested);
            node.Log(
                Status.Info,
                "Initial quantity: 0 (verified empty cart); entered the requested number through the product details input"
            );
            cart.BeginOperation();
            details.AddOnce();
            var result = cart.WaitForResponse(GlobalConstants.CartItemsApi);
            node.Log(
                Status.Info,
                $"Completed the genuine Add request; HTTP {result.Status}; expected quantity: 0; expected subtotal and total: 0.00"
            );
            node.Log(Status.Info, $"Visible product feedback after response: {details.GetVisibleFeedback()}");
            Assert.IsTrue(
                IsQuantityRejection(result),
                $"Invalid quantity {requested} requires a quantity-specific rejection; actual HTTP {result.Status}"
            );
            cart.Open();
            Assert.AreEqual(0, cart.GetRowCount(), "A rejected Add must leave the cart empty");
            Assert.IsTrue(cart.IsEmpty(), "The exact Your cart is empty message must be visible");
            Assert.AreEqual(0, new NavbarPage(ManageDriver.driver).GetCartCount(), "A rejected Add must preserve navbar count zero");
            node.Log(
                Status.Info,
                "Actual quantity: 0; unit price/subtotal/total are not displayed in the verified empty cart; expected unit price before Add: " + price.ToString("F2")
            );
            node.Log(
                Status.Info,
                "Validation outcome: HTTP 400 quantity validation and an unchanged empty persisted cart were verified; visible product feedback was logged before leaving the details page"
            );
        }

        private static bool IsQuantityRejection((int Status, string Body) response)
        {
            return response.Status == 400
                && (response.Body.Contains("\"Quantity\"", StringComparison.Ordinal)
                || response.Body.Contains("Insufficient stock. Available:", StringComparison.Ordinal));
        }
    }
}
