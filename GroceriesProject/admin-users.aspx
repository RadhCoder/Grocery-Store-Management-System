<%@ Page Title="" Language="C#" MasterPageFile="~/adminpage.Master" AutoEventWireup="true" CodeBehind="admin-users.aspx.cs" Inherits="GroceriesProject.admin_users" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
       <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:groceryShop %>" SelectCommand="SELECT [user_id], [user_email], [user_type] FROM [users]"></asp:SqlDataSource>
<div class="container">
   <div class="row">
       <asp:Label ID="lblMessage" runat="server" Text="" ForeColor="Green"></asp:Label>
       <div class="col-md-12">
           <asp:GridView ID="GridView1" runat="server" CssClass="grid-view" AllowPaging="True" AllowSorting="true" AutoGenerateColumns="False" DataKeyNames="user_id" DataSourceID="SqlDataSource1">
               <Columns>
                   <asp:BoundField DataField="user_id" HeaderText="Id" InsertVisible="False" ReadOnly="True" SortExpression="user_id" />
                   <asp:BoundField DataField="user_email" HeaderText="Email" SortExpression="user_email" />
                   <asp:TemplateField HeaderText="User Type" SortExpression="user_type">
                       <ItemTemplate>
                           <asp:Label ID="lblUserType" runat="server" Text='<%# GetUserType(Eval("user_type")) %>'></asp:Label>
                       </ItemTemplate>
                   </asp:TemplateField>
               </Columns>
           </asp:GridView>
       </div>
   </div>
</div>
</asp:Content>
