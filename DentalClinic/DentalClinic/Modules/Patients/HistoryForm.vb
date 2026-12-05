Imports System.Data.SqlClient
Imports System.IO

' One patient's consultations, treatments and PDF files.
' Admin and dentists write history. Staff can read it and add PDF files. Only admin can delete.
Public Class HistoryForm

    Public PatientId As Integer

    Private Sub HistoryForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Look.AddStyle(btnSave)
        Look.AddStyle(btnAddFile, True)
        btnDeleteRecord.Visible = (CurrentRole = "Admin")
        btnDeleteFile.Visible = (CurrentRole = "Admin")
        If CurrentRole = "Staff" Then UseFullWidth()
        Try
            Dim patient As DataRow = PatientRepository.GetOne(PatientId)
            lblTitle.Text = patient("FullName").ToString()
            lblInfo.Text = "Born " & CDate(patient("BirthDate")).ToString("MMM d, yyyy") & ".  Phone: " & patient("Phone").ToString() & _
                ".  Allergies and notes: " & If(patient("Notes").ToString() = "", "none", patient("Notes").ToString())
            cboService.DisplayMember = "Label"
            cboService.ValueMember = "ServiceID"
            cboService.DataSource = QueueRepository.GetServices()
            dtpDate.Value = Date.Today
            LoadHistory()
            LoadFiles()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    ' Start with nothing selected, so nothing is deleted by accident.
    Private Sub HistoryForm_Shown(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Shown
        dgvHistory.ClearSelection()
        dgvFiles.ClearSelection()
    End Sub

    ' Staff do not see the entry panel, so the lists use its space.
    Private Sub UseFullWidth()
        Dim extra As Integer = dgvHistory.Left - pnlEntry.Left
        pnlEntry.Visible = False
        lblHistory.Left -= extra
        lblFiles.Left -= extra
        dgvHistory.SetBounds(pnlEntry.Left, dgvHistory.Top, dgvHistory.Width + extra, dgvHistory.Height)
        dgvFiles.SetBounds(pnlEntry.Left, dgvFiles.Top, dgvFiles.Width + extra, dgvFiles.Height)
    End Sub

    Private Sub LoadHistory()
        ShowRecords(dgvHistory, PatientId)
    End Sub

    Private Sub LoadFiles()
        ShowFiles(dgvFiles, PatientId)
    End Sub

    ' The patient's own profile page also uses the next two.
    Public Shared Sub ShowRecords(ByVal grid As DataGridView, ByVal patientId As Integer)
        grid.DataSource = HistoryRepository.GetRecords(patientId)
        grid.Columns("RecordID").Visible = False
        grid.Columns("VisitDate").HeaderText = "Date"
        grid.Columns("VisitDate").DefaultCellStyle.Format = "MMM d, yyyy"
        grid.Columns("Kind").HeaderText = "Type"
        grid.Columns("ServiceName").HeaderText = "Service"
        grid.Columns("RecordedBy").HeaderText = "By"
        grid.Columns("Notes").FillWeight = 220
        grid.Columns("Notes").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grid.Columns("Notes").DefaultCellStyle.Padding = New Padding(0, 8, 0, 8)
    End Sub

    Public Shared Sub ShowFiles(ByVal grid As DataGridView, ByVal patientId As Integer)
        grid.DataSource = HistoryRepository.GetFiles(patientId)
        grid.Columns("FileID").Visible = False
        grid.Columns("FileName").HeaderText = "File"
        grid.Columns("FileName").FillWeight = 200
        grid.Columns("AddedAt").HeaderText = "Added"
        grid.Columns("AddedAt").DefaultCellStyle.Format = "MMM d, yyyy"
        grid.Columns("AddedBy").HeaderText = "Added by"
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If txtNotes.Text.Trim() = "" Then
            MessageBox.Show("Please write what was done or found.", "Dental Clinic")
            Return
        End If
        If dtpDate.Value.Date > Date.Today Then
            MessageBox.Show("The date cannot be in the future.", "Dental Clinic")
            Return
        End If
        Try
            HistoryRepository.AddRecord(PatientId, CInt(cboService.SelectedValue), dtpDate.Value, txtNotes.Text.Trim())
            txtNotes.Text = ""
            LoadHistory()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnAddFile_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddFile.Click
        Using dialog As New OpenFileDialog()
            dialog.Filter = "PDF files (*.pdf)|*.pdf"
            If dialog.ShowDialog() = DialogResult.OK Then AddFile(dialog.FileName)
        End Using
    End Sub

    Private Sub AddFile(ByVal fileName As String)
        Try
            Dim problem As String = HistoryRepository.AddFile(PatientId, fileName)
            If problem <> "" Then MessageBox.Show(problem, "Dental Clinic")
            LoadFiles()
        Catch ex As SqlException
            Db.ShowError(ex)
        Catch ex As IOException
            MessageBox.Show("The file could not be read:" & vbCrLf & ex.Message, "Dental Clinic")
        End Try
    End Sub

    Private Sub btnOpenFile_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOpenFile.Click
        OpenSelectedFile(dgvFiles)
    End Sub

    Public Shared Sub OpenSelectedFile(ByVal grid As DataGridView)
        Dim id As Integer = SelectedRowId(grid, "FileID")
        If id = 0 Then Return
        Try
            Process.Start(HistoryRepository.SaveTempCopy(id))
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnDeleteRecord_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDeleteRecord.Click
        Dim id As Integer = SelectedRowId(dgvHistory, "RecordID")
        If id = 0 OrElse Not Confirmed("Delete this history record? This cannot be undone.") Then Return
        Try
            HistoryRepository.DeleteRecord(id)
            LoadHistory()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnDeleteFile_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDeleteFile.Click
        Dim id As Integer = SelectedRowId(dgvFiles, "FileID")
        If id = 0 OrElse Not Confirmed("Delete this file? This cannot be undone.") Then Return
        Try
            HistoryRepository.DeleteFile(id)
            LoadFiles()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Function Confirmed(ByVal question As String) As Boolean
        Return MessageBox.Show(question, "Dental Clinic", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes
    End Function

    ' Returns 0 (with a message) when no row is selected.
    Private Shared Function SelectedRowId(ByVal grid As DataGridView, ByVal idColumn As String) As Integer
        If grid.SelectedRows.Count = 0 Then
            MessageBox.Show("Click a row in the list first.", "Dental Clinic")
            Return 0
        End If
        Return CInt(grid.SelectedRows(0).Cells(idColumn).Value)
    End Function

    Private Sub Grids_DataBindingComplete(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles dgvHistory.DataBindingComplete, dgvFiles.DataBindingComplete
        CType(sender, DataGridView).ClearSelection()
    End Sub

End Class
