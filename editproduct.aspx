<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="editproduct.aspx.cs" Inherits="newfarmerproject.editproduct" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Edit Product</title>

    <style>
        body { font-family: Arial; text-align:center; }
        .box { width:400px; margin:auto; }
        input { width:100%; padding:8px; margin:10px 0; }
        .btn { padding:10px; border:none; margin:5px; }
        .update { background:green; color:white; }
        .delete { background:red; color:white; }
    </style>
</head>

<body>
<form runat="server">

    <div class="box">
        <h2>Edit Product</h2>

        <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
        <asp:TextBox ID="txtPrice" runat="server"></asp:TextBox>
        <asp:TextBox ID="txtQty" runat="server"></asp:TextBox>

        <asp:Button ID="btnUpdate" runat="server" Text="Update"
            CssClass="btn update" OnClick="btnUpdate_Click" />

        <asp:Button ID="btnDelete" runat="server" Text="Delete"
            CssClass="btn delete" OnClick="btnDelete_Click" />

    </div>

</form>
</body>
</html>