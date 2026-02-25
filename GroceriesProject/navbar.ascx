<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="navbar.ascx.cs" Inherits="GroceriesProject.navbar" %>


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
            <li class="nav-item" id="nav-login">
                <a class="nav-link" href="Login.aspx">Login</a>
            </li>
            <li class="nav-item" id="nav-register">
                <a class="nav-link" href="Register.aspx">Sign Up</a>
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
