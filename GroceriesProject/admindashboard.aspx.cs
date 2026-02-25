using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GroceriesProject
{
    public partial class admindashboard : Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadHighestTotalPaid();
                LoadBestSellerProduct();
                LoadTotalPurchases();
                LoadHighestCategory();
                LoadCategorySales();
            }
        }

        private void LoadHighestTotalPaid()
        {
            string query = "SELECT MAX(AmountRounded) AS HighestTotalPaid FROM Receipt";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        decimal highestTotalPaid = Convert.ToDecimal(result);
                        HighestTotalPaidLiteral.Text = $"RM {highestTotalPaid:F2}";
                    }
                    else
                    {
                        HighestTotalPaidLiteral.Text = "No sales found.";
                    }
                }
                catch (Exception ex)
                {
                    HighestTotalPaidLiteral.Text = "Error retrieving data.";
                    // Log error (ex)
                }
            }
        }

        private void LoadBestSellerProduct()
        {
            string query = @"
            SELECT TOP 1 Items.ItemTitle, SUM(SalesCart.Quantity) AS TotalQuantity
            FROM SalesCart
            JOIN Items ON SalesCart.ItemId = Items.ItemId
            WHERE SalesCart.Confirmed = 0
            GROUP BY Items.ItemTitle
            ORDER BY TotalQuantity DESC";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        string productName = reader["ItemTitle"].ToString();
                        int totalQuantity = Convert.ToInt32(reader["TotalQuantity"]);
                        BestSellerProductLiteral.Text = $"{productName} with the amount of {totalQuantity} purchases";
                    }
                    else
                    {
                        BestSellerProductLiteral.Text = "No products found.";
                    }
                }
                catch (Exception ex)
                {
                    BestSellerProductLiteral.Text = "Error retrieving data.";
                    // Log error (ex)
                }
            }
        }

        private void LoadTotalPurchases()
        {
            string query = "SELECT SUM(AmountRounded) AS TotalPurchases FROM Receipt";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        decimal totalPurchases = Convert.ToDecimal(result);
                        TotalPurchaseLiteral.Text = $"Total sales amount to: RM {totalPurchases:F2}";
                    }
                    else
                    {
                        TotalPurchaseLiteral.Text = "No sales found.";
                    }
                }
                catch (Exception ex)
                {
                    TotalPurchaseLiteral.Text = "Error retrieving data.";
                    // Log error (ex)
                }
            }
        }

        private void LoadHighestCategory()
        {
            string query = @"
            SELECT TOP 1 Categories.CatTitle, SUM(SalesCart.Quantity) AS TotalQuantity
            FROM SalesCart
            JOIN Items ON SalesCart.ItemId = Items.ItemId
            JOIN Categories ON Items.CatId = Categories.CatId
            WHERE SalesCart.Confirmed = 0
            GROUP BY Categories.CatTitle
            ORDER BY TotalQuantity DESC";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        string categoryName = reader["CatTitle"].ToString();
                        int totalQuantity = Convert.ToInt32(reader["TotalQuantity"]);
                        HighestCategoryLiteral.Text = $"{categoryName} with the amount of {totalQuantity} purchases";
                    }
                    else
                    {
                        HighestCategoryLiteral.Text = "No categories found.";
                    }
                }
                catch (Exception ex)
                {
                    HighestCategoryLiteral.Text = "Error retrieving data.";
                    // Log error (ex)
                }
            }
        }

        private void LoadCategorySales()
        {
            string query = @"
            SELECT Categories.CatTitle, SUM(SalesCart.Quantity) AS TotalQuantity
            FROM SalesCart
            JOIN Items ON SalesCart.ItemId = Items.ItemId
            JOIN Categories ON Items.CatId = Categories.CatId
            WHERE SalesCart.Confirmed = 0
            GROUP BY Categories.CatTitle";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                try
                {
                    connection.Open();
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        string[] categoryNames = dt.AsEnumerable().Select(row => row["CatTitle"].ToString()).ToArray();
                        int[] categorySales = dt.AsEnumerable().Select(row => Convert.ToInt32(row["TotalQuantity"])).ToArray();

                        CategoryNames.Value = string.Join(",", categoryNames);
                        CategorySales.Value = string.Join(",", categorySales);
                    }
                    else
                    {
                        CategoryNames.Value = "";
                        CategorySales.Value = "";
                    }
                }
                catch (Exception ex)
                {
                    CategoryNames.Value = "";
                    CategorySales.Value = "";
                    // Log error (ex)
                }
            }
        }
    }
}
