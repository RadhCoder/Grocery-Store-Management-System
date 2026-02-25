<%@ Page Title="" Language="C#" MasterPageFile="~/adminpage.Master" AutoEventWireup="true" CodeBehind="admindashboard.aspx.cs" Inherits="GroceriesProject.admindashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Sales Report</title>
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <h2>Sales Summary</h2>
        <p>Total Purchase:
            <asp:Literal ID="TotalPurchaseLiteral" runat="server" /></p>
        <p>Best Seller Product:
            <asp:Literal ID="BestSellerProductLiteral" runat="server" /></p>
        <p>Highest Total Paid:
            <asp:Literal ID="HighestTotalPaidLiteral" runat="server" /></p>
        <p>Highest Category:
            <asp:Literal ID="HighestCategoryLiteral" runat="server" /></p>
    </div>
    <div>
        <h2>Category Sales</h2>
        <canvas id="categorySalesChart" width="400" height="400"></canvas>
    </div>
    <asp:HiddenField ID="CategoryNames" runat="server" />
    <asp:HiddenField ID="CategorySales" runat="server" />
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            var categoryNames = document.getElementById('<%= CategoryNames.ClientID %>').value.split(',');
            var categorySales = document.getElementById('<%= CategorySales.ClientID %>').value.split(',').map(Number);

            var ctx = document.getElementById('categorySalesChart').getContext('2d');
            var categorySalesChart = new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: categoryNames,
                    datasets: [{
                        label: 'Sales by Category',
                        data: categorySales,
                        backgroundColor: ['#FF6384', '#36A2EB', '#FFCE56', '#4BC0C0', '#9966FF', '#FF9F40']
                    }]
                },
                options: {
                    scales: {
                        y: {
                            beginAtZero: true
                        }
                    }
                }
            });
        });
    </script>
</asp:Content>
