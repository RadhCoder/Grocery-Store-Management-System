using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Runtime.ExceptionServices;

namespace GroceriesProject
{
    public partial class SalesCart : System.Web.UI.Page
    {
        static double totalAmount;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GenerateSalesId();
                CalculateTotalAmount();
            }
        }
        void GenerateSalesId()
        {
            string hexTicks = DateTime.Now.Ticks.ToString("X");
            lblSalesId.Text = hexTicks.Substring(hexTicks.Length - 15, 9);
            lblDateTime.Text = DateTime.Now.ToString();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "UpdateTotal")
            {
                // Calculate total amount again when a row button is clicked
                CalculateTotalAmount();
            }
        }

        private void CalculateTotalAmount()
        {
            decimal totalAmount = 0;

            foreach (GridViewRow row in GridView1.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {

                    decimal itemPrice = decimal.Parse(row.Cells[3].Text);
                    int quantity = int.Parse(((TextBox)row.FindControl("txtQuantity")).Text);

                    totalAmount += itemPrice * quantity;
                }
            }

            lblTotalAmountCart.Text = "RM " + totalAmount.ToString("N2");
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {

            Session["TotalAmount"] = lblTotalAmountCart.Text; // Store total amount in session
            Response.Redirect("Receipt.aspx");
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            SalesRemoveNotConfirmed();
            ClearAll();
            GenerateSalesId();
            GridView1.PageIndex = 0;
            GridView1.DataBind();
        }

        protected void btnnew_Click(object sender, EventArgs e)
        {
            ClearAll();
            GenerateSalesId();
            GridView1.PageIndex = 0;
            GridView1.DataBind();
        }
        void SalesGetTotalAmount()
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString);


            SqlCommand cmd = new SqlCommand("spSalesGetTotalAmount", conn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@salesid", lblSalesId.Text);

            try
            {
                conn.Open();
                totalAmount = (double)cmd.ExecuteScalar();
                lblTotalAmountCart.Text = totalAmount.ToString("n2");
            }

            catch (SqlException ex)
            {
                lblMessage2.Text = ex.Message;
            }
            finally
            {
                conn.Close();
            }

        }
        void SalesConfirm()
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString);


            SqlCommand cmd = new SqlCommand("spSalesConfrim", conn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@salesid", lblSalesId.Text);

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                lblMessage2.Text = "Sales Confirmed!";
            }
            catch (SqlException ex)
            {
                lblMessage2.Text = ex.Message;
            }
            finally
            {
                conn.Close();
            }

        }
        void DisplayInvoice()
        {
            double serviceTax, amountAfterTax, amountRounded, rounding;
            serviceTax = totalAmount * 0.06;
            amountAfterTax = totalAmount + serviceTax;
            amountRounded = Math.Round((amountAfterTax) / 0.05) * 0.05;
            rounding = amountRounded - amountAfterTax;

            lblTotalAmount.Text = "Total Amount: " + totalAmount.ToString("n2");
            lblServiceTax.Text = "Service Tax (6%): " + serviceTax.ToString("n2");
            lblAmountAfterTax.Text = "Amount after Tax: " + amountAfterTax.ToString("n2");
            lblRounding.Text = "Rounding: " + rounding.ToString("n2");
            lblAmountRounded.Text = "Amount to Pay: " + amountRounded.ToString("n2");
        }

        void SalesRemoveNotConfirmed()
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString);


            SqlCommand cmd = new SqlCommand("spSalesRemoveNotConfirmed", conn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@salesid", lblSalesId.Text);

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException)
            {
                //lblMessage2.Text = ex.Message;
            }
            finally
            {
                conn.Close();
            }
        }

        void ClearAll()
        {

            lblTotalAmountCart.Text = "RM0.00";
        }

    }

}