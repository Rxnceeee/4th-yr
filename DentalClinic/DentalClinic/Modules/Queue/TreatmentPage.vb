Imports System.Data.SqlClient

' What a dentist sees first: the patient being treated now and the services included.
Public Class TreatmentPage

    Private selectedId As Integer = 0
    Private selectedPatientId As Integer = 0
    Private WithEvents tmrRefresh As New Timer()

    Private Sub TreatmentPage_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Look.AddStyle(btnAddItem, True)
        Try
            cboService.DisplayMember = "Label"
            cboService.ValueMember = "ServiceID"
            cboService.DataSource = QueueRepository.GetServices()
        Catch ex As SqlException
            Db.ShowError(ex)
            Return
        End Try
        tmrRefresh.Interval = 10000 ' 10 seconds
        LoadPatients()
    End Sub

    Private Sub TreatmentPage_Disposed(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Me.Disposed
        tmrRefresh.Dispose()
    End Sub

    ' Shows patients started on other PCs.
    Private Sub tmrRefresh_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tmrRefresh.Tick
        LoadPatients()
    End Sub

    ' A free dentist who is taking patients gets the next one in line.
    ' Stays on the same patient while they are in treatment. The timer stops if the server cannot be reached.
    Private Sub LoadPatients()
        tmrRefresh.Stop()
        btnReady.Text = If(DentistReady, "Pause new patients", "Start taking patients")
        Try
            If DentistReady Then VisitRepository.TakeNext(CurrentUserId)
            Dim patients As DataTable = VisitRepository.GetInTreatment()
            dgvPatients.DataSource = patients
            For Each name As String In New String() {"QueueID", "PatientID", "BirthDate", "Notes"}
                dgvPatients.Columns(name).Visible = False
            Next
            dgvPatients.Columns("QueueNumber").HeaderText = "No."
            dgvPatients.Columns("QueueNumber").FillWeight = 30
            dgvPatients.Columns("FullName").HeaderText = "Patient"

            Dim current As DataRow = Nothing
            For Each row As DataRow In patients.Rows
                If current Is Nothing OrElse CInt(row("QueueID")) = selectedId Then current = row
            Next
            ShowPatient(current)
            tmrRefresh.Start()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub ShowPatient(ByVal patient As DataRow)
        If patient Is Nothing Then
            selectedId = 0
            lblName.Text = "No patient right now"
            lblInfo.Text = If(DentistReady, "The next patient in line will appear here.", "Click Start taking patients to get the next one in line.")
        Else
            selectedId = CInt(patient("QueueID"))
            selectedPatientId = CInt(patient("PatientID"))
            lblName.Text = patient("FullName").ToString()
            lblInfo.Text = "Queue no. " & patient("QueueNumber").ToString() & vbCrLf & _
                "Born " & CDate(patient("BirthDate")).ToString("MMM d, yyyy") & vbCrLf & vbCrLf & _
                "Allergies and notes: " & If(patient("Notes").ToString() = "", "none", patient("Notes").ToString())
        End If
        lblInfo.Top = lblName.Bottom + 10
        btnAddItem.Enabled = (selectedId <> 0)
        btnHistory.Enabled = (selectedId <> 0)
        btnDone.Enabled = (selectedId <> 0)
        btnNotHere.Enabled = (selectedId <> 0)
        dgvItems.DataSource = VisitRepository.GetItems(selectedId)
        For Each name As String In New String() {"AddedID", "ServiceID", "Price"}
            dgvItems.Columns(name).Visible = False
        Next
        dgvItems.Columns("ServiceName").HeaderText = "Service"
    End Sub

    Private Sub dgvPatients_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvPatients.CellClick
        If e.RowIndex < 0 Then Return
        Try
            ShowPatient(CType(dgvPatients.Rows(e.RowIndex).DataBoundItem, DataRowView).Row)
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnAddItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddItem.Click
        If Confirmed("Add this to the visit of " & lblName.Text & "?" & vbCrLf & cboService.Text & vbCrLf & vbCrLf & "It cannot be removed afterwards.") Then AddService()
    End Sub

    Private Sub AddService()
        Try
            VisitRepository.AddService(selectedId, "In treatment", CInt(cboService.SelectedValue))
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
        LoadPatients()
    End Sub

    Private Sub btnDone_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDone.Click
        If Confirmed("Is the treatment of " & lblName.Text & " done?" & vbCrLf & vbCrLf & "The patient goes to billing, and you cannot add services after this.") Then LeaveTreatment("For billing")
    End Sub

    ' For patients who booked but did not come when called.
    Private Sub btnNotHere_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNotHere.Click
        If Confirmed("Is " & lblName.Text & " not here?" & vbCrLf & vbCrLf & "This cancels the visit. If the patient comes later, staff can add them to the queue again.") Then LeaveTreatment("Cancelled")
    End Sub

    Private Sub btnReady_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReady.Click
        DentistReady = Not DentistReady
        LoadPatients()
    End Sub

    Private Sub LeaveTreatment(ByVal status As String)
        Try
            QueueRepository.ChangeStatus(selectedId, "In treatment", status)
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
        LoadPatients()
    End Sub

    ' The timer waits, so the patient cannot change while the question is open.
    Private Function Confirmed(ByVal question As String) As Boolean
        tmrRefresh.Stop()
        Dim answer As DialogResult = MessageBox.Show(question, "Dental Clinic", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        tmrRefresh.Start()
        Return answer = DialogResult.Yes
    End Function

    Private Sub btnHistory_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHistory.Click
        Using form As New HistoryForm()
            form.PatientId = selectedPatientId
            form.ShowDialog()
        End Using
    End Sub

    Private Sub Grids_DataBindingComplete(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles dgvPatients.DataBindingComplete, dgvItems.DataBindingComplete
        CType(sender, DataGridView).ClearSelection()
    End Sub

End Class
