Imports System.Data.SqlClient

Public Class LoginForm

    ' True when there are no users yet, so the first admin account must be created.
    Private firstRun As Boolean

    Private Sub LoginForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        PasswordEye.Add(txtPassword, txtConfirm)
        Try
            firstRun = Not UserRepository.AnyUsers()
        Catch ex As SqlException
            Db.ShowError(ex)
            Me.DialogResult = DialogResult.Cancel
            Return
        End Try

        lblConfirm.Visible = firstRun
        txtConfirm.Visible = firstRun
        If firstRun Then
            lblMode.Text = "Create the admin account"
            btnLogin.Text = "Create account"
            Look.AddStyle(btnLogin)
        Else
            ' Close the gap left by the hidden box.
            Dim gap As Integer = txtConfirm.Top - txtPassword.Top
            btnLogin.Top -= gap
            Me.Height -= gap
        End If
    End Sub

    Private Sub btnLogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim problem As String = ""
        Try
            If firstRun Then
                If username = "" Then
                    problem = "Please enter a username."
                ElseIf txtPassword.Text.Length < 8 Then
                    problem = "The password needs at least 8 characters."
                ElseIf txtPassword.Text <> txtConfirm.Text Then
                    problem = "The two passwords are not the same."
                Else
                    UserRepository.Save(0, username, username, "Admin", True, txtPassword.Text)
                End If
            End If
            If problem = "" Then problem = UserRepository.Login(username, txtPassword.Text)
        Catch ex As SqlException
            Db.ShowError(ex)
            Return
        End Try

        If problem = "" Then
            Me.DialogResult = DialogResult.OK
        Else
            MessageBox.Show(problem, "Dental Clinic")
            txtPassword.Focus()
        End If
    End Sub

End Class
