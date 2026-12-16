using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;
using System.Globalization;

namespace EduShopTest.AssistantMethods
{
    // Reuses registration and login while reserving one customer exclusively for cart automation
    internal class CartAssistantMethods
    {
        private static TestUser? dedicatedCustomer;

        // A newly registered customer is reserved for cart automation throughout this assembly run
        public static void EstablishCustomerSession()
        {
            CommonMethods.ClearSession();
            if (dedicatedCustomer == null)
            {
                int row = CommonMethods.GetTestDataRows(GlobalConstants.RegisterSheet).First();
                var customer = RegisterAssistantMethods.ReadRegisterDataFromExcel(row);
                CommonMethods.NavigateToURL(GlobalConstants.registerLink);
                RegisterAssistantMethods.FillRegisterForm(customer);
                VerifyAuthentication(customer);
                dedicatedCustomer = customer;
                CommonMethods.ClearSession();
            }
            CommonMethods.NavigateToURL(GlobalConstants.loginLink);
            LoginAssistantMethods.FillLoginForm(dedicatedCustomer);
            VerifyAuthentication(dedicatedCustomer);
        }

        private static void VerifyAuthentication(TestUser customer)
        {
            if (!CommonMethods.WaitForUrl(GlobalConstants.homePageUrl))
                throw new InvalidOperationException("The dedicated customer did not reach the home page");
            var navbar = new NavbarPage(ManageDriver.driver);
            if (!navbar.IsUserLoggedIn() || navbar.GetLoggedInUserName() != customer.FirstName)
                throw new InvalidOperationException("The dedicated customer identity could not be verified");
        }

        // Read the current price and stock before any cart operation
        public static (string Name, decimal Price, int Stock) ReadProduct()
        {
            var details = new ProductDetailsPage(ManageDriver.driver);
            details.Open(GlobalConstants.CartProductId);
            int stock = details.GetStock();
            if (stock < 1) throw new InvalidOperationException("The selected cart product is out of stock");
            return (details.GetName(), details.GetPrice(), stock);
        }

        public static (string Name, decimal Price) AddOneFromHome(CartPage cart)
        {
            CommonMethods.NavigateToURL(GlobalConstants.homePageUrl);
            HomeAssistantMethods.FilterByCategory(GlobalConstants.BooksCategory);
            var home = new HomePage(ManageDriver.driver);
            string name = home.GetProductName(home.GetCartProduct(GlobalConstants.CartProductId));
            decimal price = home.GetUndiscountedPrice(GlobalConstants.CartProductId);
            if (!home.IsCartProductAvailable(GlobalConstants.CartProductId))
                throw new InvalidOperationException("The selected product Add button is disabled");
            cart.BeginOperation();
            home.AddCartProductOnce(GlobalConstants.CartProductId, name);
            var response = cart.WaitForResponse("/api/cart/items");
            if (response.Status != 200)
                throw new InvalidOperationException($"Add to Cart returned HTTP {response.Status}");
            new NavbarPage(ManageDriver.driver).WaitForCartCount(1);
            cart.Open();
            cart.WaitForQuantity(1);
            return (name, price);
        }

        public static void SeedQuantityFromDetails(CartPage cart, int quantity)
        {
            var details = new ProductDetailsPage(ManageDriver.driver);
            details.Open(GlobalConstants.CartProductId);
            details.EnterQuantity(quantity);
            cart.BeginOperation();
            details.AddOnce();
            var response = cart.WaitForResponse("/api/cart/items");
            if (response.Status != 200)
                throw new InvalidOperationException($"Initial valid Add returned HTTP {response.Status}");
            details.WaitForSuccess();
            new NavbarPage(ManageDriver.driver).WaitForCartCount(quantity);
            cart.Open();
            cart.WaitForQuantity(quantity);
        }

        public static TestCartQuantity ReadQuantityDataFromExcel(int row)
        {
            var worksheet = CommonMethods.ReadExcel(GlobalConstants.CartQuantitySheet);
            using var workbook = worksheet.Workbook;
            string[] headers = { "TestCaseId", "Quantity", "ExpectedResult", "TestCaseName" };
            for (int column = 1; column <= headers.Length; column++)
                if (worksheet.Cell(1, column).GetString().Trim() != headers[column - 1])
                    throw new InvalidDataException($"CartQuantity column {column} must be {headers[column - 1]}");
            var data = new TestCartQuantity
            {
                TestCaseId = worksheet.Cell(row, 1).GetString().Trim(),
                Quantity = worksheet.Cell(row, 2).GetString().Trim(),
                ExpectedResult = worksheet.Cell(row, 3).GetString().Trim(),
                TestCaseName = worksheet.Cell(row, 4).GetString().Trim()
            };
            if (string.IsNullOrWhiteSpace(data.TestCaseId) || string.IsNullOrWhiteSpace(data.TestCaseName) ||
                string.IsNullOrWhiteSpace(data.Quantity))
                throw new InvalidDataException($"CartQuantity row {row} requires TestCaseId, Quantity and TestCaseName");
            if (data.ExpectedResult != "Valid" && data.ExpectedResult != "Invalid")
                throw new InvalidDataException($"CartQuantity row {row} has unsupported ExpectedResult");
            if (data.Quantity != "Stock+1" && !int.TryParse(data.Quantity, NumberStyles.Integer,
                CultureInfo.InvariantCulture, out _))
                throw new InvalidDataException($"CartQuantity row {row} requires an integer or Stock+1");
            return data;
        }

        public static int ResolveQuantity(TestCartQuantity data, int stock)
        {
            return data.Quantity == "Stock+1" ? checked(stock + 1) :
                int.Parse(data.Quantity, CultureInfo.InvariantCulture);
        }

        public static (string Name, decimal Price) AddOneFromHome(CartPage cart, int productId)
        {
            CommonMethods.NavigateToURL(GlobalConstants.homePageUrl);
            HomeAssistantMethods.FilterByCategory(GlobalConstants.BooksCategory);
            var home = new ProductListPage(ManageDriver.driver);
            string name = home.GetProductName(home.GetCartProduct(productId));
            decimal price = home.GetUndiscountedPrice(productId);
            if (!home.IsCartProductAvailable(productId))
                throw new InvalidOperationException("The selected product Add button is disabled");
            cart.BeginOperation();
            home.AddCartProductOnce(productId, name);
            var response = cart.WaitForResponse(GlobalConstants.CartItemsApi);
            if (response.Status != 200)
                throw new InvalidOperationException($"Add to Cart returned HTTP {response.Status}");
            new NavbarPage(ManageDriver.driver).WaitForCartCount(1);
            cart.Open();
            cart.WaitForQuantity(1);
            return (name, price);
        }
    }
}
