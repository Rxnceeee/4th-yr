<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Activity3.aspx.vb" Inherits="Activity3" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Calculator</title>
    <link href="styles/StyleSheet.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <div class="menu">
        <a href="Default.aspx">Registration</a>
        <a href="Activity2.aspx">Personal Info</a>
        <a href="Activity3.aspx" class="active">Calculator</a>
        <a href="Activity4.aspx">Profile Card</a>
        <a href="Activity5.aspx">Ordering</a>
    </div>

    <div class="banner">
        <img src="images/banner3.jpg" alt="" class="lines" />
        <h1>Calculator</h1>
    </div>

    <form id="form1" runat="server" class="content columns">
        <div class="panel">
            <h2>Enter two numbers</h2>
                <div class="field">
                    <label for="txtNum1">Num1</label>
                    <asp:TextBox ID="txtNum1" runat="server" MaxLength="100" required="required"></asp:TextBox>
                </div>
                <div class="field">
                    <label for="ddlOperation">Operation</label>
                    <asp:DropDownList ID="ddlOperation" runat="server">
                        <asp:ListItem Text="Add (+)" Value="+"></asp:ListItem>
                        <asp:ListItem Text="Subtract (-)" Value="-"></asp:ListItem>
                        <asp:ListItem Text="Multiply (x)" Value="x"></asp:ListItem>
                        <asp:ListItem Text="Divide (/)" Value="/"></asp:ListItem>
                        <asp:ListItem Text="Power (^)" Value="^"></asp:ListItem>
                        <asp:ListItem Text="Remainder (mod)" Value="mod"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="field">
                    <label for="txtNum2">Num2</label>
                    <asp:TextBox ID="txtNum2" runat="server" MaxLength="100" required="required"></asp:TextBox>
                </div>
            <asp:Button ID="btnCalculate" runat="server" Text="Calculate" />
            <asp:Label ID="lblResult" runat="server" CssClass="answer"></asp:Label>
        </div>

        <div>
            <h2>History</h2>
            <p class="hint">Your calculations will be listed here.</p>
            <asp:BulletedList ID="lstHistory" runat="server" CssClass="list"></asp:BulletedList>
            <asp:Button ID="btnClear" runat="server" Text="Clear history" CssClass="second" formnovalidate="formnovalidate" />
        </div>
    </form>

    <script src="scripts/site.js"></script>
</body>
</html>
