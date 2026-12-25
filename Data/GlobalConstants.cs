namespace EduShopTest.Data
{
    // Shared application settings, test data defaults and file locations
    internal class GlobalConstants
    {
        // Application URLs
        public static readonly string baseUrl = "http://localhost:4200";
        public static readonly string loginLink = baseUrl + "/login";
        public static readonly string homePageUrl = baseUrl + "/";
        public static readonly string registerLink = baseUrl + "/register";
        public static readonly string checkoutPageUrl = baseUrl + "/checkout";
        public static readonly string ordersPageUrl = baseUrl + "/orders";
        public static readonly string wishlistPageUrl = baseUrl + "/wishlist";
        public static readonly string adminPageUrl = baseUrl + "/admin";
        public static readonly string cartPageUrl = baseUrl + "/cart";
        public static readonly string apiBaseUrl = "http://localhost:5000";

        // Routes shared by page navigation and response observation
        public const string ProductApi = "/api/product";
        public const string CartApi = "/api/cart";
        public const string CartItemsApi = CartApi + "/items";
        public const string OrderApi = "/api/order";
        public const string WishlistApi = "/api/wishlist";
        public const string ProductPathPrefix = "/products/";

        public static string ProductPath(int id) => ProductPathPrefix + id;

        public static string ProductUrl(int id) => baseUrl + ProductPath(id);

        public static string ReviewApi(int id) => $"/api/review/product/{id}";

        // Wait timing and private configuration keys
        public const int WaitSeconds = 10;
        public const int PollMilliseconds = 500;
        public const string AdminEmailVariable = "EDUSHOP_ADMIN_EMAIL";
        public const string AdminPasswordVariable = "EDUSHOP_ADMIN_PASSWORD";
        public const string DatabaseConnectionVariable = "EDUSHOP_TEST_DB_CONNECTION_STRING";

        // Inputs for products and orders created by each shopping case
        public const string BooksCategory = "Books";
        public const decimal NewProductPrice = 39.99m;
        public const int NewProductStock = 20;
        public const int ProductPageSize = 12;
        public const string NewProductDescription = "Unique product created by Selenium automation";
        public const string ShippingAddress = "12 University Street, Amman, Jordan";
        public const string PaymentMethod = "CashOnDelivery";
        public const string InitialOrderStatus = "Pending";
        public const string UpdatedOrderStatus = "Processing";

        // Excel worksheet names
        public const string LoginSheet = "Login";
        public const string RegisterSheet = "Register";
        public const string SearchSheet = "Search";
        public const string CartQuantitySheet = "CartQuantity";
        public const string CheckoutSheet = "Checkout";

        // Resolve the project from the standard build output folder
        public static readonly string ProjectDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
        public static readonly string TestDataPath = Path.Combine(ProjectDir, "TestData", "TestData.xlsx");

        // Reporting output
        public static readonly string ReportPath = Path.Combine(ProjectDir, "TestReport");
        public const string ReportFileName = "index.html";
        public static readonly string ScreenShotsPath = Path.Combine(ProjectDir, "TestReport", "ScreenShots");
    }
}
