using System;
using System.Collections.Generic;
using System.Text;

namespace EduShopTest.Data
{
    // Represents customer test data used in login and registration scenarios
    // Stores input values and expected results for data-driven testing
    internal class TestUser
    {
        // Unique test case identifier used to identify each test data row
        public string TestCaseId { get; set; } = "";

        // Descriptive scenario name read from the Excel worksheet
        public string TestCaseName { get; set; } = "";

        // Customer credentials used for login and registration
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";

        // Expected outcome of the test case used for assertions
        public string ExpectedResult { get; set; } = "";

        // Additional customer information required for registration
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string ConfirmPassword { get; set; } = "";
    }
}
