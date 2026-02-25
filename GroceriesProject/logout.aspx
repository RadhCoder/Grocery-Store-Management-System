<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="logout.aspx.cs" Inherits="GroceriesProject.logout" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Logout - Groceries Website</title>
    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" />
    <link href="Style/Logout.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="row justify-content-center align-items-center min-vh-100">
                <div class="col-md-6 col-lg-4">
                    <div class="card logout-card">
                        <div class="card-body">
                            <h3 class="card-title text-center">Logout</h3>
                            <p class="text-center text-muted">You have been successfully logged out.</p>
                            <div class="form-group text-center">
                                <asp:Button ID="btnBackToLogin" runat="server" Text="Back to Login" CssClass="btn btn-primary btn-block" OnClick="btnBackToLogin_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
