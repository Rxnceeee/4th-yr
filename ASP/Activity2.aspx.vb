Partial Class Activity2
    Inherits System.Web.UI.Page

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        Dim birthdate As Date

        If Not Date.TryParse(txtBirthdate.Text, birthdate) OrElse birthdate > Date.Today Then
            ShowError("Please enter a valid birthdate.")
            Return
        End If

        If fuPhoto.HasFile Then
            Dim url As String = Photo.ToImageUrl(fuPhoto)
            If url = "" Then
                ShowError("Please choose a JPG or PNG picture.")
                Return
            End If
            imgPhoto.ImageUrl = url
        End If

        ' Compute the age, minus 1 if the birthday has not come yet this year
        Dim age As Integer = Date.Today.Year - birthdate.Year
        If birthdate.AddYears(age) > Date.Today Then age -= 1

        AddHeading("Personal details")
        AddRow("First Name", txtFirstName.Text)
        AddRow("Middle Name", txtMiddleName.Text)
        AddRow("Last Name", txtLastName.Text)
        AddRow("Birthdate", birthdate.ToString("MMMM d, yyyy"))
        AddRow("Age", age.ToString())
        AddRow("Gender", ddlGender.SelectedValue)
        AddRow("Civil Status", ddlCivilStatus.SelectedValue)
        AddRow("Nationality", txtNationality.Text)
        AddRow("Religion", txtReligion.Text)

        AddHeading("Contact details")
        AddRow("Contact Number", txtContact.Text)
        AddRow("Email", txtEmail.Text)
        AddRow("Address", txtAddress.Text)

        ' HtmlEncode shows what the user typed as plain text
        lblFullName.Text = Server.HtmlEncode(txtFirstName.Text & " " & txtLastName.Text)
        lblAge.Text = age & " years old"
        imgResult.ImageUrl = imgPhoto.ImageUrl
        pnlResults.Visible = True

        ' Scroll down to the results
        ClientScript.RegisterStartupScript(Me.GetType(), "scroll", "document.getElementById('pnlResults').scrollIntoView();", True)
    End Sub

    Private Sub AddHeading(ByVal text As String)
        Dim row As New TableHeaderRow()
        row.Cells.Add(New TableHeaderCell() With {.Text = text, .ColumnSpan = 2})
        Table1.Rows.Add(row)
    End Sub

    Private Sub AddRow(ByVal field As String, ByVal value As String)
        Dim row As New TableRow()
        row.Cells.Add(New TableCell() With {.Text = field})
        row.Cells.Add(New TableCell() With {.Text = Server.HtmlEncode(value)})
        Table1.Rows.Add(row)
    End Sub

    Private Sub ShowError(ByVal message As String)
        lblError.Text = message
        lblError.Visible = True
    End Sub

End Class
