namespace EduShopTest.Data
{
    // Represents product search test data read from the Excel worksheet
    // Stores the search keyword and expected outcome for data-driven testing
    internal class TestSearch
    {
        public string TestCaseId { get; set; } = "";

        public string TestCaseName { get; set; } = "";

        public string Keyword { get; set; } = "";

        public string ExpectedResult { get; set; } = "";
    }
}
