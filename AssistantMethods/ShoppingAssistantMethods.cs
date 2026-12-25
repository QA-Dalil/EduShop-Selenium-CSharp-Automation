using AventStack.ExtentReports;
using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;

namespace EduShopTest.AssistantMethods
{
    // Owns shopping test setup, failure capture and cleanup of case-specific data
    internal class ShoppingAssistantMethods
    {
        public static void Run(
            ExtentTest test,
            Action<TestAdminProduct, TestUser, CartPage?> execute,
            bool useCart = false,
            Action? cleanup = null,
            IReadOnlyCollection<TestAdminProduct>? additionalProducts = null
        )
        {
            var product = new TestAdminProduct();
            TestUser? customer = null;
            CartPage? cart = null;
            var attemptedProducts = new List<TestAdminProduct>();
            bool failed = false;
            var cleanupErrors = new List<Exception>();
            try
            {
                CustomerAssistantMethods.LoginAdmin(test);
                var products = new AdminProductsPage();
                products.Open();
                foreach (var owned in new[] { product }.Concat(additionalProducts ?? Array.Empty<TestAdminProduct>()))
                {
                    // Reopen the dashboard so each product starts from fresh form defaults
                    if (attemptedProducts.Count > 0)
                    {
                        new AdminDashboardPage().Open();
                        products.Open();
                    }
                    attemptedProducts.Add(owned);
                    products.Create(owned);
                    test.Info($"Created independent product ID {owned.Id}: {owned.Name}; stock {owned.Stock}; price {owned.Price:F2}");
                }
                customer = CustomerAssistantMethods.RegisterCustomer(test: test);
                if (useCart)
                {
                    cart = new CartPage(ManageDriver.driver);
                    cart.Clear();
                    test.Info("Verified an empty cart owned by this case's unique customer");
                }

                execute(product, customer, cart);
            }
            catch (Exception ex)
            {
                failed = true;
                // Capture the failure state before cleanup switches users or changes the page
                ReportManager.FailTest(test, ex);
                throw;
            }
            finally
            {
                if (cleanup != null && customer != null)
                {
                    try
                    {
                        CustomerAssistantMethods.Login(customer);
                        cleanup();
                    }
                    catch (Exception ex)
                    {
                        ReportManager.FailTest(test, ex);
                        cleanupErrors.Add(ex);
                    }
                }

                if (cart != null)
                {
                    try
                    {
                        CustomerAssistantMethods.Login(customer!);
                        cart.Clear();
                        test.Info("Cleanup verified: the case's customer cart is empty");
                    }
                    catch (Exception ex)
                    {
                        ReportManager.FailTest(test, ex);
                        cleanupErrors.Add(ex);
                    }
                    finally
                    {
                        try
                        {
                            cart.Dispose();
                        }
                        catch (Exception ex)
                        {
                            ReportManager.FailTest(test, ex);
                            cleanupErrors.Add(ex);
                        }
                    }
                }

                foreach (var owned in attemptedProducts.AsEnumerable().Reverse())
                {
                    try
                    {
                        CustomerAssistantMethods.LoginAdmin();
                        var products = new AdminProductsPage();
                        products.Open();
                        products.DeleteIfPresent(owned);
                        test.Info($"Cleanup verified: no active product remains for the unique test name {owned.Name}");
                    }
                    catch (Exception ex)
                    {
                        ReportManager.FailTest(test, ex);
                        cleanupErrors.Add(ex);
                    }
                }

                // A cleanup error must not replace the original scenario failure
                if (!failed && cleanupErrors.Count > 0)
                    throw new AggregateException("Test data cleanup failed", cleanupErrors);
            }

            test.Pass("The scenario assertions and owned test data cleanup completed successfully");
        }
    }
}
