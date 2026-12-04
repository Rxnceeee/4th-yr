<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Activity4.aspx.vb" Inherits="Activity4" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Profile Card</title>
    <link href="styles/StyleSheet.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <div class="menu">
        <a href="Default.aspx">Registration</a>
        <a href="Activity2.aspx">Personal Info</a>
        <a href="Activity3.aspx">Calculator</a>
        <a href="Activity4.aspx" class="active">Profile Card</a>
        <a href="Activity5.aspx">Ordering</a>
    </div>

    <div class="banner">
        <img src="images/banner4.jpg" alt="" />
        <h1>Profile Card</h1>
    </div>

    <form id="form1" runat="server" class="content columns">
        <div class="panel no-print">
                <div>
                    <asp:FileUpload ID="fuPhoto" runat="server" CssClass="upload" accept="image/jpeg,image/png" />
                    <label for="fuPhoto" class="photo">
                        <asp:Image ID="imgPhoto" runat="server" ImageUrl="images/person.png" AlternateText="" />
                        <span>Choose photo</span>
                    </label>
                </div>
                <div class="field">
                    <label for="txtName">Student Name</label>
                    <asp:TextBox ID="txtName" runat="server" MaxLength="100" required="required"></asp:TextBox>
                </div>
                <div class="field">
                    <label for="txtAge">Age</label>
                    <asp:TextBox ID="txtAge" runat="server" MaxLength="100" required="required"></asp:TextBox>
                </div>
            <asp:Button ID="btnGenerate" runat="server" Text="Generate Profile" />
            <asp:Label ID="lblError" runat="server" CssClass="error" Visible="false" EnableViewState="false"></asp:Label>
        </div>

        <div>
            <asp:Panel ID="pnlWaiting" runat="server" CssClass="waiting">
                <p>The profile card will appear here.</p>
            </asp:Panel>

            <asp:Panel ID="pnlProfile" runat="server" Visible="false" EnableViewState="false">
                <div class="profile">
                    <div class="top">Student Profile</div>
                    <asp:Image ID="imgProfile" runat="server" AlternateText="Photo" />
                    <asp:Label ID="lblName" runat="server" CssClass="name"></asp:Label>
                    <asp:Label ID="lblAge" runat="server" CssClass="age"></asp:Label>
                    <asp:Label ID="lblStatus" runat="server" CssClass="status"></asp:Label>
                </div>
                <center><button type="button" class="print" onclick="window.print()">Print card</button></center>
            </asp:Panel>
        </div>
    </form>

    <script src="scripts/site.js"></script>
</body>
</html>
