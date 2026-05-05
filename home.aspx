<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="home.aspx.cs" Inherits="newfarmerproject.home" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Home</title>

    <style>
        .navbar {
            background: green;
            padding: 10px;
        }

        .navbar a, .navbar asp\:HyperLink {
            color: white;
            margin: 10px;
        }
    </style>
</head>

<body>
<form runat="server">

    <h2>
        Welcome, 
        <asp:Label ID="lblUser" runat="server"></asp:Label>
    </h2>

    <h3>
        <asp:Label ID="lblRole" runat="server"></asp:Label>
    </h3>

    <!-- ✅ SINGLE NAVBAR -->
    <div class="navbar">

        <!-- COMMON -->
        <a href="home.aspx">Home</a>
        <a href="ViewProducts.aspx">Products</a>

        <!-- FARMER ONLY -->
        <asp:HyperLink ID="lnkAddProduct" runat="server" NavigateUrl="addproduct.aspx">
            Add Product
        </asp:HyperLink>

        <asp:HyperLink ID="lnkTransaction" runat="server" NavigateUrl="farmerhistory.aspx">
            Transaction History
        </asp:HyperLink>

        <!-- BUYER ONLY -->
        <asp:HyperLink ID="lnkOrderHistory" runat="server" NavigateUrl="orderhistory.aspx">
            Order History
        </asp:HyperLink>

        <!-- COMMON -->
        <a href="editprofile.aspx">Edit Profile</a>
        <a href="logout.aspx">Logout</a>

    </div>

</form>
</body>
</html>