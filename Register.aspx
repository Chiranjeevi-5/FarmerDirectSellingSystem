<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="register.aspx.cs" Inherits="newfarmerproject.register" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Register</title>

    <style>
        body {
            font-family: Arial;
            background: linear-gradient(to right, #66BB6A, #388E3C);
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
        }

        .box {
            background: white;
            padding: 30px;
            width: 400px;
            border-radius: 10px;
        }

        h2 {
            text-align: center;
        }

        input, select {
            width: 100%;
            padding: 8px;
            margin: 8px 0;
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
    </style>
</head>

<body>
<form runat="server">

    <div class="box">
        <h2>Register</h2>

        <asp:TextBox ID="txtUsername" runat="server" Placeholder="Username"></asp:TextBox>

        <asp:TextBox ID="txtEmail" runat="server" Placeholder="Email"></asp:TextBox>

        <asp:TextBox ID="txtPhone" runat="server" Placeholder="Phone"></asp:TextBox>

        <asp:TextBox ID="txtAddress" runat="server" Placeholder="Address"></asp:TextBox>

        <asp:DropDownList ID="ddlUserType" runat="server">
            <asp:ListItem Text="Select User Type" Value=""></asp:ListItem>
            <asp:ListItem Text="Farmer" Value="farmer"></asp:ListItem>
            <asp:ListItem Text="Buyer" Value="buyer"></asp:ListItem>
        </asp:DropDownList>

        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" Placeholder="Password"></asp:TextBox>

        <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" Placeholder="Confirm Password"></asp:TextBox>

        <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn" OnClick="btnRegister_Click" />

    </div>

</form>
</body>
</html>