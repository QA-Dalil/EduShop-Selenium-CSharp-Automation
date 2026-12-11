using System;
using System.Collections.Generic;
using System.Text;

namespace EduShopTest.Data
{
    // Represents product search test data read from the Excel worksheet
    // Stores the search keyword and expected outcome for data-driven testing
    internal class TestSearch
    {
        // Identifies the current search test case
        public string TestCaseId { get; set; } = "";

        // Descriptive scenario name read from the Excel worksheet
        public string TestCaseName { get; set; } = "";

        // Keyword entered into the product search field
        public string Keyword { get; set; } = "";

        // Expected search outcome such as ResultsFound or NoResults
        public string ExpectedResult { get; set; } = "";
    }
}
