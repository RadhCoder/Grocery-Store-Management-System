<%@ Page Title="" Language="C#" MasterPageFile="~/adminpage.Master" AutoEventWireup="true" CodeBehind="admin-orders.aspx.cs" Inherits="GroceriesProject.admin_orders" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <div class="row mb-4">
            <div class="col-md-12 text-right">
                <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:groceryShop %>" 
                                   SelectCommand="SELECT ItemId, ItemImage, ItemTitle, ItemPrice, ItemDesc, CatId FROM Items" 
                                   DeleteCommand="DELETE FROM Items WHERE ItemId = @ItemId">
                    <DeleteParameters>
                        <asp:Parameter Name="ItemId" Type="Int32" />
                    </DeleteParameters>
                </asp:SqlDataSource>
                <a href="admin-edit.aspx" class="btn btn-primary">Add New Product</a>
            </div>
        </div>
        <div class="row">
            <asp:Label ID="lblMessage" runat="server" Text="" ForeColor="Green"></asp:Label>
            <div class="col-md-12">
                <asp:GridView ID="GridView1" runat="server" CssClass="grid-view" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="ItemId" DataSourceID="SqlDataSource1" OnRowCommand="GridView1_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="ItemId" HeaderText="Product ID" InsertVisible="False" ReadOnly="True" SortExpression="ItemId" />
                        <asp:TemplateField HeaderText="Product Image">
                            <ItemTemplate>
                                <asp:Image ID="imgProduct" runat="server" ImageUrl='<%# "Images/" + Eval("ItemImage").ToString() %>' AlternateText="Product Image" Width="50px" Height="50px" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="ItemTitle" HeaderText="Product Name" SortExpression="ItemTitle" />
                        <asp:TemplateField HeaderText="Product Price" SortExpression="ItemPrice">
                            <ItemTemplate>
                                <asp:Label ID="lblPrice" runat="server" Text='<%# String.Format("RM {0:F2}", Eval("ItemPrice")) %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Product Description" SortExpression="ItemDesc">
                            <ItemTemplate>
                                <asp:Label ID="lblDesc" runat="server" Text='<%# Eval("ItemDesc") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Product Category" SortExpression="CatId">
                            <ItemTemplate>
                                <asp:Label ID="lblCategory" runat="server" Text='<%# GetCategoryName(Convert.ToInt32(Eval("CatId"))) %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:Button ID="btnEdit" runat="server" Text="Edit" CommandName="EditProduct" CommandArgument='<%# Eval("ItemId") %>' OnClick="btnEdit_Click" />
                                <asp:Button ID="btnDelete" runat="server" Text="Delete" CommandName="DeleteProduct" CommandArgument='<%# Eval("ItemId") %>' OnClientClick="return confirm('Are you sure you want to delete this item?');" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

</asp:Content>
