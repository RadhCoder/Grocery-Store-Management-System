<%@ Page Title="" Language="C#" MasterPageFile="~/SiteGroceries.Master" AutoEventWireup="true" CodeBehind="producepage.aspx.cs" Inherits="GroceriesProject.producepage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css">
    <link href="~/Style/itemPage.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="col-lg-9">
                <div class="row">
                    <asp:Repeater ID="ProductRepeater" runat="server">
                        <ItemTemplate>
                            <div class="col-lg-3 col-md-4 col-sm-6 mb-4">
                                <div class="product-container">
                                    <img src='<%# Eval("ItemImage").ToString().Replace("~/", "") %>' alt='<%# Eval("ItemTitle") %>' class="product-image img-fluid" />
                                    <h3 class="product-name"><%# Eval("ItemTitle") %></h3>
                                    <p class="product-price">RM <%# Eval("ItemPrice") %></p>
                                    <div class="quantity-controls d-flex justify-content-center align-items-center">
                                        <button type="button" class="btn btn-outline-decrement btn-sm">-</button>
                                        <input type="text" class="quantity-textbox mx-2 text-center" value="0" readonly style="width: 50px;" />
                                        <button type="button" class="btn btn-outline-increment btn-sm">+</button>
                                    </div>
                                    <asp:Button ID="btnAddToCart" runat="server" Text="Add to Cart" CommandArgument='<%# Eval("ItemId") %>' CssClass="btn btn-primary btn-sm add-to-cart-btn mt-2" />
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
    </div>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            document.querySelectorAll('.btn-outline-increment').forEach(function (button) {
                button.addEventListener('click', function () {
                    var quantityInput = this.parentElement.querySelector('.quantity-textbox');
                    quantityInput.value = parseInt(quantityInput.value) + 1;
                });
            });

            document.querySelectorAll('.btn-outline-decrement').forEach(function (button) {
                button.addEventListener('click', function () {
                    var quantityInput = this.parentElement.querySelector('.quantity-textbox');
                    if (parseInt(quantityInput.value) > 0) {
                        quantityInput.value = parseInt(quantityInput.value) - 1;
                    }
                });
            });
        });
</script>
</asp:Content>

