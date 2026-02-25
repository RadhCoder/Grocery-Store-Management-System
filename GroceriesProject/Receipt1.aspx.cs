using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GroceriesProject
{
    public partial class Receipt1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadReceiptData();
            }
        }

        private void LoadReceiptData()
        {
            if (Session["user_id"] != null)
            {
                string userId = Session["user_id"].ToString();
                string connectionString = ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT TOP 1 TotalAmount, ServiceTax, AmountAfterTax, Rounding, AmountRounded FROM Receipt WHERE UserId = @UserId ORDER BY ReceiptId DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);

                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lblTotalAmount.Text = $"RM{reader["TotalAmount"]:F2}";
                            lblServiceTax.Text = $"RM{reader["ServiceTax"]:F2}";
                            lblAmountAfterTax.Text = $"RM{reader["AmountAfterTax"]:F2}";
                            lblRounding.Text = $"RM{reader["Rounding"]:F2}";
                            lblAmountRounded.Text = $"RM{reader["AmountRounded"]:F2}";
                        }

                        reader.Close();
                        conn.Close();
                    }
                }
            } 
            else
            {
                Response.Redirect("login.aspx");
            }
        }
    }
}