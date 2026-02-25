using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace GroceriesProject
{
    public partial class _default1 : System.Web.UI.Page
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
            string connectionString = ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;
            string query = "SELECT TOP 8 ItemTitle, ItemPrice, ItemImage FROM Items ORDER BY NEWID()";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    categories.DataSource = reader;
                    categories.DataBind();
                }
            }
        }
    }
}