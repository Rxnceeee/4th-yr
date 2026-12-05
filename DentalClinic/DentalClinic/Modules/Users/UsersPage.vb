Imports System.Data.SqlClient

' Admin only.
Public Class UsersPage

    ' 0 means a new user; otherwise the ID of the user being edited.
    Private selectedId As Integer = 0

    Private Sub UsersPage_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        PasswordEye.Add(txtPassword)
        ClearForm()
        LoadUsers()
    End Sub

    Private Sub LoadUsers()
        Try
            dgvUsers.DataSource = UserRepository.GetAll()
            dgvUsers.Columns("UserID").Visible = False
            dgvUsers.Columns("FullName").HeaderText = "Name"
            GridSearch.Filter(dgvUsers, txtSearch.Text)
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim active As Boolean = (cboStatus.Text = "Active")
        Dim problem As String = ""
        Try
            If txtName.Text.Trim() = "" OrElse txtUsername.Text.Trim() = "" Then
                problem = "Please enter a name and a username."
            ElseIf txtPassword.Text.Length < 8 AndAlso (selectedId = 0 OrElse txtPassword.Text <> "") Then
                problem = "The password needs at least 8 characters."
            ElseIf selectedId <> 0 AndAlso (cboRole.Text <> "Admin" OrElse Not active) AndAlso UserRepository.IsLastAdmin(selectedId) Then
                problem = "This is the only active admin. Add another admin first."
            End If
            If problem <> "" Then
                MessageBox.Show(problem, "Dental Clinic")
                Return
            End If

            UserRepository.Save(selectedId, txtName.Text.Trim(), txtUsername.Text.Trim(), cboRole.Text, active, txtPassword.Text)
            ClearForm()
            LoadUsers()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

    ' Click a row to edit that user.
    Private Sub dgvUsers_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvUsers.CellClick
        If e.RowIndex >= 0 Then EditRow(dgvUsers.Rows(e.RowIndex))
    End Sub

    Private Sub EditRow(ByVal row As DataGridViewRow)
        selectedId = CInt(row.Cells("UserID").Value)
        txtName.Text = row.Cells("FullName").Value.ToString()
        txtUsername.Text = row.Cells("Username").Value.ToString()
        cboRole.SelectedItem = row.Cells("Role").Value.ToString()
        cboStatus.SelectedItem = row.Cells("Status").Value.ToString()
        txtPassword.Text = ""
        lblMode.Text = "Edit user"
        lblPassword.Text = "New password (leave empty to keep)"
        btnSave.Text = "Save changes"
        Look.EditStyle(btnSave)
    End Sub

    Private Sub ClearForm()
        selectedId = 0
        txtName.Text = ""
        txtUsername.Text = ""
        cboRole.SelectedItem = "Staff"
        cboStatus.SelectedItem = "Active"
        txtPassword.Text = ""
        lblMode.Text = "Add a user"
        lblPassword.Text = "Password (at least 8 characters)"
        btnSave.Text = "Add user"
        Look.AddStyle(btnSave)
        dgvUsers.ClearSelection()
    End Sub

    Private Sub dgvUsers_DataBindingComplete(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles dgvUsers.DataBindingComplete
        dgvUsers.ClearSelection()
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        GridSearch.Filter(dgvUsers, txtSearch.Text)
    End Sub

End Class
