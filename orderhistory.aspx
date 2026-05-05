<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="orderhistory.aspx.cs" Inherits="newfarmerproject.orderhistory" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Order History</title>
</head>

<body>
<form runat="server">

    <h2>My Orders</h2>

    <asp:GridView ID="gvOrders" runat="server" AutoGenerateColumns="true"></asp:GridView>

</form>
</body>
</html>