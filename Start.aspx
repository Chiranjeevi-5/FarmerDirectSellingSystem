<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Start.aspx.cs" Inherits="newfarmerproject.Start" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>AgroCraft</title>

    <style>
        body {
            text-align: center;
            font-family: Arial;
            background: linear-gradient(to right, #A5D6A7, #66BB6A);
            height: 100vh;
        }

        .btn {
            padding: 15px 40px;
            font-size: 22px;
            margin: 20px;
            border-radius: 15px;
            border: 2px solid black;
            cursor: pointer;
        }
    </style>
</head>

<body>
<form runat="server">

    <h1>WELCOME TO FARMER MARKETPLACE</h1>
    <h2>ARE YOU A</h2>

    <asp:Button ID="btnFarmer" runat="server" Text="FARMER" CssClass="btn" OnClick="btnFarmer_Click" />
    <asp:Button ID="btnBuyer" runat="server" Text="BUYER" CssClass="btn" OnClick="btnBuyer_Click" />

</form>
</body>
</html>