<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Receipt.aspx.cs" Inherits="GroceriesProject.Receipt" MasterPageFile="~/default.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Receipt</title>
    <style type="text/css">
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <link href="Style/Receipt.css" rel="stylesheet" />
    <br />
    <body>
         <h1 class="header">Thank You for Shopping with Us!</h1>
            <p class="font">Total Amount: <asp:Label ID="lblTotalAmount" runat="server" Text="RM0.00"></asp:Label></p>
            <p class="font">Service Tax (6%): <asp:Label ID="lblServiceTax" runat="server" Text="RM0.00"></asp:Label></p>
            <p class="font">Amount After Tax: <asp:Label ID="lblAmountAfterTax" runat="server" Text="RM0.00"></asp:Label></p>
            <p class="font">Rounding: <asp:Label ID="lblRounding" runat="server" Text="RM0.00"></asp:Label></p>
            <p class="font">Amount to Pay: <asp:Label ID="lblAmountRounded" runat="server" Text="RM0.00"></asp:Label></p>
    </body>
</asp:Content>
