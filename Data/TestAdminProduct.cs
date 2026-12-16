namespace EduShopTest.Data
{
    // Stores product form inputs and the ID used for owned cleanup
    internal class TestAdminProduct
    {
        public int Id { get; set; }

        public string Name { get; set; } = $"Rahaf Selenium {Guid.NewGuid():N}";

        public string Description { get; set; } = GlobalConstants.NewProductDescription;

        public decimal Price { get; set; } = GlobalConstants.NewProductPrice;

        public int Stock { get; set; } = GlobalConstants.NewProductStock;

        public string Category { get; set; } = GlobalConstants.BooksCategory;
    }
}
