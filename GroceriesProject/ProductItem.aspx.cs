using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace GroceriesProject
{
    public partial class ProductItem : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCategories();
            }
        }

        private void BindCategories()
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;
            string query = "SELECT CatId, CatTitle, CatDesc FROM Categories";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter(command))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        BestSellersRepeater.DataSource = dt;
                        BestSellersRepeater.DataBind();
                    }
                }
            }
        }
    }
}
