using System.Collections.Generic;
using System.Linq;
using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Web.UI;
using System.Configuration;
using System.Data;

namespace GroceriesProject
{
    public partial class Login : System.Web.UI.Page
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            string connectionString = ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT user_id, user_pass, user_type FROM users WHERE user_email = @Email";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email);
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        string storedPasswordHash = reader["user_pass"].ToString();
                        if (VerifyPassword(password, storedPasswordHash))
                        {
                            // Password is correct
                            //Set the user's email in the session
                            Session["user_email"] = email;
                            Session["user_id"] = reader["user_id"].ToString();
                            // Check the user_type and redirect accordingly
                            int userType = Convert.ToInt32(reader["user_type"]);
                            Session["user_type"] = userType;
                            if (userType == 0)
                            {
                                Response.Redirect("homepage.aspx"); // Change to your desired page
                            }
                            else if (userType == 1)
                            {
                                Response.Redirect("admindashboard.aspx"); // Change to your desired admin page
                            }
                        }
                        else
                        {
                            // Invalid password
                            ShowErrorMessage("Invalid email or password.");
                        }
                    }
                    else
                    {
                        // User not found
                        ShowErrorMessage("Invalid email or password.");
                    }
                }
            }
        }

        private bool VerifyPassword(string enteredPassword, string storedPasswordHash)
        {
            // Hash the entered password and compare it with the stored hash
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] enteredPasswordBytes = Encoding.UTF8.GetBytes(enteredPassword);
                byte[] enteredPasswordHashBytes = sha256.ComputeHash(enteredPasswordBytes);
                string enteredPasswordHash = BitConverter.ToString(enteredPasswordHashBytes).Replace("-", "").ToLower();

                return enteredPasswordHash == storedPasswordHash;
            }
        }

        private void ShowErrorMessage(string message)
        {
            // Display error message on the page
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('" + message + "');", true);
        }
    }
}