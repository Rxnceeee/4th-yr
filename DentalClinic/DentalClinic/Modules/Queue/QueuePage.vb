Imports System.Data.SqlClient

' The daily queue, for admin, staff and dentists.
Public Class QueuePage

    Private selectedId As Integer = 0
    Private selectedPatientId As Integer = 0
    Private selectedStatus As String = ""
    Private WithEvents tmrRefresh As New Timer() With {.Interval = 10000} ' 10 seconds

    Private Sub QueuePage_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Look.AddStyle(btnAdd)
        Look.AddStyle(btnAddItem, True)
        Try
            cboPatient.DisplayMember = "FullName"
            cboPatient.ValueMember = "PatientID"
            cboPatient.DataSource = PatientRepository.GetChoices()
            cboService.DisplayMember = "Label"
            cboService.ValueMember = "ServiceID"
            cboService.DataSource = QueueRepository.GetServices()
            cboAddService.DisplayMember = "Label"
            cboAddService.ValueMember = "ServiceID"
            cboAddService.DataSource = QueueRepository.GetServices()
        Catch ex As SqlException
            Db.ShowError(ex)
            Return
        End Try
        dtpDate.Value = Date.Today
        LoadQueue()
    End Sub

    Private Sub QueuePage_Disposed(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Me.Disposed
        tmrRefresh.Dispose()
    End Sub

    ' Waits while a patient is selected, so the selection is not lost.
    Private Sub tmrRefresh_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tmrRefresh.Tick
        If selectedId = 0 Then LoadQueue()
    End Sub

    Private Sub LoadQueue()
        tmrRefresh.Stop()
        selectedId = 0
        selectedStatus = ""
        btnAdd.Enabled = (dtpDate.Value.Date >= Date.Today)
        Try
            Dim queue As DataTable = QueueRepository.GetDay(dtpDate.Value)
            dgvQueue.DataSource = queue
            dgvQueue.Columns("QueueID").Visible = False
            dgvQueue.Columns("PatientID").Visible = False
            dgvQueue.Columns("QueueNumber").HeaderText = "No."
            dgvQueue.Columns("QueueNumber").FillWeight = 40
            dgvQueue.Columns("FullName").HeaderText = "Patient"
            dgvQueue.Columns("ServiceName").HeaderText = "Service"
            GridSearch.Filter(dgvQueue, txtSearch.Text)
            lblWaitingValue.Text = queue.Select("Status = 'Waiting'").Length.ToString()
            lblTreatmentValue.Text = queue.Select("Status = 'In treatment'").Length.ToString()
            lblBillingValue.Text = queue.Select("Status = 'For billing'").Length.ToString()
            tmrRefresh.Start()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
        ShowSelection("Click a patient in the queue")
    End Sub

    ' Shortens the patient list. If only one patient matches, they are chosen.
    Private Sub txtFindPatient_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtFindPatient.TextChanged
        Dim name As String = txtFindPatient.Text.Trim()
        Dim patients As DataView = CType(cboPatient.DataSource, DataTable).DefaultView
        patients.RowFilter = If(name = "", "", "PatientID = 0 OR FullName LIKE '%" & GridSearch.Escape(name) & "%'")
        cboPatient.SelectedIndex = If(name <> "" AndAlso patients.Count = 2, 1, 0)
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If CInt(cboPatient.SelectedValue) = 0 Then
            MessageBox.Show("Please choose a patient. Add new patients on the Patients page.", "Dental Clinic")
            Return
        End If
        Try
            QueueRepository.Book(CInt(cboPatient.SelectedValue), CInt(cboService.SelectedValue), dtpDate.Value)
            txtFindPatient.Text = ""
            cboPatient.SelectedIndex = 0
            LoadQueue()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub dgvQueue_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvQueue.CellClick
        If e.RowIndex >= 0 Then SelectRow(dgvQueue.Rows(e.RowIndex))
    End Sub

    Private Sub SelectRow(ByVal row As DataGridViewRow)
        selectedId = CInt(row.Cells("QueueID").Value)
        selectedPatientId = CInt(row.Cells("PatientID").Value)
        selectedStatus = row.Cells("Status").Value.ToString()
        ShowSelection("No. " & row.Cells("QueueNumber").Value.ToString() & " - " & row.Cells("FullName").Value.ToString())
    End Sub

    ' Shows the buttons that make sense for the selected patient.
    Private Sub ShowSelection(ByVal text As String)
        lblSelected.Text = text
        Select Case selectedStatus
            Case "Waiting" : btnNext.Text = "Start treatment"
            Case "In treatment" : btnNext.Text = "Send to billing"
            Case "For billing" : btnNext.Text = "Pay on the Billing page"
            Case Else : btnNext.Text = "Next step"
        End Select
        ' Future days cannot start yet.
        btnNext.Enabled = (NextStatus() <> "") AndAlso dtpDate.Value.Date <= Date.Today
        btnCancel.Enabled = (selectedStatus = "Waiting")
        btnHistory.Enabled = (selectedId <> 0)
        btnAddItem.Enabled = VisitRepository.CanAdd(selectedStatus)
        btnRemoveItem.Enabled = (selectedStatus = "Waiting")
        LoadItems()
    End Sub

    Private Sub LoadItems()
        Try
            dgvItems.DataSource = VisitRepository.GetItems(selectedId)
            dgvItems.Columns("AddedID").Visible = False
            dgvItems.Columns("ServiceID").Visible = False
            dgvItems.Columns("ServiceName").HeaderText = "Service"
            dgvItems.Columns("Price").DefaultCellStyle.Format = PesoFormat
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    ' Once treatment starts, services cannot be removed, so ask first.
    Private Sub btnAddItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddItem.Click
        If selectedStatus <> "Waiting" AndAlso MessageBox.Show("Add this service?" & vbCrLf & cboAddService.Text & vbCrLf & vbCrLf & "It cannot be removed afterwards.", "Dental Clinic", _
                                                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Try
            VisitRepository.AddService(selectedId, selectedStatus, CInt(cboAddService.SelectedValue))
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
        LoadItems()
    End Sub

    Private Sub btnRemoveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemoveItem.Click
        If dgvItems.SelectedRows.Count = 0 Then
            MessageBox.Show("Click a service of this patient first.", "Dental Clinic")
            Return
        End If
        Try
            VisitRepository.RemoveService(selectedId, CInt(dgvItems.SelectedRows(0).Cells("AddedID").Value))
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
        LoadItems()
    End Sub

    Private Function NextStatus() As String
        Select Case selectedStatus
            Case "Waiting" : Return "In treatment"
            Case "In treatment" : Return "For billing"
            Case Else : Return ""
        End Select
    End Function

    Private Sub btnNext_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNext.Click
        ChangeTo(NextStatus())
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        ChangeTo("Cancelled")
    End Sub

    Private Sub ChangeTo(ByVal status As String)
        Try
            QueueRepository.ChangeStatus(selectedId, selectedStatus, status)
            LoadQueue()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnHistory_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHistory.Click
        Using form As New HistoryForm()
            form.PatientId = selectedPatientId
            form.ShowDialog()
        End Using
    End Sub

    Private Sub btnRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefresh.Click
        LoadQueue()
    End Sub

    Private Sub dtpDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtpDate.ValueChanged
        LoadQueue()
    End Sub

    Private Sub Grids_DataBindingComplete(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles dgvQueue.DataBindingComplete, dgvItems.DataBindingComplete
        CType(sender, DataGridView).ClearSelection()
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        GridSearch.Filter(dgvQueue, txtSearch.Text)
    End Sub

End Class
