Imports System.Data.SqlClient

' Admin only: the services patients can book, and their prices.
Public Class ServicesPage

    Private selectedId As Integer = 0

    Private Sub ServicesPage_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ClearForm()
        LoadServices()
    End Sub

    Private Sub LoadServices()
        Try
            dgvServices.DataSource = BillingRepository.GetServices()
            dgvServices.Columns("ServiceID").Visible = False
            dgvServices.Columns("Label").Visible = False
            dgvServices.Columns("ServiceName").HeaderText = "Service"
            dgvServices.Columns("Kind").HeaderText = "Type"
            dgvServices.Columns("Price").DefaultCellStyle.Format = PesoFormat
            GridSearch.Filter(dgvServices, txtSearch.Text)
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If txtName.Text.Trim() = "" Then
            MessageBox.Show("Please enter the service name.", "Dental Clinic")
            Return
        End If
        Try
            BillingRepository.SaveService(selectedId, txtName.Text.Trim(), cboKind.Text, numPrice.Value)
            ClearForm()
            LoadServices()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

    ' Click a row to edit that service.
    Private Sub dgvServices_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvServices.CellClick
        If e.RowIndex >= 0 Then EditRow(dgvServices.Rows(e.RowIndex))
    End Sub

    Private Sub EditRow(ByVal row As DataGridViewRow)
        selectedId = CInt(row.Cells("ServiceID").Value)
        txtName.Text = row.Cells("ServiceName").Value.ToString()
        cboKind.SelectedItem = row.Cells("Kind").Value.ToString()
        numPrice.Value = CDec(row.Cells("Price").Value)
        lblMode.Text = "Edit service"
        btnSave.Text = "Save changes"
        Look.EditStyle(btnSave)
    End Sub

    Private Sub ClearForm()
        selectedId = 0
        txtName.Text = ""
        cboKind.SelectedItem = "Treatment"
        numPrice.Value = 0
        lblMode.Text = "Add a service"
        btnSave.Text = "Add service"
        Look.AddStyle(btnSave)
        dgvServices.ClearSelection()
    End Sub

    Private Sub dgvServices_DataBindingComplete(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles dgvServices.DataBindingComplete
        dgvServices.ClearSelection()
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        GridSearch.Filter(dgvServices, txtSearch.Text)
    End Sub

End Class
