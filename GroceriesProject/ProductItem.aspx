<%@ Page Title="" Language="C#" MasterPageFile="~/SiteGroceries.Master" AutoEventWireup="true" CodeBehind="ProductItem.aspx.cs" Inherits="GroceriesProject.ProductItem" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css">
    <link href="Style/ProductPage.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
   <div class="container-fluid category-section">
        <h2 class="category-title">Categories</h2>
        <div class="category-container">
            <asp:Repeater ID="BestSellersRepeater" runat="server">
                <ItemTemplate>
                    <div class="category-item">
                        <div class="category-content">
                            <h3 class="category-name"><%# Eval("CatTitle") %></h3>
                            <p class="category-description"><%# Eval("CatDesc") %></p>
                            <asp:HyperLink ID="hlCategory" runat="server" NavigateUrl='<%# "produce.aspx?CategoryId=" + Eval("CatId") + "&CatTitle=" + HttpUtility.UrlEncode(Eval("CatTitle").ToString()) %>' Text="View Products" CssClass="btn btn-primary" />
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
