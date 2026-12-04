<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Activity2.aspx.vb" Inherits="Activity2" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Personal Information Form</title>
    <link href="styles/StyleSheet.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <div class="menu">
        <a href="Default.aspx">Registration</a>
        <a href="Activity2.aspx" class="active">Personal Info</a>
        <a href="Activity3.aspx">Calculator</a>
        <a href="Activity4.aspx">Profile Card</a>
        <a href="Activity5.aspx">Ordering</a>
    </div>

    <div class="banner">
        <img src="images/banner2.jpg" alt="" />
        <h1>Personal Information Form</h1>
    </div>

    <form id="form1" runat="server" class="content">
        <div class="bio no-print">
            <div class="side">
                <asp:FileUpload ID="fuPhoto" runat="server" CssClass="upload" accept="image/jpeg,image/png" />
                <label for="fuPhoto" class="photo">
                    <asp:Image ID="imgPhoto" runat="server" ImageUrl="images/person.png" AlternateText="" />
                    <span>Choose photo</span>
                </label>
                <p id="fullName">Your name</p>
            </div>

            <div class="main">
                <h2>Personal details</h2>
                <div class="grid">
                    <div class="field third">
                        <label for="txtFirstName">First Name</label>
                        <asp:TextBox ID="txtFirstName" runat="server" MaxLength="100" required="required"></asp:TextBox>
                    </div>
                    <div class="field third">
                        <label for="txtMiddleName">Middle Name</label>
                        <asp:TextBox ID="txtMiddleName" runat="server" MaxLength="100"></asp:TextBox>
                    </div>
                    <div class="field third">
                        <label for="txtLastName">Last Name</label>
                        <asp:TextBox ID="txtLastName" runat="server" MaxLength="100" required="required"></asp:TextBox>
                    </div>
                    <div class="field third">
                        <label for="txtBirthdate">Birthdate</label>
                        <asp:TextBox ID="txtBirthdate" runat="server" MaxLength="100" type="date" required="required"></asp:TextBox>
                    </div>
                    <div class="field third">
                        <label for="ddlGender">Gender</label>
                        <asp:DropDownList ID="ddlGender" runat="server">
                            <asp:ListItem Text="Male" Value="Male"></asp:ListItem>
                            <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
                            <asp:ListItem Text="Prefer not to say" Value="Prefer not to say"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="field third">
                        <label for="ddlCivilStatus">Civil Status</label>
                        <asp:DropDownList ID="ddlCivilStatus" runat="server">
                            <asp:ListItem Text="Single" Value="Single"></asp:ListItem>
                            <asp:ListItem Text="Married" Value="Married"></asp:ListItem>
                            <asp:ListItem Text="Widowed" Value="Widowed"></asp:ListItem>
                            <asp:ListItem Text="Separated" Value="Separated"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="field half">
                        <label for="txtNationality">Nationality</label>
                        <asp:TextBox ID="txtNationality" runat="server" MaxLength="100" required="required"></asp:TextBox>
                    </div>
                    <div class="field half">
                        <label for="txtReligion">Religion</label>
                        <asp:TextBox ID="txtReligion" runat="server" MaxLength="100"></asp:TextBox>
                    </div>
                </div>

                <h2>Contact details</h2>
                <div class="grid">
                    <div class="field half">
                        <label for="txtContact">Contact Number</label>
                        <asp:TextBox ID="txtContact" runat="server" MaxLength="100" type="tel" required="required"></asp:TextBox>
                    </div>
                    <div class="field half">
                        <label for="txtEmail">Email</label>
                        <asp:TextBox ID="txtEmail" runat="server" MaxLength="100" type="email" required="required"></asp:TextBox>
                    </div>
                    <div class="field full">
                        <label for="txtAddress">Address</label>
                        <asp:TextBox ID="txtAddress" runat="server" MaxLength="100" required="required"></asp:TextBox>
                    </div>
                </div>

                <asp:Button ID="btnSubmit" runat="server" Text="Submit" />
                <asp:Label ID="lblError" runat="server" CssClass="error" Visible="false" EnableViewState="false"></asp:Label>
            </div>
        </div>

        <asp:Panel ID="pnlResults" runat="server" Visible="false" EnableViewState="false">
            <div class="sheet">
                <div class="sheet-top">
                    <asp:Image ID="imgResult" runat="server" AlternateText="Photo" />
                    <div>
                        <asp:Label ID="lblFullName" runat="server" CssClass="name"></asp:Label>
                        <asp:Label ID="lblAge" runat="server"></asp:Label>
                    </div>
                </div>
                <asp:Table ID="Table1" runat="server" CssClass="results"></asp:Table>
            </div>
            <button type="button" class="print" onclick="window.print()">Print</button>
            <a class="print" href="Activity2.aspx">New form</a>
        </asp:Panel>
    </form>

    <script src="scripts/site.js"></script>
</body>
</html>
