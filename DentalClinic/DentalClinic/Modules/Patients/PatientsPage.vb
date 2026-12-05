Imports System.Data.SqlClient

Public Class PatientsPage

    ' 0 means a new patient; otherwise the ID of the patient being edited.
    Private selectedId As Integer = 0

    ' Dentists can view patient records but not change them.
    Private canEdit As Boolean = (CurrentRole <> "Dentist")

    Private Sub PatientsPage_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        btnSave.Visible = canEdit
        btnDelete.Visible = canEdit
        btnPatientLogin.Visible = canEdit
        ClearForm()
        LoadPatients()
    End Sub

    Private Sub LoadPatients()
        Try
            dgvPatients.DataSource = PatientRepository.Search(txtSearch.Text.Trim())
            dgvPatients.Columns("PatientID").Visible = False
            dgvPatients.Columns("FullName").HeaderText = "Patient"
            dgvPatients.Columns("BirthDate").HeaderText = "Birth date"
            dgvPatients.Columns("BirthDate").DefaultCellStyle.Format = "MMM d, yyyy"
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If txtName.Text.Trim() = "" Then
            MessageBox.Show("Please enter the patient's name.", "Dental Clinic")
            txtName.Focus()
            Return
        End If
        Try
            PatientRepository.Save(selectedId, txtName.Text.Trim(), txtPhone.Text.Trim(), dtpBirth.Value.Date, txtNotes.Text.Trim())
            ClearForm()
            LoadPatients()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MessageBox.Show("Delete " & txtName.Text & "?", "Dental Clinic", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            DeletePatient()
        End If
    End Sub

    Private Sub DeletePatient()
        Try
            PatientRepository.Delete(selectedId)
            ClearForm()
            LoadPatients()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnPatientLogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPatientLogin.Click
        Using form As New PatientLoginForm()
            form.PatientId = selectedId
            form.PatientName = txtName.Text.Trim()
            form.ShowDialog()
        End Using
    End Sub

    Private Sub btnHistory_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHistory.Click
        Using form As New HistoryForm()
            form.PatientId = selectedId
            form.ShowDialog()
        End Using
    End Sub

    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        LoadPatients()
    End Sub

    ' Click a row to open that patient.
    Private Sub dgvPatients_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvPatients.CellClick
        If e.RowIndex >= 0 Then EditRow(dgvPatients.Rows(e.RowIndex))
    End Sub

    Private Sub EditRow(ByVal row As DataGridViewRow)
        selectedId = CInt(row.Cells("PatientID").Value)
        txtName.Text = row.Cells("FullName").Value.ToString()
        txtPhone.Text = row.Cells("Phone").Value.ToString()
        dtpBirth.Value = CDate(row.Cells("BirthDate").Value)
        txtNotes.Text = row.Cells("Notes").Value.ToString()
        lblMode.Text = If(canEdit, "Edit patient", "Patient details")
        btnSave.Text = "Save changes"
        Look.EditStyle(btnSave)
        btnDelete.Enabled = True
        btnPatientLogin.Enabled = True
        btnHistory.Enabled = True
    End Sub

    Private Sub ClearForm()
        selectedId = 0
        txtName.Text = ""
        txtPhone.Text = ""
        dtpBirth.Value = New Date(2000, 1, 1)
        txtNotes.Text = ""
        lblMode.Text = If(canEdit, "Add a patient", "Patient details")
        btnSave.Text = "Add patient"
        Look.AddStyle(btnSave)
        btnDelete.Enabled = False
        btnPatientLogin.Enabled = False
        btnHistory.Enabled = False
        dgvPatients.ClearSelection()
    End Sub

    Private Sub dgvPatients_DataBindingComplete(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles dgvPatients.DataBindingComplete
        dgvPatients.ClearSelection()
    End Sub

End Class
