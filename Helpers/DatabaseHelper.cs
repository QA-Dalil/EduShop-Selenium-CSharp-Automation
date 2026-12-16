using EduShopTest.Data;
using Npgsql;

namespace EduShopTest.Helpers
{
    // Reads expected category products without modifying the application database
    internal class DatabaseHelper
    {
        private static string GetConnectionString()
        {
            string? connectionString = Environment.GetEnvironmentVariable(GlobalConstants.DatabaseConnectionVariable) ?? Environment.GetEnvironmentVariable(GlobalConstants.DatabaseConnectionVariable, EnvironmentVariableTarget.User);
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Database connection string is not configured.");
            }

            return connectionString;
        }

        public static List<TestProduct> GetProductsByCategory(string categoryName)
        {
            var products = new List<TestProduct>();
            using var connection = new NpgsqlConnection(GetConnectionString());
            connection.Open();
            // Use a read-only transaction to protect application records
            using var transaction = connection.BeginTransaction();
            using (var readOnlyCommand = new NpgsqlCommand("SET TRANSACTION READ ONLY", connection, transaction))
            {
                readOnlyCommand.ExecuteNonQuery();
            }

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
            // Keep the category value parameterized
            using var command = new NpgsqlCommand(query, connection, transaction);
            command.Parameters.AddWithValue("categoryName", categoryName);
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    products.Add(
                        new TestProduct { ProductId = reader.GetInt32(0), ProductName = reader.GetString(1), CategoryName = reader.GetString(2) }
                    );
                }
            }

            transaction.Rollback();
            return products;
        }
    }
}
