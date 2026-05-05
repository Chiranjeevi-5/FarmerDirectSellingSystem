<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="order.aspx.cs" Inherits="newfarmerproject.order" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Order Product</title>

    <style>
        body { font-family: Arial; text-align:center; }
        .box { width:400px; margin:auto; }
        input { width:100%; padding:8px; margin:10px 0; }
        .btn { background:green; color:white; padding:10px; border:none; cursor:pointer; }
    </style>
</head>

<body>
<form runat="server">

    <div class="box">
        <h2>Order Product</h2>

        <!-- Product Info -->
        <asp:Label ID="lblProduct" runat="server"></asp:Label><br /><br />
        <asp:Label ID="lblPrice" runat="server"></asp:Label><br /><br />

        <!-- Quantity -->
        <asp:TextBox ID="txtQty" runat="server" Placeholder="Enter Quantity"></asp:TextBox>

        <!-- Address -->
        <asp:TextBox ID="txtAddress" runat="server" Placeholder="Enter Address"></asp:TextBox>

        <!-- Pincode -->
        <asp:TextBox ID="txtPincode" runat="server" Placeholder="Enter Pincode"></asp:TextBox>

        <!-- Button -->
        <asp:Button ID="btnOrder" runat="server" Text="Place Order"
            CssClass="btn" OnClick="btnOrder_Click" />
    </div>

</form>
</body>
</html>