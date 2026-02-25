using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace GroceriesProject
{
    public partial class admin_orders : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // No need to call BindGrid here since GridView is data-bound to SqlDataSource
            }
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditProduct")
            {
                int productId = Convert.ToInt32(e.CommandArgument);
                // Redirect to the EditProduct page with the selected product ID
                Response.Redirect($"EditProduct.aspx?ItemId={productId}");
            }
            else if (e.CommandName == "DeleteProduct")
            {
                int productId = Convert.ToInt32(e.CommandArgument);
                DeleteProduct(productId);
                GridView1.DataBind(); // Rebind the GridView to reflect the changes
            }
        }

        private void DeleteProduct(int productId)
        {
            string constr = ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Items WHERE ItemId = @ItemId"))
                {
                    cmd.Parameters.AddWithValue("@ItemId", productId);
                    cmd.Connection = con;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }

        protected string GetCategoryName(int categoryId)
        {
            string categoryName = "Unknown Category";
            string constr = ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT CatTitle FROM Categories WHERE CatId = @CatId"))
                {
                    cmd.Parameters.AddWithValue("@CatId", categoryId);
                    cmd.Connection = con;
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        categoryName = reader["CatTitle"].ToString();
                    }
                    reader.Close();
                }
            }
            return categoryName;
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int productId = Convert.ToInt32(btn.CommandArgument);
            Response.Redirect($"edit-product.aspx?ItemId={productId}");
        }
    }
}
