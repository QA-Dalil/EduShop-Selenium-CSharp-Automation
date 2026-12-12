namespace EduShopTest.Data
{
    // Stock+1 is resolved against the current product stock for every Excel case
    internal class TestCartQuantity
    {
        public string TestCaseId { get; set; } = "";
        public string Quantity { get; set; } = "";
        public string ExpectedResult { get; set; } = "";
        public string TestCaseName { get; set; } = "";
    }
}
