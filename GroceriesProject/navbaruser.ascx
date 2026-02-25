<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="navbaruser.ascx.cs" Inherits="GroceriesProject.navbaruser" %>

<div class="banner text-center">
    <img src="Images/RFAH%20Grocery.png" />
</div>

<nav class="navbar navbar-expand-lg navbar-light bg-light justify-content-center">
    <button class="navbar-toggler" type="button" data-toggle="collapse" data-target="#navbarNav" aria-controls="navbarNav" aria-expanded="false" aria-label="Toggle navigation">
        <span class="navbar-toggler-icon"></span>
    </button>
    <div class="collapse navbar-collapse justify-content-center" id="navbarNav">
        <ul class="navbar-nav">
            <li class="nav-item" id="nav-home">
                <a class="nav-link" href="homepage.aspx">Home</a>
            </li>
            <li class="nav-item" id="nav-products">
                <a class="nav-link" href="ProductItem.aspx">Products</a>
            </li>
            <li class="nav-item" id="nav-logout">
                <a class="nav-link" href="logout.aspx">Logout</a>
            </li>
            <li class="nav-item" id="nav-welcome">
                <span class="navbar-text mr-3">
                <asp:Label ID="lblWelcome" runat="server" Text="Welcome, "></asp:Label>
                </span>
            </li>
        </ul>
        <ul class="navbar-nav">
            <li class="nav-item position-relative">
                <a class="nav-link" href="cart.aspx">
                    <i class="fa fa-shopping-cart"></i>
                    <span class="badge badge-danger"></span>
                </a>
            </li>
            <li class="nav-item position-relative">
                <a class="nav-link" href="wishlist.aspx">
                    <i class="fa fa-heart"></i>
                    <span class="badge badge-danger"></span>
                </a>
            </li>
        </ul>
    </div>
</nav>
