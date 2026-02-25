<%@ Page Title="" Language="C#" MasterPageFile="~/SiteGroceries.Master" AutoEventWireup="true" CodeBehind="cart.aspx.cs" Inherits="GroceriesProject.cart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Style/Cart.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <br />
        <h2 class="header">Sales Cart</h2>
        <p class="font">
         Sales id:
        <asp:Label ID="lblSalesId" runat="server"></asp:Label>&nbsp; |
         Date and Time:
        <asp:Label ID="lblDateTime" runat="server"></asp:Label>
        </p>
        <p>
        <asp:GridView ID="GridViewCart" runat="server" AutoGenerateColumns="False" DataKeyNames="SalesId" DataSourceID="SqlDataSourceCart"
            BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" ForeColor="Black" GridLines="Vertical">
            <AlternatingRowStyle BackColor="#CCCCCC" />
            <Columns>
                <asp:BoundField DataField="SalesId" HeaderText="SalesId" InsertVisible="False" ReadOnly="True" SortExpression="SalesId" />
                <asp:BoundField DataField="ItemTitle" HeaderText="ItemTitle" SortExpression="ItemTitle" />
                <asp:BoundField DataField="ItemPrice" HeaderText="ItemPrice" DataFormatString="RM{0:N2}" SortExpression="ItemPrice" />
                <asp:BoundField DataField="Quantity" HeaderText="Quantity" SortExpression="Quantity" />
                <asp:BoundField DataField="SalesDate" HeaderText="SalesDate" SortExpression="SalesDate" />
                <asp:TemplateField HeaderText="Select">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkSelect" runat="server" CssClass="chkSelectClass" onchange="calculateTotalAmount()" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <FooterStyle BackColor="#CCCCCC" />
            <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
            <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
            <SortedAscendingCellStyle BackColor="#F1F1F1" />
            <SortedAscendingHeaderStyle BackColor="#808080" />
            <SortedDescendingCellStyle BackColor="#CAC9C9" />
            <SortedDescendingHeaderStyle BackColor="#383838" />
        </asp:GridView>


        <!-- <br /><span class="font">Total Amount</span>:
        <asp:Label ID="lblTotalAmountCart" runat="server" Text="RM0.00" CssClass="font"></asp:Label> -->

            <script type="text/javascript">
                function calculateTotalAmount() {
                    console.log("calculateTotalAmount() function called.");

                    var totalAmount = 0.0;

                    // Loop through each checkbox with class chkSelectClass
                    $('.chkSelectClass').each(function () {
                        console.log("Checkbox loop iteration.");

                        if ($(this).prop('checked')) {
                            var row = $(this).closest('tr'); // Get the row of the checked checkbox

                            // Adjust column indices based on your GridView setup
                            var quantity = parseInt(row.find('td:eq(3)').text().trim()); // Quantity column
                            var salesAmount = parseFloat(row.find('td:eq(4)').text().trim()); // SalesAmount column

                            console.log("Quantity:", quantity, "SalesAmount:", salesAmount);

                            // Perform calculation
                            var itemTotal = quantity * salesAmount;

                            console.log("Item Total:", itemTotal);

                            // Accumulate total amount
                            totalAmount += itemTotal;
                        }
                    });

                    console.log("Total Amount:", totalAmount);

                    // Update the label with calculated total amount
                    $('#<%= lblTotalAmountCart.ClientID %>').text('RM' + totalAmount.toFixed(2));
                }
            </script>


        </p>
        <p>
            <asp:Button ID="btnConfirm" runat="server" Text="Confirm Sales" OnClick="btnConfirm_Click" CssClass="button" /> &nbsp;

            <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" CssClass="button2" />&nbsp;
        </p>
        <p>
            <asp:Label ID="lblMessage2" runat="server" CssClass="font"></asp:Label>
        </p>
        <p class="font">
            <asp:Label ID="lblTotalAmount" runat="server" ></asp:Label><br />
            <asp:Label ID="lblServiceTax" runat="server" ></asp:Label><br />
            <asp:Label ID="lblAmountAfterTax" runat="server" ></asp:Label><br />
            <asp:Label ID="lblRounding" runat="server" ></asp:Label><br />
            <asp:Label ID="lblAmountRounded" runat="server" ></asp:Label><br />
        </p>
        <p>
            <asp:Button ID="btnGetReceipt" runat="server" Text="Get Receipt" OnClick="btnGetReceipt_Click" CssClass="button" /> &nbsp;
        </p>
        <p>
           <asp:SqlDataSource ID="SqlDataSourceCart" runat="server"
                ConnectionString="<%$ ConnectionStrings:groceryShop %>"
                SelectCommand="SELECT SC.SalesId, I.ItemTitle, SC.UserId, SC.Quantity, I.ItemPrice, SC.SalesDate, SC.Confirmed
                               FROM SalesCart SC
                               INNER JOIN Items I ON SC.ItemId = I.ItemId
                               WHERE SC.UserId = @UserId">
                <SelectParameters>
                    <asp:SessionParameter Name="UserId" SessionField="user_id" Type="String" />
                </SelectParameters>
            </asp:SqlDataSource>

        </p>
</asp:Content>