' Shown only when this PC cannot reach the database server.
Public Class ConnectionForm

    Private Sub ConnectionForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        PasswordEye.Add(txtPassword)
        txtServer.Text = ServerName
        txtUser.Text = SqlUser
    End Sub

    Private Sub btnConnect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConnect.Click
        ServerName = txtServer.Text.Trim()
        SqlUser = txtUser.Text.Trim()
        SqlPassword = txtPassword.Text

        Dim problem As String = Db.TestConnection()
        If problem <> "" Then
            MessageBox.Show("Could not connect:" & vbCrLf & problem, "Dental Clinic", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        SaveConnection()
        Me.DialogResult = DialogResult.OK
    End Sub

End Class
