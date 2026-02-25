<%@ Page Title="" Language="C#" MasterPageFile="~/SiteGroceries.Master" AutoEventWireup="true" CodeBehind="Receipt1.aspx.cs" Inherits="GroceriesProject.Receipt1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Receipt</title>
    <style type="text/css"> </style>
    <link href="Style/Receipt.css" rel="stylesheet" / >
    <link href="Style/Grocerystyle.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <br />
    <body>
       <h1 class="header">Thank You for Shopping with Us!</h1>
        <p class="font">Total Amount:
            <asp:Label ID="lblTotalAmount" runat="server" Text="RM0.00"></asp:Label></p>
        <p class="font">Service Tax (6%):
            <asp:Label ID="lblServiceTax" runat="server" Text="RM0.00"></asp:Label></p>
        <p class="font">Amount After Tax:
            <asp:Label ID="lblAmountAfterTax" runat="server" Text="RM0.00"></asp:Label></p>
        <p class="font">Rounding:
            <asp:Label ID="lblRounding" runat="server" Text="RM0.00"></asp:Label></p>
        <p class="font">Amount to Pay:
            <asp:Label ID="lblAmountRounded" runat="server" Text="RM0.00"></asp:Label></p>
    </body>
</asp:Content>
