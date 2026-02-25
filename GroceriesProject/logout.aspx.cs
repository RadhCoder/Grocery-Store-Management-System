using System;
using System.Web;
using System.Web.UI;

namespace GroceriesProject
{
    public partial class logout : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Clear the session
                Session.Clear();
                Session.Abandon();

                // Clear authentication cookies
                if (Request.Cookies["SessionId"] != null)
                {
                    Response.Cookies["SessionId"].Expires = DateTime.Now.AddDays(-1);
                }
                if (Request.Cookies["AuthCookie"] != null)
                {
                    Response.Cookies["AuthCookie"].Expires = DateTime.Now.AddDays(-1);
                }
            }
        }

        protected void btnBackToLogin_Click(object sender, EventArgs e)
        {
            // Redirect to the login page
            Response.Redirect("login.aspx");
        }
    }
}