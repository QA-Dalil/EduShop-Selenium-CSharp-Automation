using EduShopTest.Data;
using Npgsql;

namespace EduShopTest.Helpers
{
    // Contains reusable database methods for validating application data
    // Retrieves expected product information directly from PostgreSQL
    internal class DatabaseHelper
    {
        // Retrieves the database connection string from an environment variable
        // Prevents database credentials from being stored in the source code
        private static string GetConnectionString()
        {
            string? connectionString = Environment.GetEnvironmentVariable(
                GlobalConstants.DatabaseConnectionVariable);

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Database connection string is not configured.");
            }

            return connectionString;
        }

        // Retrieves all active products belonging to the specified category
        // Returns database records for comparison with the Selenium results
        public static List<TestProduct> GetProductsByCategory(string categoryName)
        {
            var products = new List<TestProduct>();

            using var connection = new NpgsqlConnection(GetConnectionString());
            connection.Open();

            // Start a read-only transaction to protect the application data
            using var transaction = connection.BeginTransaction();

            using (var readOnlyCommand = new NpgsqlCommand(
                "SET TRANSACTION READ ONLY", connection, transaction))
            {
                readOnlyCommand.ExecuteNonQuery();
            }

            // Retrieve active products and their associated category information
            // Match the filtering rules used by the application
            string query = @"
                SELECT
                    p.""Id"",
                    p.""Name"",
                    c.""Name""
                FROM public.""Products"" AS p
                JOIN public.""Categories"" AS c
                    ON c.""Id"" = p.""CategoryId""
                WHERE p.""IsActive"" = TRUE
                    AND c.""Name"" = @categoryName
                ORDER BY p.""Name"" ASC";

            // Use a parameterized query instead of concatenating input into SQL
            using var command = new NpgsqlCommand(query, connection, transaction);

            command.Parameters.AddWithValue("categoryName", categoryName);

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    products.Add(new TestProduct
                    {
                        ProductId = reader.GetInt32(0),
                        ProductName = reader.GetString(1),
                        CategoryName = reader.GetString(2)
                    });
                }
            }

            // End the read-only transaction without changing database records
            transaction.Rollback();

            return products;
        }
    }
}
