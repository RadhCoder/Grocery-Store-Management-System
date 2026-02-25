<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="GroceriesProject.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login - Groceries Website</title>
    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" />
    <link href="Style/login.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
    <div class="row justify-content-center align-items-center min-vh-100">
        <div class="col-md-6 col-lg-4">
            <div class="card login-card">
                <div class="card-body">
                    <h3 class="card-title text-center">Welcome Back</h3>
                    <p class="text-center text-muted">Login to your account</p>
                    <asp:Label ID="lblError" runat="server" Text="" CssClass="text-danger"></asp:Label>
                    <div class="form-group">
                        <label for="txtEmail">Email</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Enter your username"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label for="txtPassword">Password</label>
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Enter your password"></asp:TextBox>
                    </div>
                    <div class="form-group text-center">
                        <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn btn-primary btn-block" OnClick="btnLogin_Click" />
                    </div>
                    <div class="form-group text-center">
                        <a href="#" class="text-muted">Forgot password?</a>
                    </div>
                    <div class="form-group text-center">
                        <p>Don't have an account? <a href="Register.aspx">Sign up</a></p>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
    </form>
</body>
</html>
