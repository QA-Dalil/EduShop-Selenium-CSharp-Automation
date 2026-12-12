namespace EduShopTest.Data
{
    // Represents product information retrieved from the database
    // Used to compare database records with products displayed in the application
    internal class TestProduct
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = "";

        public string CategoryName { get; set; } = "";
    }
}
