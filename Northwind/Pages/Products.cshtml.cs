using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Data.SqlClient;

/// <summary>
/// Page model for the Products Razor Page.
/// Retrieves and displays product data from the Northwind database.
/// </summary>
public class ProductsModel : PageModel
{
    /// <summary>
    /// List of products to be displayed on the page.
    /// Populated during the GET request handler.
    /// </summary>
    public List<Product> Products { get; set; }

    /// <summary>
    /// Handles GET requests by querying the database
    /// and populating the Products list.
    /// </summary>
    public void OnGet()
    {
        // Initialize an empty list to hold the query results
        Products = new List<Product>();

        // Connection string targeting a local SQL Server instance with the Northwind database
        string connectionString = "Server=localhost;Database=Northwind;User Id=sa;Password=P@ssw0rd;TrustServerCertificate=True;";

        // Open a connection to the database; disposed automatically via 'using'
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            // Query joins Products and Categories tables to retrieve
            // product name, category name, and unit price
            string sql = @"SELECT p.ProductName, c.CategoryName, p.UnitPrice
                           FROM Products p
                           JOIN Categories c ON p.CategoryID = c.CategoryID";

            // Create and execute the SQL command against the open connection
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                // Execute the query and iterate through the result set
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // Map each row to a Product object using ordinal column positions:
                        // 0 = ProductName, 1 = CategoryName, 2 = UnitPrice
                        Products.Add(new Product
                        {
                            ProductName = reader.GetString(0),
                            CategoryName = reader.GetString(1),
                            UnitPrice = reader.GetDecimal(2)
                        });
                    }
                }
            }
        }
    }
}

/// <summary>
/// Data model representing a single product
/// with its associated category and price.
/// </summary>
public class Product
{
    public string ProductName { get; set; }
    public string CategoryName { get; set; }
    public decimal UnitPrice { get; set; }
}