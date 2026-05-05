<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="newfarmerproject.login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Login</title>

    <style>
        body {
            font-family: Arial;
            background: linear-gradient(to right, #4CAF50, #2E7D32);
            height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
        }

        .login-box {
            background: white;
            padding: 30px;
            border-radius: 10px;
            width: 350px;
        }

        h2 {
            text-align: center;
        }

        input {
            width: 100%;
            padding: 8px;
            margin: 10px 0;
        }

        .btn {
            background: green;
            color: white;
            padding: 10px;
            border: none;
            width: 100%;
            cursor: pointer;
        }

        .btn:hover {
            background: darkgreen;
        }

        .link {
            text-align: center;
            margin-top: 10px;
        }
    </style>
</head>

<body>
<form runat="server">

    <div class="login-box">
        <h2>Login</h2>

        <asp:TextBox ID="txtUsername" runat="server" Placeholder="Username"></asp:TextBox>

        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" Placeholder="Password"></asp:TextBox>

        <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn" OnClick="btnLogin_Click" />

        <div class="link">
            <a href="register.aspx">New user? Register here</a>
        </div>
    </div>

</form>
</body>
</html>