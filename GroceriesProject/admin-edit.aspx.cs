using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GroceriesProject
{
    public partial class admin_edit : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Load product details for editing when the page is first loaded
                LoadItemDetails();
            }
        }

        private void LoadItemDetails()
        {
            // Check if the item ID is provided in the query string
            if (Request.QueryString["ItemId"] != null)
            {
                // Retrieve the item ID from the query string
                int itemId = Convert.ToInt32(Request.QueryString["ItemId"]);

                // Fetch item details from the database and populate the form fields for editing

                // Example: Retrieve item details using a SQL query
                string query = "SELECT CatId, ItemTitle, ItemPrice, ItemDesc, ItemImage FROM Items WHERE ItemId = @ItemId";

                string constr = ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;
                using (SqlConnection con = new SqlConnection(constr))
                {
                    SqlCommand command = new SqlCommand(query, con);
                    command.Parameters.AddWithValue("@ItemId", itemId);

                    try
                    {
                        con.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            // Populate form fields with item details
                            txtName.Text = reader["ItemTitle"].ToString();
                            txtDescription.Text = reader["ItemDesc"].ToString();
                            txtPrice.Text = reader["ItemPrice"].ToString();
                            ddlCategory.SelectedValue = reader["CatId"].ToString();


                        }
                        else
                        {
                            lblMessage.Text = "Item not found!";
                        }
                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        lblMessage.Text = "Error loading item details: " + ex.Message;
                    }
                }
            }
            else
            {
                lblMessage.Text = "Item ID is missing!";
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            // Retrieve item ID from the query string
            int itemId = Convert.ToInt32(Request.QueryString["ItemId"]);

            // Collect updated item details from the form
            string name = txtName.Text;
            string description = txtDescription.Text;
            decimal price = Convert.ToDecimal(txtPrice.Text);
            int categoryId = Convert.ToInt32(ddlCategory.SelectedValue);
            string imageLink = null;

            if (fileUpload.HasFile)
            {
                // Save the new item image file
                string fileName = Path.GetFileName(fileUpload.FileName);
                string filePath = "~/Item_Images/" + fileName;
                fileUpload.SaveAs(Server.MapPath(filePath));
                imageLink = filePath; // This is the relative path to be saved in the database
            }

            // Update the item details in the database using a SQL query
            string constr = ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(constr))
            {
                // Construct the base SQL query
                string query = "UPDATE Items SET ItemTitle = @Name, ItemDesc = @Description, ItemPrice = @Price, CatId = @CategoryId";

                // Append the image link update only if a new image is uploaded
                if (imageLink != null)
                {
                    query += ", ItemImage = @ImageLink";
                }

                // Append the WHERE clause
                query += " WHERE ItemId = @ItemId";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@Description", description);
                command.Parameters.AddWithValue("@Price", price);
                command.Parameters.AddWithValue("@CategoryId", categoryId);
                command.Parameters.AddWithValue("@ItemId", itemId);

                // Add the image link parameter only if a new image is uploaded
                if (imageLink != null)
                {
                    command.Parameters.AddWithValue("@ImageLink", imageLink);
                }

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    lblMessage.Text = "Item details updated successfully!";
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error updating item details: " + ex.Message;
                }
            }
        }
    }
}