using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GroceriesProject
{
    public partial class wishlist : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadWishlist();
            }
        }

        private void LoadWishlist()
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT W.WishlistId, I.ItemId, I.ItemTitle, I.ItemImage, I.ItemPrice FROM Wishlist W JOIN Items I ON W.ItemId = I.ItemId WHERE W.Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", 1); // Replace with actual user ID logic

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                WishlistRepeater.DataSource = reader;
                WishlistRepeater.DataBind();
                connection.Close();
            }
        }

        protected void btnRemoveFromWishlist_Click(object sender, EventArgs e)
        {
            Button btnRemove = (Button)sender;
            int wishlistId = int.Parse(btnRemove.CommandArgument);

            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["groceryShop"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand("spRemoveFromWishlist", connection);
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@WishlistId", wishlistId);

                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }

            LoadWishlist();
        }
    }
}
