using System;
using System.Web.UI.WebControls;

namespace GroceriesProject
{
    public partial class adminpage : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            SetActiveLink();
        }

        private void SetActiveLink()
        {
            string currentPage = Request.Url.Segments[Request.Url.Segments.Length - 1].ToLower();

            if (dashboardLink.NavigateUrl.ToLower().EndsWith(currentPage))
            {
                dashboardLink.CssClass += " active";
            }
            else if (productsLink.NavigateUrl.ToLower().EndsWith(currentPage))
            {
                productsLink.CssClass += " active";
            }
            else if (ordersLink.NavigateUrl.ToLower().EndsWith(currentPage))
            {
                ordersLink.CssClass += " active";
            }
            else if (usersLink.NavigateUrl.ToLower().EndsWith(currentPage))
            {
                usersLink.CssClass += " active";
            }
        }
    }
}
