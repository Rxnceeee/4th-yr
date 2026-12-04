Imports System.Data

Partial Class _Default
    Inherits System.Web.UI.Page

    Dim CONNECT As New Connection()

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            ViewTable()
        End If
    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        Register()
        ViewTable()
    End Sub

    Public Sub Register()
        ' Do not allow two users with the same username
        CONNECT.AddParam("@username", txtUsername.Text)
        If CONNECT.Query("SELECT * FROM users WHERE username = @username") Then
            ShowAlert("That username is already taken.")
            Return
        End If

        Dim query = "INSERT INTO users (username, password, display_name, user_type) VALUES (@username, @password, @display_name, @user_type)"

        CONNECT.AddParam("@username", txtUsername.Text)
        CONNECT.AddParam("@password", txtPassword.Text)
        CONNECT.AddParam("@display_name", txtDisplayName.Text)
        CONNECT.AddParam("@user_type", ddlUserType.SelectedValue)

        If CONNECT.Query(query) Then
            ShowAlert("Successfully Registered!")
            txtUsername.Text = ""
            txtDisplayName.Text = ""
        Else
            ShowAlert("Failed to Register!")
        End If
    End Sub

    Private Sub ShowAlert(ByVal message As String)
        ClientScript.RegisterStartupScript(Me.GetType(), "alertmessage", "alert('" & message & "');", True)
    End Sub

    Public Sub ViewTable()
        CONNECT.Query("SELECT * FROM users")
        lblCount.Text = CONNECT.DataCount.ToString()

        Table1.Rows.Clear()

        Dim headerRow As New TableHeaderRow()
        headerRow.Cells.Add(New TableHeaderCell() With {.Text = "Username"})
        headerRow.Cells.Add(New TableHeaderCell() With {.Text = "Password"})
        headerRow.Cells.Add(New TableHeaderCell() With {.Text = "Display Name"})
        headerRow.Cells.Add(New TableHeaderCell() With {.Text = "User Type"})
        Table1.Rows.Add(headerRow)

        For Each row As DataRow In CONNECT.Data.Tables(0).Rows
            Dim userType As String = If(row("user_type").ToString() = "2", "Admin", "Student")

            ' HtmlEncode shows what the user typed as plain text
            Dim tableRow As New TableRow()
            tableRow.Cells.Add(New TableCell() With {.Text = Server.HtmlEncode(row("username").ToString())})
            tableRow.Cells.Add(New TableCell() With {.Text = Server.HtmlEncode(row("password").ToString())})
            tableRow.Cells.Add(New TableCell() With {.Text = Server.HtmlEncode(row("display_name").ToString())})
            tableRow.Cells.Add(New TableCell() With {.Text = userType})
            Table1.Rows.Add(tableRow)
        Next
    End Sub

End Class
