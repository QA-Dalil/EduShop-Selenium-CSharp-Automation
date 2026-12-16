namespace EduShopTest.Data
{
    // Centralizes application URLs, Excel test data settings,
    // and report paths used throughout the automation project
    internal class GlobalConstants
    {
        // Application URLs used for navigation and URL assertions
        public static readonly string baseUrl = "http://localhost:4200";
        public static readonly string loginLink = "http://localhost:4200/login";
        public static readonly string homePageUrl = "http://localhost:4200/";
        public static readonly string registerLink = "http://localhost:4200/register";

        // Retrieves the project root directory by moving three levels
        // up from the application's build output directory
        public static readonly string ProjectDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));

        // Builds the Excel file path dynamically to avoid hard-coded absolute paths
        public static readonly string TestDataPath = Path.Combine(ProjectDir, "TestData", "TestData.xlsx");

        // Excel worksheet names used for data-driven testing
        public const string LoginSheet = "Login";
        public const string RegisterSheet = "Register";
        // Cart scenarios use a stable product identifier and runtime price and stock
        public static readonly string cartPageUrl = baseUrl + "/cart";
        public const int CartProductId = 10;
        public const string CartQuantitySheet = "CartQuantity";

        public const string SearchSheet = "Search";

        // Directory where the generated HTML report will be saved
        public static readonly string ReportPath = Path.Combine(ProjectDir, "TestReport");

        // Final HTML report filename respected by ReportManager
        public const string ReportFileName = "index.html";

        // Directory where screenshots will be saved when test cases fail
        public static readonly string ScreenShotsPath = Path.Combine(ProjectDir, "TestReport", "ScreenShots");
        // Category used for product category verification SEL-04
        public const string BooksCategory = "Books";

        // Environment variable containing the database connection string
        public const string DatabaseConnectionVariable = "EDUSHOP_TEST_DB_CONNECTION_STRING";

        // Wait timing and private configuration keys
        public const int WaitSeconds = 10;
        public const int PollMilliseconds = 500;

        public const string ProductPathPrefix = "/products/";
        public static string ProductPath(int id) => ProductPathPrefix + id;
        public static string ProductUrl(int id) => baseUrl + ProductPath(id);

        public static readonly string adminPageUrl = baseUrl + "/admin";
        public static readonly string apiBaseUrl = "http://localhost:5000";
        // Routes shared by page navigation and response observation
        public const string ProductApi = "/api/product";
        public const string CartApi = "/api/cart";
        public const string CartItemsApi = CartApi + "/items";
        public const string AdminEmailVariable = "EDUSHOP_ADMIN_EMAIL";
        public const string AdminPasswordVariable = "EDUSHOP_ADMIN_PASSWORD";
        public const decimal NewProductPrice = 39.99m;
        public const int NewProductStock = 20;
        public const string NewProductDescription = "Unique product created by Selenium automation";
    }
}
