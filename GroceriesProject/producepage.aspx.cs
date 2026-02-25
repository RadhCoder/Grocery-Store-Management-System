using System;
using System.Data.SqlClient;
using System.Web.UI;

namespace GroceriesProject
{
    public partial class producepage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindProductRepeater();
            }
        }

        private void BindProductRepeater()
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ItemId, ItemTitle, ItemPrice, ItemImage FROM Items";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    ProductRepeater.DataSource = reader;
                    ProductRepeater.DataBind();
                }
            }
        }
    }
}
