<%@ Page Title="Wishlist" Language="C#" MasterPageFile="~/SiteGroceries.Master" AutoEventWireup="true" CodeBehind="wishlist.aspx.cs" Inherits="GroceriesProject.wishlist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css">
    <link href="Style/itemPage.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="full-width-title">
        <h2 class="category-title text-center" runat="server" id="categoryTitleLabel">Wishlist</h2>
    </div>
    <div class="container">
        <div class="row justify-content-center">
            <asp:Repeater ID="WishlistRepeater" runat="server">
                <ItemTemplate>
                    <div class="col-lg-2 col-md-3 col-sm-4 col-6 mb-5">
                        <div class="product-container">
                            <div class="card-body">
                                <img src='<%# "Images/" + Eval("ItemImage").ToString() %>' alt='<%# Eval("ItemTitle") %>' class="product-image img-fluid" />
                                <h3 class="product-name"><%# Eval("ItemTitle") %></h3>
                                <p class="product-price"><%# string.Format("{0:c2}", Eval("ItemPrice")) %></p>
                                <asp:Button ID="btnRemoveFromWishlist" runat="server" Text="Remove from Wishlist" CommandArgument='<%# Eval("WishlistId") %>' CssClass="btn btn-danger btn-sm remove-from-wishlist-btn mt-2" OnClick="btnRemoveFromWishlist_Click" />
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
