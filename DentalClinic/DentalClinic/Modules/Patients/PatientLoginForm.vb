Imports System.Data.SqlClient

' Creates a patient's login, or changes it if the patient already has one.
Public Class PatientLoginForm

    Public PatientId As Integer
    Public PatientName As String = ""

    Private Sub PatientLoginForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        PasswordEye.Add(txtPassword)
        lblMode.Text = PatientName
        Try
            txtUsername.Text = UserRepository.GetPatientUsername(PatientId)
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If txtUsername.Text.Trim() = "" OrElse txtPassword.Text.Length < 8 Then
            MessageBox.Show("Please enter a username and a password with at least 8 characters.", "Dental Clinic")
            Return
        End If
        Try
            UserRepository.SavePatientLogin(PatientId, PatientName, txtUsername.Text.Trim(), txtPassword.Text)
            Me.DialogResult = DialogResult.OK
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

End Class
