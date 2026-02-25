<%@ Page Title="" Language="C#" MasterPageFile="~/SiteGroceries.Master" AutoEventWireup="true" CodeBehind="homepage.aspx.cs" Inherits="GroceriesProject.homepage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Style/Grocerystyle.css" rel="stylesheet" />
    <link href="Style/ProductPage.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div id="carousel" class="container-fluid">
        <div class="row">
            <div class="col-md-10 offset-md-1" >
                <!-- Carousel Section -->
                <div id="carouselExampleIndicators" class="carousel slide" data-ride="carousel">
                    <ol class="carousel-indicators">
                        <li data-target="#carouselExampleIndicators" data-slide-to="0" class="active"></li>
                        <li data-target="#carouselExampleIndicators" data-slide-to="1"></li>
                        <li data-target="#carouselExampleIndicators" data-slide-to="2"></li>
                    </ol>
                    <div class="carousel-inner">
                        <div class="carousel-item active">
                            <img class="d-block w-100" src="Images/shoppingbeg.jpg" alt="First slide">
                            <div class="carousel-caption d-none d-md-block">
                                <h5>Make Your Food with Spicy.</h5>
                                <a href="ProductItem.aspx" class="btn btn-primary">Shop Now</a>
                            </div>
                        </div>
                        <div class="carousel-item">
                            <img class="d-block w-100" src="Images/fruit.jpg" alt="Second slide">
                            <div class="carousel-caption d-none d-md-block">
                                <h5>Fresh Vegetables Available.</h5>
                                <a href="ProductItem.aspx" class="btn btn-primary">Shop Now</a>
                            </div>
                        </div>
                        <div class="carousel-item">
                            <img class="d-block w-100" src="Images/veggie.jpg" alt="Third slide">
                            <div class="carousel-caption d-none d-md-block">
                                <h5>Healthy and Organic.</h5>
                                <a href="ProductItem.aspx" class="btn btn-primary">Shop Now</a>
                            </div>
                        </div>
                    </div>
                    <a class="carousel-control-prev" href="#carouselExampleIndicators" role="button" data-slide="prev">
                        <span class="carousel-control-prev-icon" aria-hidden="true"></span>
                        <span class="sr-only">Previous</span>
                    </a>
                    <a class="carousel-control-next" href="#carouselExampleIndicators" role="button" data-slide="next">
                        <span class="carousel-control-next-icon" aria-hidden="true"></span>
                        <span class="sr-only">Next</span>
                    </a>
                </div>
            </div>
        </div>
    </div>

    <div class="categories-items-section">
        <h2 class="categories-items-title">Best Sellers</h2>
        <div class="categories-items-container row">
            <asp:Repeater ID="categories" runat="server">
                <ItemTemplate>
                    <div class="col-md-3 col-sm-6">
                        <div class="product-item">
                            <img src='<%# ResolveUrl("~/Images/" + Eval("ItemImage")) %>' alt='<%# Eval("ItemTitle") %>' class="img-fluid" />
                            <h3 class="product-name"><%# Eval("ItemTitle") %></h3>
                            <p class="product-price">RM <%# string.Format("{0:c2}", Eval("ItemPrice")) %></p>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
