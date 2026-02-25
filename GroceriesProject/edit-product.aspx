<%@ Page Title="" Language="C#" MasterPageFile="~/adminpage.Master" AutoEventWireup="true" CodeBehind="edit-product.aspx.cs" Inherits="GroceriesProject.edit_product" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     <div class="container">
        <div class="row mb-4">
            <div class="col-md-12">
                <h2>Edit Product</h2>
                <asp:Label ID="lblMessage" runat="server" Text="" ForeColor="Green"></asp:Label>
                <asp:FormView ID="FormView1" runat="server" DefaultMode="Edit" DataSourceID="SqlDataSource1">
                    <EditItemTemplate>
                        <div class="form-group">
                            <asp:Label ID="lblItemId" runat="server" Text="Product ID:" AssociatedControlID="txtItemId"></asp:Label>
                            <asp:TextBox ID="txtItemId" runat="server" Text='<%# Bind("ItemId") %>' CssClass="form-control" ReadOnly="True"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <asp:Label ID="lblItemTitle" runat="server" Text="Product Name:" AssociatedControlID="txtItemTitle"></asp:Label>
                            <asp:TextBox ID="txtItemTitle" runat="server" Text='<%# Bind("ItemTitle") %>' CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <asp:Label ID="lblItemPrice" runat="server" Text="Product Price:" AssociatedControlID="txtItemPrice"></asp:Label>
                            <asp:TextBox ID="txtItemPrice" runat="server" Text='<%# Bind("ItemPrice") %>' CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <asp:Label ID="lblItemDesc" runat="server" Text="Product Description:" AssociatedControlID="txtItemDesc"></asp:Label>
                            <asp:TextBox ID="txtItemDesc" runat="server" Text='<%# Bind("ItemDesc") %>' CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <asp:Label ID="lblCatId" runat="server" Text="Product Category:" AssociatedControlID="ddlCatId"></asp:Label>
                            <asp:DropDownList ID="ddlCatId" runat="server" SelectedValue='<%# Bind("CatId") %>' CssClass="form-control" DataSourceID="SqlDataSource2" DataTextField="CatTitle" DataValueField="CatId">
                            </asp:DropDownList>
                        </div>
                        <div class="form-group">
                            <asp:Label ID="lblItemImage" runat="server" Text="Product Image:" AssociatedControlID="txtItemImage"></asp:Label>
                            <asp:TextBox ID="txtItemImage" runat="server" Text='<%# Bind("ItemImage") %>' CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <asp:Button ID="btnSave" runat="server" CommandName="Update" Text="Save" CssClass="btn btn-primary" />
                            <asp:Button ID="btnCancel" runat="server" CommandName="Cancel" Text="Cancel" CssClass="btn btn-secondary" />
                        </div>
                    </EditItemTemplate>
                </asp:FormView>
                <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:groceryShop %>" 
                                   SelectCommand="SELECT ItemId, ItemImage, ItemTitle, ItemPrice, ItemDesc, CatId FROM Items WHERE ItemId = @ItemId" 
                                   UpdateCommand="UPDATE Items SET ItemTitle=@ItemTitle, ItemPrice=@ItemPrice, ItemDesc=@ItemDesc, CatId=@CatId, ItemImage=@ItemImage WHERE ItemId=@ItemId">
                    <SelectParameters>
                        <asp:QueryStringParameter Name="ItemId" QueryStringField="ItemId" Type="Int32" />
                    </SelectParameters>
                    <UpdateParameters>
                        <asp:Parameter Name="ItemId" Type="Int32" />
                        <asp:Parameter Name="ItemTitle" Type="String" />
                        <asp:Parameter Name="ItemPrice" Type="Decimal" />
                        <asp:Parameter Name="ItemDesc" Type="String" />
                        <asp:Parameter Name="CatId" Type="Int32" />
                        <asp:Parameter Name="ItemImage" Type="String" />
                    </UpdateParameters>
                </asp:SqlDataSource>
                <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="<%$ ConnectionStrings:groceryShop %>" 
                                   SelectCommand="SELECT CatId, CatTitle FROM Categories">
                </asp:SqlDataSource>
            </div>
        </div>
    </div>
</asp:Content>
