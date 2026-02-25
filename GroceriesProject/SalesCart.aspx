<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SalesCart.aspx.cs" Inherits="GroceriesProject.SalesCart" MasterPageFile="~/default.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Sales Cart</title>
    <style type="text/css">
        button {
            background-color: #FF0000;
            color: #FFFFFF;
            border: thin outset #C0C0C0;
        }
        </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <link href="Style/SalesCart.css" rel="stylesheet" />

    <h2 class="font">Sales Cart</h2>
    <p class="leftColumn">
        Sales id:
        <asp:Label ID="lblSalesId" runat="server"></asp:Label>&nbsp; |
        Date and Time:
        <asp:Label ID="lblDateTime" runat="server"></asp:Label>
        <br />
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" DataKeyNames="SalesId" DataSourceID="SqlDataSource1" ForeColor="Black" GridLines="Vertical">
            <AlternatingRowStyle BackColor="#CCCCCC" />
            <Columns>
                <asp:BoundField DataField="SalesId" HeaderText="SalesId" SortExpression="SalesId" ReadOnly="True" />
                <asp:BoundField DataField="ItemImage" HeaderText="ItemImage" SortExpression="ItemImage" />
                <asp:BoundField DataField="ItemDesc" HeaderText="ItemDesc" SortExpression="ItemDesc" />
                <asp:BoundField DataField="ItemPrice" HeaderText="ItemPrice" SortExpression="ItemPrice" />
                <asp:BoundField DataField="Quantity" HeaderText="Quantity" SortExpression="Quantity" />
                <asp:CheckBoxField DataField="Confirmed" HeaderText="Confirmed" SortExpression="Confirmed" />
            </Columns>
            <FooterStyle BackColor="#CCCCCC" />
            <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
            <SortedAscendingCellStyle BackColor="#F1F1F1" />
            <SortedAscendingHeaderStyle BackColor="Gray" />
            <SortedDescendingCellStyle BackColor="#CAC9C9" />
            <SortedDescendingHeaderStyle BackColor="#383838" />
        </asp:GridView>

    </p>
    <p>
    <asp:Label ID="lblMessage2" runat="server"></asp:Label>
</p>
    <p>
        <asp:Label ID="lblTotalAmount" runat="server" ></asp:Label><br />
        <asp:Label ID="lblServiceTax" runat="server" ></asp:Label><br />
        <asp:Label ID="lblAmountAfterTax" runat="server" ></asp:Label><br />
        <asp:Label ID="lblRounding" runat="server" ></asp:Label><br />
        <asp:Label ID="lblAmountRounded" runat="server" ></asp:Label><br />

    </p>

    <p class="rightColumn">
        Total Amount:
        <asp:Label ID="lblTotalAmountCart" runat="server" Text="RM0.00"></asp:Label>
    </p>
    <p>
        <asp:Button ID="btnConfirm" runat="server" Text="Confirm Sales" OnClick="btnConfirm_Click" CssClass="button" />&nbsp;
        <asp:Button ID="btnCancel" runat="server" Text="Cancel Sales" OnClick="btnCancel_Click" CssClass="button2" />&nbsp;
        <asp:Button ID="btnnew" runat="server" Text="New Sales" OnClick="btnnew_Click" CssClass="button2"  />
    </p>
       <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:groceryShop %>" SelectCommand="SELECT * FROM [SalesCart]"></asp:SqlDataSource>
</asp:Content>
