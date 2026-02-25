using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GroceriesProject
{
    public partial class admin_users : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected string GetUserType(object userType)
        {
            return userType.ToString() == "0" ? "Customer" : "Admin";
        }
    }
}