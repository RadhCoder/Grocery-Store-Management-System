using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace GroceriesProject
{
    public partial class cart : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblDateTime.Text = DateTime.Now.ToString("yyyy-MM-dd");
                lblTotalAmount.Text = "";
                lblServiceTax.Text = "";
                lblAmountAfterTax.Text = "";
                lblRounding.Text = "";
                lblAmountRounded.Text = "";
            }
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            decimal totalAmount = 0.0m;

            foreach (GridViewRow row in GridViewCart.Rows)
            {
                CheckBox chkSelect = row.FindControl("chkSelect") as CheckBox;

                if (chkSelect != null && chkSelect.Checked)
                {
                    int itemId;
                    int quantity;
                    decimal salesAmount;

                    bool isItemIdValid = int.TryParse(row.Cells[0].Text, out itemId);
                    bool isQuantityValid = int.TryParse(row.Cells[3].Text, out quantity);
                    bool isSalesAmountValid = decimal.TryParse(row.Cells[2].Text.Replace("RM", "").Trim(), out salesAmount);

                    if (isItemIdValid && isQuantityValid && isSalesAmountValid)
                    {
                        decimal itemTotal = quantity * salesAmount;
                        totalAmount += itemTotal;

                        // Update the Confirmed status in the database
                        UpdateConfirmedStatus(itemId, quantity);
                    }
                    else
                    {
                        lblMessage2.Text = "Error: Invalid data in the cart.";
                        return;
                    }
                }
            }

            UpdateTotalAmountLabel();

            decimal serviceTax = CalculateServiceTax(totalAmount);
            decimal totalAmountWithTax = totalAmount + serviceTax;
            decimal roundingAmount = Math.Ceiling(totalAmountWithTax) - totalAmountWithTax;
            decimal totalAmountRounded = totalAmountWithTax + roundingAmount;

            lblTotalAmount.Text = $"Total Amount: RM{totalAmount:F2}<br />";
            lblServiceTax.Text = $"Service Tax (6%): RM{serviceTax:F2}<br />";
            lblAmountAfterTax.Text = $"Total Amount with Tax: RM{totalAmountWithTax:F2}<br />";
            lblRounding.Text = $"Rounding Amount: RM{roundingAmount:F2}<br />";
            lblAmountRounded.Text = $"Total Amount After Rounding: RM{totalAmountRounded:F2}<br />";
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (Request.UrlReferrer != null)
            {
                Response.Redirect(Request.UrlReferrer.ToString());
            }
            else
            {
                Response.Redirect("Default.aspx");
            }
        }

        protected decimal CalculateTotalAmount()
        {
            decimal totalAmount = 0.0m;

            if (Session["user_id"] != null)
            {
                string userId = Session["user_id"].ToString();
                string connectionString = ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT SC.Quantity, I.ItemPrice
                                     FROM SalesCart SC
                                     INNER JOIN Items I ON SC.ItemId = I.ItemId
                                     WHERE SC.UserId = @UserId";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@UserId", userId);

                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();

                        while (reader.Read())
                        {
                            int quantity = Convert.ToInt32(reader["Quantity"]);
                            decimal itemPrice = Convert.ToDecimal(reader["ItemPrice"]);
                            totalAmount += quantity * itemPrice;
                        }

                        reader.Close();
                    }
                    catch (SqlException ex)
                    {
                        Console.WriteLine("SQL Exception: " + ex.Message);
                    }
                }
            }
            else
            {
                Response.Redirect("login.aspx");
            }

            return totalAmount;
        }

        protected decimal CalculateServiceTax(decimal totalAmount)
        {
            decimal serviceTaxRate = 0.06m;
            return totalAmount * serviceTaxRate;
        }

        protected void UpdateTotalAmountLabel()
        {
            decimal totalAmount = CalculateTotalAmount();
            decimal serviceTax = CalculateServiceTax(totalAmount);
            decimal totalAmountWithTax = totalAmount + serviceTax;
            decimal roundingAmount = Math.Ceiling(totalAmountWithTax) - totalAmountWithTax;
            decimal totalAmountRounded = totalAmountWithTax + roundingAmount;

            lblTotalAmount.Text = $"Total Amount: RM{totalAmount:F2}<br />";
            lblServiceTax.Text = $"Service Tax (6%): RM{serviceTax:F2}<br />";
            lblAmountAfterTax.Text = $"Total Amount with Tax: RM{totalAmountWithTax:F2}<br />";
            lblRounding.Text = $"Rounding Amount: RM{roundingAmount:F2}<br />";
            lblAmountRounded.Text = $"Total Amount After Rounding: RM{totalAmountRounded:F2}<br />";
        }

        protected void btnGetReceipt_Click(object sender, EventArgs e)
        {
            decimal totalAmount = CalculateTotalAmount();
            decimal serviceTax = CalculateServiceTax(totalAmount);
            decimal totalAmountWithTax = totalAmount + serviceTax;
            decimal roundingAmount = Math.Ceiling(totalAmountWithTax) - totalAmountWithTax;
            decimal totalAmountRounded = totalAmountWithTax + roundingAmount;

            InsertReceiptData(Session["user_id"].ToString(), totalAmount, serviceTax, totalAmountWithTax, roundingAmount, totalAmountRounded);

            Response.Redirect("Receipt1.aspx");
        }

        private void InsertReceiptData(string userId, decimal totalAmount, decimal serviceTax, decimal amountAfterTax, decimal rounding, decimal amountRounded)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Receipt (UserId, TotalAmount, ServiceTax, AmountAfterTax, Rounding, AmountRounded) VALUES (@UserId, @TotalAmount, @ServiceTax, @AmountAfterTax, @Rounding, @AmountRounded)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                    cmd.Parameters.AddWithValue("@ServiceTax", serviceTax);
                    cmd.Parameters.AddWithValue("@AmountAfterTax", amountAfterTax);
                    cmd.Parameters.AddWithValue("@Rounding", rounding);
                    cmd.Parameters.AddWithValue("@AmountRounded", amountRounded);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
        }

        private void UpdateConfirmedStatus(int itemId, int quantity)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE SalesCart SET Confirmed = 1 WHERE ItemId = @ItemId AND Quantity = @Quantity";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ItemId", itemId);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
        }
    }
}
