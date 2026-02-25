using System;
using System.Web.UI.WebControls;

namespace GroceriesProject
{
    public partial class edit_product : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void FormView1_ItemUpdated(object sender, FormViewUpdatedEventArgs e)
        {
            lblMessage.Text = "Product updated successfully.";
            Response.Redirect("admin-orders.aspx");
        }
    }
}
