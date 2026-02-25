using System;
using System.IO;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GroceriesProject
{
    public partial class admin_products : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                int rowIndex = ((GridViewRow)((Control)e.CommandSource).NamingContainer).RowIndex;

                // Check if the rowIndex is valid
                if (rowIndex >= 0 && rowIndex < GridView1.Rows.Count)
                {
                    // Retrieve the itemId from the DataKeys collection
                    if (GridView1.DataKeys[rowIndex] != null)
                    {
                        string itemIdString = Convert.ToString(GridView1.DataKeys[rowIndex].Value);

                        // Attempt to convert the itemIdString to an integer
                        int itemId;
                        if (int.TryParse(itemIdString, out itemId))
                        {
                            // Call the DeleteItem method with the itemId
                            DeleteItem(itemId);
                        }
                        else
                        {
                            // Handle the case where conversion fails
                            lblMessage.Text = "Invalid itemId.";
                            lblMessage.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                    else
                    {
                        // Handle the case where DataKeys is null
                        lblMessage.Text = "DataKeys collection is null.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
                else
                {
                    // Handle the case where rowIndex is out of range
                    lblMessage.Text = "Invalid rowIndex.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
        }

        public string GetCategoryName(int categoryId)
        {
            switch (categoryId)
            {
                case 1:
                    return "Produce";
                case 2:
                    return "Meat & Seafood";
                case 3:
                    return "Dairy Seafood";
                case 4:
                    return "Frozen Foods";
                case 5:
                    return "Condiment & Sauces";
                case 6:
                    return "Snacks";
                case 7:
                    return "Bakery";
                case 8:
                    return "Cereal & Breakfast Food";
                case 9:
                    return "Beverages";
                case 10:
                    return "Household Supplies";
                case 11:
                    return "Personal Care";
                case 12:
                    return "Baby Products";
                case 13:
                    return "Pet Supplies";
                default:
                    return "Unknown";
            }
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            Button btnEdit = (Button)sender;
            string itemId = btnEdit.CommandArgument;

            Response.Redirect($"admin-edit.aspx?ItemId={itemId}");
        }

        private void DeleteItem(int itemId)
        {
            // Connection string to your database
            string constr = ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;

            // SQL query to retrieve the image path
            string queryImagePath = "SELECT ItemImage FROM Items WHERE ItemId = @ItemId";

            // SQL query to delete the item from the database
            string queryDeleteItem = "DELETE FROM Items WHERE ItemId = @ItemId";

            // Image path variable to store the retrieved image path
            string imagePath = "";

            // Create a SqlConnection and a SqlCommand for retrieving image path
            using (SqlConnection connection = new SqlConnection(constr))
            using (SqlCommand command = new SqlCommand(queryImagePath, connection))
            {
                // Add parameter to the SqlCommand
                command.Parameters.AddWithValue("@ItemId", itemId);

                try
                {
                    // Open the connection
                    connection.Open();

                    // Execute the command to retrieve the image path
                    imagePath = (string)command.ExecuteScalar();
                }
                catch (Exception ex)
                {
                    // Handle any exceptions
                    lblMessage.Text = "Error retrieving item image path: " + ex.Message;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    return; // Exit the method if an error occurs
                }
            }

            // Check if the image path is not null or empty
            if (!string.IsNullOrEmpty(imagePath))
            {
                // Physical path of the image file on the server
                string physicalPath = Server.MapPath(imagePath);

                try
                {
                    // Check if the image file exists
                    if (File.Exists(physicalPath))
                    {
                        // Delete the associated image file
                        File.Delete(physicalPath);
                    }
                    else
                    {
                        // Image file does not exist
                        lblMessage.Text = "Image file does not exist.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
                catch (Exception ex)
                {
                    // Handle any exceptions
                    lblMessage.Text = "Error deleting item image: " + ex.Message;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }

            // Create a SqlConnection and a SqlCommand for deleting the item
            using (SqlConnection connection = new SqlConnection(constr))
            using (SqlCommand command = new SqlCommand(queryDeleteItem, connection))
            {
                // Add parameter to the SqlCommand
                command.Parameters.AddWithValue("@ItemId", itemId);

                try
                {
                    // Open the connection
                    connection.Open();

                    // Execute the command to delete the item from the database
                    int rowsAffected = command.ExecuteNonQuery();

                    // Check if the delete operation was successful
                    if (rowsAffected > 0)
                    {
                        // Item deleted successfully
                        lblMessage.Text = "Item deleted successfully.";
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                    }
                    else
                    {
                        // No rows affected, item may not exist or already deleted
                        lblMessage.Text = "Item not found or already deleted.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
                catch (Exception ex)
                {
                    // Handle any exceptions
                    lblMessage.Text = "Error deleting item: " + ex.Message;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
        }
    }
}