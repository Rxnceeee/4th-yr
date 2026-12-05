Imports System.Data.SqlClient

' What a logged-in patient sees: book a visit and follow their own queue numbers.
Public Class BookingPage

    Private selectedId As Integer = 0

    Private Sub BookingPage_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Look.AddStyle(btnBook)
        Try
            cboService.DisplayMember = "Label"
            cboService.ValueMember = "ServiceID"
            cboService.DataSource = QueueRepository.GetServices()
        Catch ex As SqlException
            Db.ShowError(ex)
            Return
        End Try
        dtpDate.Value = Date.Today
        LoadBookings()
    End Sub

    Private Sub LoadBookings()
        selectedId = 0
        btnCancel.Enabled = False
        Try
            dgvBookings.DataSource = QueueRepository.GetForPatient(CurrentPatientId)
            dgvBookings.Columns("QueueID").Visible = False
            dgvBookings.Columns("QueueDate").HeaderText = "Date"
            dgvBookings.Columns("QueueDate").DefaultCellStyle.Format = "MMM d, yyyy"
            dgvBookings.Columns("QueueNumber").HeaderText = "Queue no."
            dgvBookings.Columns("ServiceName").HeaderText = "Service"
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnBook_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBook.Click
        If dtpDate.Value.Date < Date.Today Then
            MessageBox.Show("Please choose today or a later date.", "Dental Clinic")
            Return
        End If
        Try
            Dim number As Integer = QueueRepository.Book(CurrentPatientId, CInt(cboService.SelectedValue), dtpDate.Value)
            lblResult.Text = "Your queue number for " & dtpDate.Value.ToString("MMM d, yyyy")
            lblNumber.Text = number.ToString()
            LoadBookings()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub dgvBookings_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvBookings.CellClick
        If e.RowIndex >= 0 Then SelectRow(dgvBookings.Rows(e.RowIndex))
    End Sub

    Private Sub SelectRow(ByVal row As DataGridViewRow)
        selectedId = CInt(row.Cells("QueueID").Value)
        btnCancel.Enabled = (row.Cells("Status").Value.ToString() = "Waiting")
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Try
            QueueRepository.ChangeStatus(selectedId, "Waiting", "Cancelled")
            lblResult.Text = ""
            lblNumber.Text = ""
            LoadBookings()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub dgvBookings_DataBindingComplete(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles dgvBookings.DataBindingComplete
        dgvBookings.ClearSelection()
    End Sub

End Class
