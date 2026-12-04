Imports System.Data.SqlClient
Imports System.IO

' Register students and see everyone saved on the server PC.
Public Class Form1

    Private photo As Byte()

    Private Sub Form1_Shown(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Shown
        ClearForm()
        ViewStudents()
    End Sub

    Private Sub ViewStudents()
        Try
            dgvStudents.DataSource = Students.GetAll()
            CType(dgvStudents.Columns("Photo"), DataGridViewImageColumn).ImageLayout = DataGridViewImageCellLayout.Zoom
            dgvStudents.Columns("ID").FillWeight = 40
            dgvStudents.Columns("Photo").FillWeight = 75
            dgvStudents.Columns("Name").FillWeight = 130
            dgvStudents.Columns("Age").FillWeight = 45
            dgvStudents.Columns("Gender").FillWeight = 70
            dgvStudents.Columns("Address").FillWeight = 120
            dgvStudents.Columns("Contact").FillWeight = 135
            dgvStudents.Columns("Course").FillWeight = 80
            dgvStudents.Columns("Year").FillWeight = 80
            dgvStudents.ClearSelection()
            lblList.Text = "Students (" & dgvStudents.Rows.Count & ")"
        Catch ex As SqlException
            lblList.Text = "Not connected"
            ShowMessage(Connection.Explain(ex))
        End Try
    End Sub

    Private Sub btnRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefresh.Click
        ViewStudents()
    End Sub

    Private Sub btnPhoto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPhoto.Click
        Using dialog As New OpenFileDialog()
            dialog.Filter = "Pictures (*.jpg, *.png, *.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
            If dialog.ShowDialog() = DialogResult.OK Then UsePhoto(dialog.FileName)
        End Using
    End Sub

    Private Sub UsePhoto(ByVal fileName As String)
        Try
            photo = Students.ReadPhoto(fileName)
            picPhoto.Image = Image.FromStream(New MemoryStream(photo))
        Catch ex As OutOfMemoryException ' this is how Windows reports a file that is not a picture
            ShowMessage("This file is not a picture. Please choose another one.")
        Catch ex As IOException
            ShowMessage("The picture could not be opened:" & vbCrLf & ex.Message)
        End Try
    End Sub

    Private Sub btnRegister_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRegister.Click
        If Missing() <> "" Then
            ShowMessage("Please enter the " & Missing() & ".")
            Return
        End If
        Try
            Students.Add(txtName.Text.Trim(), CInt(numAge.Value), cboGender.Text, txtAddress.Text.Trim(), _
                         txtContact.Text.Trim(), txtCourse.Text.Trim(), cboYear.Text, photo)
        Catch ex As SqlException
            ShowMessage(Connection.Explain(ex))
            Return
        End Try
        ClearForm()
        ViewStudents()
    End Sub

    ' The first thing that is not filled in, or "" when everything is.
    Private Function Missing() As String
        If photo Is Nothing Then Return "photo"
        If txtName.Text.Trim() = "" Then Return "name"
        If numAge.Value = 0 Then Return "age"
        If cboGender.SelectedIndex < 0 Then Return "gender"
        If txtAddress.Text.Trim() = "" Then Return "address"
        If txtContact.Text.Trim() = "" Then Return "contact number"
        If txtCourse.Text.Trim() = "" Then Return "course"
        If cboYear.SelectedIndex < 0 Then Return "year"
        Return ""
    End Function

    Private Sub ClearForm()
        photo = Nothing
        picPhoto.Image = Nothing
        txtName.Text = ""
        numAge.Value = 0
        cboGender.SelectedIndex = -1
        txtAddress.Text = ""
        txtContact.Text = ""
        txtCourse.Text = ""
        cboYear.SelectedIndex = -1
        txtName.Focus()
    End Sub

    Private Sub ShowMessage(ByVal text As String)
        MessageBox.Show(text, "Student Registration")
    End Sub

End Class