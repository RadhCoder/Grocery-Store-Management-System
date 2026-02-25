using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace GroceriesProject
{
    public partial class produce : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string categoryIdQueryString = Request.QueryString["CategoryId"];
                string categoryTitle = Request.QueryString["CatTitle"];

                if (!string.IsNullOrEmpty(categoryIdQueryString) && !string.IsNullOrEmpty(categoryTitle))
                {
                    int categoryId = int.Parse(categoryIdQueryString);
                    categoryTitleLabel.InnerText = categoryTitle;

                    SqlDataSourceProducts.SelectParameters["CatId"].DefaultValue = categoryId.ToString();
                }
                else
                {
                    Response.Redirect("~/ProductItem.aspx");
                }

                UpdateWishlistCount();
            }
        }

        protected void btnIncrement_Click(object sender, EventArgs e)
        {
            Button btnIncrement = (Button)sender;
            TextBox txtQuantity = (TextBox)btnIncrement.Parent.FindControl("txtQuantity");
            int currentValue = int.Parse(txtQuantity.Text);
            txtQuantity.Text = (currentValue + 1).ToString();
        }

        protected void btnDecrement_Click(object sender, EventArgs e)
        {
            Button btnDecrement = (Button)sender;
            TextBox txtQuantity = (TextBox)btnDecrement.Parent.FindControl("txtQuantity");
            int currentValue = int.Parse(txtQuantity.Text);
            if (currentValue > 0)
            {
                txtQuantity.Text = (currentValue - 1).ToString();
            }
        }

        protected void btnWishlist_Click(object sender, EventArgs e)
        {
            LinkButton btnWishlist = (LinkButton)sender;
            int itemId = int.Parse(btnWishlist.CommandArgument);
            int userId = GetUserSessionId();

            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand("spAddToWishlist", connection);
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Id", userId);
                    command.Parameters.AddWithValue("@ItemId", itemId);

                    connection.Open();
                    command.ExecuteNonQuery();
                }

                btnWishlist.CssClass = "btn btn-link wishlist-btn wishlisted";

                foreach (Control control in btnWishlist.Controls)
                {
                    if (control is HtmlGenericControl htmlControl && htmlControl.TagName.ToLower() == "i")
                    {
                        htmlControl.Attributes["class"] = "fas fa-heart wishlist-icon wishlisted";
                        break;
                    }
                }

                UpdateWishlistCount();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("SQL Error: " + ex.Message);
            }
        }



        protected void ProductRepeater_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "AddToCart")
            {
                if (Session["user_id"] == null || Session["user_id"].ToString() == "0" || Session["user_type"] == null)
                {
                    Response.Redirect("login.aspx");
                    return;
                }

                int custId = Convert.ToInt32(Session["user_id"]);

                int productId = Convert.ToInt32(e.CommandArgument);

                TextBox quantityTextBox = (TextBox)e.Item.FindControl("txtQuantity");

                if (quantityTextBox != null)
                {
                    if (int.TryParse(quantityTextBox.Text, out int quantity))
                    {
                        System.Diagnostics.Debug.WriteLine("Quantity: " + quantity);

                        SaveToCart(custId, productId, quantity);
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("Invalid quantity: " + quantityTextBox.Text);
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("quantityTextBox not found");
                }
            }
        }

        private void SaveToCart(int custId, int productId, int quantity)
        {
            bool confirmed = false;
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO SalesCart (ItemId, UserId, Quantity, Confirmed, SalesDate) " +
                               "VALUES (@itemId, @userId, @quantity, @confirmation, @sale_time)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@userId", SqlDbType.Int).Value = custId;
                    cmd.Parameters.Add("@itemId", SqlDbType.Int).Value = productId;
                    cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
                    cmd.Parameters.Add("@sale_time", SqlDbType.DateTime).Value = DateTime.Now;
                    cmd.Parameters.Add("@confirmation", SqlDbType.Bit).Value = confirmed;

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    System.Diagnostics.Debug.WriteLine($"Rows affected: {rowsAffected}");
                    System.Diagnostics.Debug.WriteLine($"Inserted ItemId: {productId}, UserId: {custId}, Quantity: {quantity}, SalesDate: {DateTime.Now}, Confirmed: {confirmed}");
                }
            }
        }



        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            try
            {
                Button btnAddToCart = (Button)sender;
                int itemId = int.Parse(btnAddToCart.CommandArgument);

                // Locate the RepeaterItem
                RepeaterItem repeaterItem = (RepeaterItem)btnAddToCart.NamingContainer;
                // Retrieve quantity from TextBox inside the RepeaterItem
                TextBox txtQuantity = (TextBox)repeaterItem.FindControl("txtQuantity");
                int quantity = int.Parse(txtQuantity.Text);

                // Generate salesId if not available in session
                string salesId = Session["salesId"]?.ToString() ?? GenerateSalesId();
                int userId = GetUserSessionId();

                bool confirmed = false;

                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO SalesCart (ItemId, UserId, Quantity, Confirmed, SalesDate) " +
                                   "VALUES (@itemId, @userId, @quantity, @confirmation, @sale_time)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@userId", SqlDbType.Int).Value = userId;
                        cmd.Parameters.Add("@itemId", SqlDbType.Int).Value = itemId;
                        cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
                        cmd.Parameters.Add("@sale_time", SqlDbType.DateTime).Value = DateTime.Now;
                        cmd.Parameters.Add("@confirmation", SqlDbType.Bit).Value = confirmed;

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        System.Diagnostics.Debug.WriteLine($"Rows affected: {rowsAffected}");
                        System.Diagnostics.Debug.WriteLine($"Inserted ItemId: {itemId}, UserId: {userId}, Quantity: {quantity}, SalesDate: {DateTime.Now}, Confirmed: {confirmed}");
                    }
                }

                Response.Redirect("Cart.aspx");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error: " + ex.Message);
            }
        }

        private string GenerateSalesId()
        {
            return Guid.NewGuid().ToString();
        }

        private string GetItemImage(int itemId) { return "dummyImage.jpg"; }
        private string GetItemDesc(int itemId) { return "dummy description"; }
        private double GetItemPrice(int itemId) { return 10.0; }

        private int GetUserSessionId()
        {
            int userId = 0;

            if (Session["user_id"] != null && !string.IsNullOrEmpty(Session["user_id"].ToString()))
            {
                userId = Convert.ToInt32(Session["user_id"]);
            }
            else
            {
                Response.Redirect("~/Login.aspx");
            }

            return userId;
        }

        private void UpdateWishlistCount()
        {
            int userId = GetUserSessionId();
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;
            int wishlistCount = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM Wishlist WHERE UserId = @UserId", connection);
                    command.Parameters.AddWithValue("@UserId", userId);

                    connection.Open();
                    wishlistCount = (int)command.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("SQL Error: " + ex.Message);
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "updateWishlistCount", $"document.getElementById('wishlist-count').innerText = '{wishlistCount}';", true);
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("ProductItem.aspx");
        }

        protected void btnBackToTop_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "scrollToTop", "window.scrollTo(0, 0);", true);
        }
    }
}