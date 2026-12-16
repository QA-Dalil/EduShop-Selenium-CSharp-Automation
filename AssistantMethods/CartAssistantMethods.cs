using EduShopTest.Data;
using EduShopTest.Helpers;
using EduShopTest.POM;
using System.Globalization;

namespace EduShopTest.AssistantMethods
{
    // Reads quantity cases and performs cart actions for a supplied test product
    internal class CartAssistantMethods
    {
        public static (string Name, decimal Price, int Stock) ReadProduct(int productId)
        {
            var details = new ProductDetailsPage(ManageDriver.driver);
            details.Open(productId);
            int stock = details.GetStock();
            if (stock < 1)
                throw new InvalidOperationException("The selected cart product is out of stock");
            return (details.GetName(), details.GetPrice(), stock);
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

        public static void SeedQuantityFromDetails(CartPage cart, int productId, int quantity)
        {
            var details = new ProductDetailsPage(ManageDriver.driver);
            details.Open(productId);
            details.EnterQuantity(quantity);
            cart.BeginOperation();
            details.AddOnce();
            var response = cart.WaitForResponse(GlobalConstants.CartItemsApi);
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
            string[] headers =
            {
                "TestCaseId",
                "Quantity",
                "ExpectedResult",
                "TestCaseName"
            };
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
            if (string.IsNullOrWhiteSpace(data.TestCaseId)
                || string.IsNullOrWhiteSpace(data.TestCaseName)
                || string.IsNullOrWhiteSpace(data.Quantity))
                throw new InvalidDataException($"CartQuantity row {row} requires TestCaseId, Quantity and TestCaseName");
            if (data.ExpectedResult != "Valid" && data.ExpectedResult != "Invalid")
                throw new InvalidDataException($"CartQuantity row {row} has unsupported ExpectedResult");
            if (data.Quantity != "Stock+1"
                && !int.TryParse(data.Quantity, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
                throw new InvalidDataException($"CartQuantity row {row} requires an integer or Stock+1");
            return data;
        }

        public static int ResolveQuantity(TestCartQuantity data, int stock)
        {
            return data.Quantity == "Stock+1" ? checked(stock + 1) : int.Parse(data.Quantity, CultureInfo.InvariantCulture);
        }
    }
}
