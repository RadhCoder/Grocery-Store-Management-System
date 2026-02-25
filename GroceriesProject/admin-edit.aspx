<%@ Page Title="" Language="C#" MasterPageFile="~/adminpage.Master" AutoEventWireup="true" CodeBehind="admin-edit.aspx.cs" Inherits="GroceriesProject.admin_edit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
    <asp:Label ID="lblMessage" runat="server" Text="" ForeColor="Red"></asp:Label>
    <div class="form-group">
        <label for="txtName">Item Title:</label>
        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" required="true"></asp:TextBox>
    </div>
    <div class="form-group">
        <label for="txtDescription">Item Description:</label>
        <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="5" CssClass="form-control" required="true"></asp:TextBox>
    </div>
    <div class="form-group">
        <label for="txtPrice"> Item Price:</label>
        <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" required="true"></asp:TextBox>
    </div>
    <div class="form-group">
        <label for="ddlCategory">Item Category:</label>
        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control" required="true">
            <asp:ListItem Text="Produce" Value="1" />
            <asp:ListItem Text="Meat & Seafood" Value="2" />
            <asp:ListItem Text="Dairy Seafoode" Value="3" />
            <asp:ListItem Text="Frozen Foods" Value="4" />
            <asp:ListItem Text="Condiment & Sauces" Value="5" />
            <asp:ListItem Text="Snacks" Value="6" />
            <asp:ListItem Text="Bakery" Value="7" />
            <asp:ListItem Text="Cereal & Breakfast Food" Value="8" />
            <asp:ListItem Text="Beverages" Value="9" />
            <asp:ListItem Text="Household Supplies" Value="10" />
            <asp:ListItem Text="Personal Care" Value="11" />
            <asp:ListItem Text="Baby Products" Value="12" />
            <asp:ListItem Text="Pet Supplies" Value="13" />
        </asp:DropDownList>
    </div>
    <div class="form-group">
        <label for="fileUpload">Item Image:</label>
        <asp:FileUpload ID="fileUpload" runat="server" CssClass="form-control-file" required="true" />
    </div>
    <asp:Button ID="btnSave" runat="server" Text="Save Changes" CssClass="btn btn-primary" OnClick="btnSave_Click" />
</div>
</asp:Content>
