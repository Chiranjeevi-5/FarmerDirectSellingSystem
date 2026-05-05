<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="editprofile.aspx.cs" Inherits="newfarmerproject.editprofile" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Edit Profile</title>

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
        <h2>Edit Profile</h2>

        <asp:TextBox ID="txtUsername" runat="server" ></asp:TextBox>

        <asp:TextBox ID="txtEmail" runat="server" Placeholder="Email"></asp:TextBox>

        <asp:TextBox ID="txtPhone" runat="server" Placeholder="Phone"></asp:TextBox>

        <asp:TextBox ID="txtAddress" runat="server" Placeholder="Address"></asp:TextBox>

        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" Placeholder="New Password"></asp:TextBox>

        <asp:Button ID="btnUpdate" runat="server" Text="Update Profile"
            CssClass="btn" OnClick="btnUpdate_Click" />
    </div>

</form>
</body>
</html>