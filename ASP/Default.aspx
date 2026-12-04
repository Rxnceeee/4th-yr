<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="_Default" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Registration Form</title>
    <link href="styles/StyleSheet.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <div class="menu">
        <a href="Default.aspx" class="active">Registration</a>
        <a href="Activity2.aspx">Personal Info</a>
        <a href="Activity3.aspx">Calculator</a>
        <a href="Activity4.aspx">Profile Card</a>
        <a href="Activity5.aspx">Ordering</a>
    </div>

    <div class="banner">
        <img src="images/banner1.jpg" alt="" />
        <h1>Registration Form</h1>
    </div>

    <div class="content columns">
        <form id="form1" runat="server">
            <div class="panel">
                <h2>New account</h2>
                <div class="field">
                    <label for="txtUsername">Username</label>
                    <asp:TextBox ID="txtUsername" runat="server" MaxLength="100" required="required"></asp:TextBox>
                </div>
                <div class="field">
                    <label for="txtPassword">Password</label>
                    <asp:TextBox ID="txtPassword" runat="server" MaxLength="100" TextMode="Password" required="required"></asp:TextBox>
                </div>
                <div class="field">
                    <label for="txtDisplayName">Display Name</label>
                    <asp:TextBox ID="txtDisplayName" runat="server" MaxLength="100" required="required"></asp:TextBox>
                </div>
                <div class="field">
                    <label for="ddlUserType">User Type</label>
                    <asp:DropDownList ID="ddlUserType" runat="server">
                        <asp:ListItem Text="Student" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Admin" Value="2"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <asp:Button ID="btnSubmit" runat="server" Text="Register" />
            </div>
        </form>

        <div>
            <h2>Registered users (<asp:Label ID="lblCount" runat="server"></asp:Label>)</h2>
            <input id="search" type="search" placeholder="Search users" aria-label="Search users" />
            <div class="scroll">
                <asp:Table ID="Table1" runat="server" CssClass="results"></asp:Table>
            </div>
        </div>
    </div>

    <script src="scripts/site.js"></script>
</body>
</html>
