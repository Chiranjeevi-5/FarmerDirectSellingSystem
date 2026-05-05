<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewProducts.aspx.cs" Inherits="newfarmerproject.ViewProducts" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Products</title>

    <style>
        .card {
            border: 1px solid #ccc;
            padding: 15px;
            margin: 10px;
            width: 220px;
            float: left;
            text-align: center;
            border-radius: 10px;
        }

        img {
            width: 120px;
            height: 120px;
        }

        .btn {
            background: green;
            color: white;
            padding: 6px;
            border: none;
            margin: 5px;
            cursor: pointer;
        }
    </style>
</head>

<body>
<form runat="server">

    <h2>All Products</h2>

    <asp:Repeater ID="rptProducts" runat="server" OnItemDataBound="rptProducts_ItemDataBound">

        <ItemTemplate>
            <div class="card">

                <img src='<%# Eval("ImagePath") %>' />

                <h3><%# Eval("ProductName") %></h3>

                <p>Price: ₹ <%# Eval("Price") %></p>

                <p>Quantity: <%# Eval("Quantity") %></p>

                <p>Farmer: <%# Eval("FarmerName") %></p>

                <!-- Buyer -->
                <asp:Button ID="btnOrder" runat="server" Text="Order"
                    CssClass="btn"
                    CommandArgument='<%# Eval("ProductID") %>'
                    OnCommand="btnOrder_Command" />

                <!-- Farmer -->
                <asp:Button ID="btnEdit" runat="server" Text="Edit"
                    CssClass="btn"
                    CommandArgument='<%# Eval("ProductID") %>'
                    OnCommand="btnEdit_Command" />

            </div>
        </ItemTemplate>

    </asp:Repeater>

</form>
</body>
</html>