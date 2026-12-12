using AventStack.ExtentReports;
using EduShopTest.AssistantMethods;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.TestMethods
{
    // Executes isolated cart scenarios and preserves application failures across Excel rows
    [TestClass]
    public class CartTestMethod
    {
        [TestMethod]
        public void TestShoppingCartVerification_SEL05()
        {
            var test = ReportManager.Extent.CreateTest("SEL-05 – Shopping Cart Verification");
            var failures = new List<string>();
            CartPage? cart = null;
            try
            {
                CartAssistantMethods.EstablishCustomerSession();
                test.Log(Status.Info, "Registered an isolated automation customer when needed and verified reusable login");
                cart = new CartPage(ManageDriver.driver);
                cart.Clear();
                test.Log(Status.Info, "Initial quantity: 0; verified an empty dedicated cart through a successful cart response and the UI");
                var product = CartAssistantMethods.AddOneFromHome(cart);
                test.Log(Status.Info, $"Selected product ID {GlobalConstants.CartProductId}: {product.Name}; read home price {product.Price:F2} before one Add click");
                test.Log(Status.Info, "Verified the exact product success notification, HTTP 200 Add response and navbar count 1");
                VerifyCart(test, cart, product.Name, product.Price, 1);
            }
            catch (Exception ex)
            {
                ReportManager.FailTest(test, ex);
                failures.Add(ex.Message);
            }
            finally
            {
                CleanupCart(cart, test, failures);
                StopObserving(cart, test, failures);
            }
            Assert.AreEqual(0, failures.Count, string.Join(Environment.NewLine, failures));
            test.Pass("Shopping cart contents, counts, prices and free shipping matched the independent expectations");
        }

        [TestMethod]
        public void TestDataDrivenCartQuantityValidation_SEL06()
        {
            var test = ReportManager.Extent.CreateTest("SEL-06 – Data-Driven Cart Quantity Validation");
            var failures = new List<string>();
            CartPage? cart = null;
            try
            {
                var rows = CommonMethods.GetTestDataRows(GlobalConstants.CartQuantitySheet);
                CartAssistantMethods.EstablishCustomerSession();
                test.Log(Status.Info, "Verified the isolated automation customer login; reused this session between independent cart cases");
                cart = new CartPage(ManageDriver.driver);
                foreach (int row in rows)
                {
                    ExtentTest? node = null;
                    bool failed = false;
                    try
                    {
                        var data = CartAssistantMethods.ReadQuantityDataFromExcel(row);
                        node = test.CreateNode($"{data.TestCaseId} - {data.TestCaseName}");
                        node.Log(Status.Info, $"Source Excel row: {row}");
                        // Identity remains visible on every page even though the current URL changes
                        Assert.IsTrue(new NavbarPage(ManageDriver.driver).IsUserLoggedIn(), "The dedicated customer must remain authenticated");
                        cart.Clear();
                        node.Log(Status.Info, "Established an independently verified empty cart baseline");
                        var product = CartAssistantMethods.ReadProduct();
                        int requested = CartAssistantMethods.ResolveQuantity(data, product.Stock);
                        node.Log(Status.Info, $"Product ID {GlobalConstants.CartProductId}: {product.Name}; current stock: {product.Stock}; expected unit price: {product.Price:F2}");
                        node.Log(Status.Info, $"Excel quantity: {data.Quantity}; requested quantity: {requested}; expected behavior: {data.ExpectedResult}");
                        if (data.Quantity == "Stock+1")
                            node.Log(Status.Info, "Stock+1 is resolved from the current product stock for this record");
                        if (data.ExpectedResult == "Valid")
                        {
                            Assert.IsTrue(requested >= 1 && requested <= product.Stock && requested <= 100,
                                $"Valid quantity {requested} requires current stock >= quantity and quantity within API range 1..100; stock {product.Stock}");
                            CartAssistantMethods.AddOneFromHome(cart);
                            node.Log(Status.Info, "Initial quantity: 1; added exactly once from home and verified completion");
                            for (int next = 2; next <= requested; next++)
                            {
                                var response = cart.IncreaseOnce();
                                Assert.AreEqual(200, response.Status, $"Updating quantity to {next} should succeed; HTTP {response.Status}");
                                cart.WaitForQuantity(next);
                            }
                            node.Log(Status.Info, $"Completed cart Plus updates to requested quantity {requested}");
                            VerifyCart(node, cart, product.Name, product.Price, requested);
                        }
                        else
                        {
                            Assert.IsTrue(requested <= 0 || requested > product.Stock || requested > 100,
                                $"Invalid case requires a quantity outside stock or supported range; requested {requested}, stock {product.Stock}");
                            VerifyInvalidQuantity(node, cart, product.Name, product.Price, product.Stock, requested);
                        }
                    }
                    catch (Exception ex)
                    {
                        failed = true;
                        if (node == null)
                        {
                            node = test.CreateNode($"Excel row {row} - Invalid test data");
                            node.Log(Status.Info, $"Source Excel row: {row}");
                        }
                        ReportManager.FailTest(node, ex);
                        failures.Add($"Excel row {row}: {ex.Message}");
                    }
                    finally
                    {
                        int previousFailures = failures.Count;
                        CleanupCart(cart, node ?? test, failures);
                        failed |= failures.Count > previousFailures;
                    }
                    if (!failed) node!.Pass("The requested quantity behavior matched the expected result and cart cleanup succeeded");
                }
            }
            catch (Exception ex)
            {
                ReportManager.FailTest(test, ex);
                failures.Add(ex.Message);
            }
            finally { StopObserving(cart, test, failures); }
            Assert.AreEqual(0, failures.Count, string.Join(Environment.NewLine, failures));
        }

        // Assert and log all independent amounts before the first assertion can fail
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
            test.Log(Status.Info, $"Expected quantity: {quantity}; actual quantity: {actualQuantity}; navbar count: {badge}; summary item count: {summaryCount}");
            test.Log(Status.Info, $"Expected unit price: {price:F2}; actual unit price: {actualPrice:F2}");
            test.Log(Status.Info, $"Expected subtotal: {expectedSubtotal:F2}; actual subtotal: {subtotal:F2}; summary amount: {amount:F2}");
            test.Log(Status.Info, $"Expected total: {expectedTotal:F2}; actual total: {total:F2}; shipping: {cart.GetShipping()}");
            Assert.AreEqual(name, cart.GetProductName(), "The selected product name must match the cart product");
            Assert.AreEqual(quantity, actualQuantity, $"Expected quantity {quantity}, actual {actualQuantity}");
            Assert.AreEqual(quantity, badge, $"Expected navbar count {quantity}, actual {badge}");
            Assert.AreEqual(quantity, summaryCount, $"Expected summary item count {quantity}, actual {summaryCount}");
            Assert.AreEqual(price, actualPrice, $"Expected unit price {price:F2}, actual {actualPrice:F2}");
            Assert.AreEqual(expectedSubtotal, subtotal, $"Expected subtotal {expectedSubtotal:F2}, actual {subtotal:F2}");
            Assert.AreEqual(expectedSubtotal, amount, $"Expected summary amount {expectedSubtotal:F2}, actual {amount:F2}");
            Assert.AreEqual("Free", cart.GetShipping(), "Shipping should be Free");
            Assert.AreEqual(expectedTotal, total, $"Expected total {expectedTotal:F2}, actual {total:F2}");
        }

        private static void VerifyInvalidQuantity(ExtentTest node, CartPage cart, string name, decimal price, int stock, int requested)
        {
            if (requested == 0)
            {
                CartAssistantMethods.AddOneFromHome(cart);
                node.Log(Status.Info, "Initial quantity: 1; attempted zero is prevented by the disabled cart Minus control");
                Assert.IsTrue(cart.IsMinusDisabled(), "Minus must be disabled at quantity 1 to prevent a zero update");
                // A successful fresh GET verifies that the persisted cart still contains the valid quantity
                cart.Open();
                VerifyCart(node, cart, name, price, 1);
                node.Log(Status.Info, "Validation outcome: UI prevention verified; no zero request was submitted");
                return;
            }

            if (requested == stock + 1 && stock < 100)
            {
                CartAssistantMethods.SeedQuantityFromDetails(cart, stock);
                decimal beforeSubtotal = cart.GetSubtotal();
                decimal beforeTotal = cart.GetTotal();
                node.Log(Status.Info, $"Initial quantity: {stock}; initial displayed subtotal: {beforeSubtotal:F2}; initial displayed total: {beforeTotal:F2}; independently correct initial amount: {price * stock:F2}");
                var response = cart.IncreaseOnce();
                if (response.Status == 200) cart.WaitForQuantity(stock + 1);
                cart.Open();
                node.Log(Status.Info, $"Cart Plus request completed with HTTP {response.Status}; expected preserved quantity: {stock}; actual quantity: {cart.GetQuantity()}; navbar count: {new NavbarPage(ManageDriver.driver).GetCartCount()}; summary count: {cart.GetSummaryCount()}");
                node.Log(Status.Info, $"Expected unit price: {price:F2}; actual unit price: {cart.GetUnitPrice():F2}; independently expected subtotal for retained quantity: {Math.Round(price * stock, 2):F2}; actual subtotal: {cart.GetSubtotal():F2}; independently expected total: {Math.Round(price * stock, 2):F2}; actual total: {cart.GetTotal():F2}");
                Assert.IsTrue(IsQuantityRejection(response), $"Quantity {requested} exceeds stock {stock} and must be rejected; actual HTTP {response.Status}, persisted quantity {cart.GetQuantity()}");
                Assert.AreEqual(stock, cart.GetQuantity(), "Rejected quantity update must preserve the original quantity");
                Assert.AreEqual(beforeSubtotal, cart.GetSubtotal(), "Rejected update must preserve the previous subtotal");
                Assert.AreEqual(beforeTotal, cart.GetTotal(), "Rejected update must preserve the previous total");
                VerifyCart(node, cart, name, price, stock);
                node.Log(Status.Info, "Validation outcome: a quantity-specific rejected response and unchanged persisted cart were verified");
                return;
            }

            // Negative values use the genuine details input because the cart has no numeric input
            var details = new ProductDetailsPage(ManageDriver.driver);
            details.Open(GlobalConstants.CartProductId);
            details.EnterQuantity(requested);
            node.Log(Status.Info, "Initial quantity: 0 (verified empty cart); entered the requested number through the product details input");
            cart.BeginOperation();
            details.AddOnce();
            var result = cart.WaitForResponse("/api/cart/items");
            node.Log(Status.Info, $"Completed the genuine Add request; HTTP {result.Status}; expected quantity: 0; expected subtotal and total: 0.00");
            node.Log(Status.Info, $"Visible product feedback after response: {details.GetVisibleFeedback()}");
            Assert.IsTrue(IsQuantityRejection(result), $"Invalid quantity {requested} requires a quantity-specific rejection; actual HTTP {result.Status}");
            cart.Open();
            Assert.AreEqual(0, cart.GetRowCount(), "A rejected Add must leave the cart empty");
            Assert.IsTrue(cart.IsEmpty(), "The exact Your cart is empty message must be visible");
            Assert.AreEqual(0, new NavbarPage(ManageDriver.driver).GetCartCount(), "A rejected Add must preserve navbar count zero");
            node.Log(Status.Info, "Actual quantity: 0; unit price/subtotal/total are not displayed in the verified empty cart; expected unit price before Add: " + price.ToString("F2"));
            node.Log(Status.Info, "Validation outcome: HTTP 400 quantity validation and an unchanged empty persisted cart were verified; visible product feedback was logged before leaving the details page");
        }

        private static bool IsQuantityRejection((int Status, string Body) response)
        {
            return response.Status == 400 &&
                (response.Body.Contains("\"Quantity\"", StringComparison.Ordinal) ||
                 response.Body.Contains("Insufficient stock. Available:", StringComparison.Ordinal));
        }

        // Capture cleanup errors separately so the original failure and screenshot remain available
        private static void CleanupCart(CartPage? cart, ExtentTest test, List<string> failures)
        {
            if (cart == null) return;
            try
            {
                cart.Clear();
                test.Log(Status.Info, "Cleanup verified: dedicated cart empty, successful GET, no product rows, exact empty message and navbar count zero");
            }
            catch (Exception ex)
            {
                ReportManager.FailTest(test, ex);
                failures.Add("Cart cleanup: " + ex.Message);
            }
        }

        private static void StopObserving(CartPage? cart, ExtentTest test, List<string> failures)
        {
            if (cart == null) return;
            try { cart.Dispose(); }
            catch (Exception ex)
            {
                ReportManager.FailTest(test, ex);
                failures.Add("Cart response observation cleanup: " + ex.Message);
            }
        }
    }
}
