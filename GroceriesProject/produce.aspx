<%@ Page Title="" Language="C#" MasterPageFile="~/SiteGroceries.Master" AutoEventWireup="true" CodeBehind="produce.aspx.cs" Inherits="GroceriesProject.produce" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css">
    <link href="Style/itemPage.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     <div class="container-fluid">
        <h2 class="category-title text-center" runat="server" id="categoryTitleLabel"></h2>
        <div class="back-buttons">
            <a href="ProductItem.aspx" class="btn-back">
                <i class="fas fa-arrow-left"></i>
            </a>
        </div>
        <div class="row justify-content-center">
            <asp:Repeater ID="ProductRepeater" runat="server" DataSourceID="SqlDataSourceProducts" OnItemCommand="ProductRepeater_ItemCommand">
                <ItemTemplate>
                    <div class="col-lg-2 col-md-3 col-sm-4 col-6 mb-5">
                        <div class="product-container">
                            <div class="card-body">
                                <asp:LinkButton ID="btnWishlist" runat="server" CssClass="btn btn-link wishlist-btn" CommandArgument='<%# Eval("ItemId") %>' OnClick="btnWishlist_Click">
                                    <i class="far fa-heart wishlist-icon"></i>
                                </asp:LinkButton>
                                <img src='<%# "Images/" + Eval("ItemImage").ToString() %>' alt='<%# Eval("ItemTitle") %>' class="product-image img-fluid" />
                                <h3 class="product-name"><%# Eval("ItemTitle") %></h3>
                                <p class="product-price"><%# string.Format("{0:c2}", Eval("ItemPrice")) %></p>
                                <div class="quantity-controls d-flex justify-content-center align-items-center">
                                    <asp:Button ID="btnDecrement" runat="server" CssClass="btn btn-outline-decrement btn-sm" Text="-" OnClick="btnDecrement_Click" />
                                    <asp:TextBox ID="txtQuantity" runat="server" CssClass="quantity-textbox mx-2 text-center" TextMode="Number" Width="50px" Text="1"/>
                                    <asp:Button ID="btnIncrement" runat="server" CssClass="btn btn-outline-increment btn-sm" Text="+" OnClick="btnIncrement_Click" />
                                </div>
                                <asp:Button ID="btnAddToCart" runat="server" Text="Add to Cart" CommandArgument='<%# Eval("ItemId") %>' CommandName="AddToCart" CssClass="btn btn-primary btn-sm add-to-cart-btn mt-2" />
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            <asp:SqlDataSource ID="SqlDataSourceProducts" runat="server" ConnectionString="<%$ ConnectionStrings:groceryShop %>" SelectCommand="SELECT * FROM [Items] WHERE ([CatId] = @CatId)">
                <SelectParameters>
                    <asp:QueryStringParameter Name="CatId" QueryStringField="CategoryId" Type="Int32" />
                </SelectParameters>
            </asp:SqlDataSource>
        </div>
        <a href="#top" class="btn-back-to-top">
            <i class="fas fa-arrow-up"></i>
        </a>
    </div>
</asp:Content>
