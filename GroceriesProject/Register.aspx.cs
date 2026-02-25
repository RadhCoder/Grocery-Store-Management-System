using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Web.UI;

namespace GroceriesProject
{
    public partial class Register : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Any code to run when the page loads
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            // Retrieve user input
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Check if passwords match
            if (password != confirmPassword)
            {
                lblError.Text = "Passwords do not match.";
                return;
            }

            // Validate email format (basic validation)
            if (!IsValidEmail(email))
            {
                lblError.Text = "Invalid email format.";
                return;
            }

            // Hash the password
            string hashedPassword = HashPassword(password);

            // Insert into database
            string connectionString = ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO users (user_email, user_pass, user_type) VALUES (@Email, @Password, '0')";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", hashedPassword);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                    lblError.Text = "Registration successful!";
                }
                catch (Exception ex)
                {
                    // Log the exception
                    LogException(ex);
                    lblError.Text = "An error occurred during registration. Please try again later.";
                }
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                // Compute hash from the password bytes
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));

                // Convert byte array to a string representation
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2")); // "x2" formats byte to hexadecimal string
                }
                return sb.ToString();
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void LogException(Exception ex)
        {
            // Log the exception details for debugging purposes
            // You can log to a file, database, event viewer, etc.
            System.IO.File.AppendAllText(Server.MapPath("~/App_Data/ErrorLog.txt"),
                DateTime.Now.ToString() + " - " + ex.ToString() + Environment.NewLine);
        }
    }
}
