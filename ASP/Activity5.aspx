<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Activity5.aspx.vb" Inherits="Activity5" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Ordering System</title>
    <link href="styles/StyleSheet.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <div class="menu">
        <a href="Default.aspx">Registration</a>
        <a href="Activity2.aspx">Personal Info</a>
        <a href="Activity3.aspx">Calculator</a>
        <a href="Activity4.aspx">Profile Card</a>
        <a href="Activity5.aspx" class="active">Ordering</a>
    </div>

    <div class="banner">
        <img src="images/banner5.jpg" alt="" class="color" />
        <h1>Simple Ordering System</h1>
    </div>

    <form id="form1" runat="server" class="content columns order">
        <%-- The value of each product is its price. Give every product a different price,
             and use the same price in the dropdown below. --%>
        <div class="products no-print">
            <button type="button" class="product" value="75">
                <img src="images/burger.jpg" alt="" />
                <span>Burger</span>
                <b>&#8369;75.00</b>
            </button>
            <button type="button" class="product" value="45">
                <img src="images/fries.jpg" alt="" />
                <span>Fries</span>
                <b>&#8369;45.00</b>
            </button>
            <button type="button" class="product" value="150">
                <img src="images/pizza.jpg" alt="" />
                <span>Pizza</span>
                <b>&#8369;150.00</b>
            </button>
            <button type="button" class="product" value="89.50">
                <img src="images/milktea.jpg" alt="" />
                <span>Milk Tea</span>
                <b>&#8369;89.50</b>
            </button>
            <button type="button" class="product" value="65">
                <img src="images/coffee.jpg" alt="" />
                <span>Coffee</span>
                <b>&#8369;65.00</b>
            </button>
            <button type="button" class="product" value="25">
                <img src="images/softdrink.jpg" alt="" />
                <span>Soft Drink</span>
                <b>&#8369;25.00</b>
            </button>
        </div>

        <div>
            <asp:Panel ID="pnlReceipt" runat="server" Visible="false" EnableViewState="false">
                <div class="receipt">
                    <h2>Order paid</h2>
                    <asp:Label ID="lblDate" runat="server"></asp:Label>
                    <asp:BulletedList ID="lstReceipt" runat="server" CssClass="list"></asp:BulletedList>
                    <div class="amount"><span>Total</span> <asp:Label ID="lblPaidTotal" runat="server"></asp:Label></div>
                    <div class="amount"><span>Cash</span> <asp:Label ID="lblCash" runat="server"></asp:Label></div>
                    <div class="amount change"><span>Change</span> <asp:Label ID="lblChange" runat="server"></asp:Label></div>
                </div>
                <button type="button" class="print" onclick="window.print()">Print receipt</button>
            </asp:Panel>

        <div class="panel no-print">
                <div class="field">
                    <label for="ddlProduct">Product</label>
                    <asp:DropDownList ID="ddlProduct" runat="server">
                        <asp:ListItem Text="Burger" Value="75"></asp:ListItem>
                        <asp:ListItem Text="Fries" Value="45"></asp:ListItem>
                        <asp:ListItem Text="Pizza" Value="150"></asp:ListItem>
                        <asp:ListItem Text="Milk Tea" Value="89.50"></asp:ListItem>
                        <asp:ListItem Text="Coffee" Value="65"></asp:ListItem>
                        <asp:ListItem Text="Soft Drink" Value="25"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="field">
                    <label for="txtQuantity">Quantity</label>
                    <asp:TextBox ID="txtQuantity" runat="server" MaxLength="100" type="number" min="1" max="1000" required="required"></asp:TextBox>
                </div>
            <asp:Button ID="btnCompute" runat="server" Text="Compute Total" />
            <asp:Button ID="btnAdd" runat="server" Text="Add to order" CssClass="second" />
            <asp:Label ID="lblTotal" runat="server" CssClass="answer" EnableViewState="false"></asp:Label>
            <asp:Label ID="lblError" runat="server" CssClass="error" Visible="false" EnableViewState="false"></asp:Label>

            <asp:Panel ID="pnlOrder" runat="server" Visible="false" DefaultButton="btnPay">
                <h2>Your order</h2>
                <asp:BulletedList ID="lstOrder" runat="server" CssClass="list"></asp:BulletedList>
                <asp:Label ID="lblOrderTotal" runat="server" CssClass="answer"></asp:Label>

                <div class="field">
                    <label for="txtCash">Cash</label>
                    <asp:TextBox ID="txtCash" runat="server" MaxLength="12" type="number" min="0" step="0.01"></asp:TextBox>
                </div>
                <asp:Button ID="btnPay" runat="server" Text="Pay order" formnovalidate="formnovalidate" />
                <asp:Label ID="lblPayError" runat="server" CssClass="error" Visible="false" EnableViewState="false"></asp:Label>
                <asp:Button ID="btnClear" runat="server" Text="Clear order" CssClass="second" formnovalidate="formnovalidate" />
            </asp:Panel>
        </div>
        </div>
    </form>

    <script src="scripts/site.js"></script>
</body>
</html>
