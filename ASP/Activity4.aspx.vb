Partial Class Activity4
    Inherits System.Web.UI.Page

    Protected Sub btnGenerate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerate.Click
        Dim age As Integer

        pnlWaiting.Visible = True

        If txtName.Text.Trim() = "" OrElse Not Integer.TryParse(txtAge.Text, age) OrElse age < 1 OrElse age > 120 Then
            ShowError("Please enter a name and a valid age.")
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

        ' HtmlEncode shows what the user typed as plain text
        lblName.Text = Server.HtmlEncode(txtName.Text.Trim())
        lblAge.Text = "Age: " & age
        imgProfile.ImageUrl = imgPhoto.ImageUrl

        If age >= 18 Then
            lblStatus.Text = "Status: Eligible to Vote"
            lblStatus.ForeColor = Drawing.Color.Green
        Else
            lblStatus.Text = "Status: Minor"
            lblStatus.ForeColor = Drawing.Color.Red
        End If

        pnlWaiting.Visible = False
        pnlProfile.Visible = True
    End Sub

    Private Sub ShowError(ByVal message As String)
        lblError.Text = message
        lblError.Visible = True
    End Sub

End Class
