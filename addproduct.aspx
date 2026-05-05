<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="addproduct.aspx.cs" Inherits="newfarmerproject.addproduct" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Add Product</title>

    <style>
        body { font-family: Arial; text-align:center; }
        .box { width:400px; margin:auto; }
        input { width:100%; padding:8px; margin:10px 0; }
        .btn { background:green; color:white; padding:10px; border:none; }
    </style>
</head>

<body>
<form runat="server">

    <div class="box">
        <h2>Add Product</h2>

        <asp:TextBox ID="txtName" runat="server" Placeholder="Product Name"></asp:TextBox>

        <asp:TextBox ID="txtPrice" runat="server" Placeholder="Price"></asp:TextBox>

        <asp:TextBox ID="txtQty" runat="server" Placeholder="Quantity"></asp:TextBox>

        <asp:FileUpload ID="fileImage" runat="server" />

        <asp:Button ID="btnAdd" runat="server" Text="Add Product" CssClass="btn" OnClick="btnAdd_Click" />
    </div>

</form>
</body>
</html>