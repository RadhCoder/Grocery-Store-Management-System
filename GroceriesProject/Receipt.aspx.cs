using System;
using System.Web.UI;

namespace GroceriesProject
{
    public partial class Receipt : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Retrieve the values from Session
                decimal totalAmount = GetSessionDecimal("TotalAmount");
                decimal serviceTax = GetSessionDecimal("ServiceTax");
                decimal amountAfterTax = GetSessionDecimal("AmountAfterTax");

                // Display the retrieved values or handle defaults if they are null
                lblTotalAmount.Text = "RM " + totalAmount.ToString("N2");
                lblServiceTax.Text = "RM " + serviceTax.ToString("N2");
                lblAmountAfterTax.Text = "RM " + amountAfterTax.ToString("N2");

                // Calculate rounding and amount to pay
                if (totalAmount != 0)
                {
                    decimal serviceTaxValue = totalAmount * 0.06m;
                    decimal amountAfterTaxValue = totalAmount + serviceTaxValue;
                    decimal amountRounded = Math.Round(amountAfterTaxValue / 0.05m) * 0.05m;
                    decimal rounding = amountRounded - amountAfterTaxValue;

                    lblRounding.Text = "RM " + rounding.ToString("N2");
                    lblAmountRounded.Text = "RM " + amountRounded.ToString("N2");
                }
                else
                {
                    lblRounding.Text = "RM 0.00";
                    lblAmountRounded.Text = "RM 0.00";
                }
            }
        }

        private decimal GetSessionDecimal(string key)
        {
            if (Session[key] != null && Session[key] is decimal)
            {
                return (decimal)Session[key];
            }
            else
            {
                return 0; // Default value if Session[key] is null or not of type decimal
            }
        }
    }
}
