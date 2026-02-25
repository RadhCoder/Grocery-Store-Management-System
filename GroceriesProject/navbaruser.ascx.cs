using System;
using System.Web.UI;

namespace GroceriesProject
{
    public partial class navbaruser : UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //Retrieve the user's email from the session
                string userEmail = Session["user_email"] as string;

                if (!string.IsNullOrEmpty(userEmail))
                {
                    string username = ExtractNameFromEmail(userEmail);
                    lblWelcome.Text = "Welcome, " + username;
                }
                else
                {
                    lblWelcome.Text = "Welcome,User";
                }
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("~/default.aspx");
        }

        private string ExtractNameFromEmail(string email)
        {
            //Extract the part before the '@'
            string namePart = email.Split('@')[0];

            //capitalize the fist letter
            if (namePart.Length > 0)
            {
                return char.ToUpper(namePart[0]) + namePart.Substring(1);
            }

            return string.Empty; //retunr an empty string
        }
    }
}
