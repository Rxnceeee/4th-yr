Imports System.Data.SqlClient

' Stock in and stock out of one item.
Public Class StockForm

    Public ItemId As Integer
    Public ItemName As String = ""
    Public UnitName As String = ""

    Private Sub StockForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        NumberBox.Allow(txtIn, 2)
        NumberBox.Allow(txtOut, 2)
        Look.AddStyle(btnIn)
        lblTitle.Text = ItemName
        lblInQuantity.Text = "Quantity (" & UnitName & ")"
        lblOutQuantity.Text = "Quantity (" & UnitName & ")"
        cboExpiry.SelectedIndex = 0
        cboReason.SelectedIndex = 0
        dtpExpiry.Value = Date.Today.AddYears(1)
        LoadStock()
    End Sub

    Private Sub StockForm_Shown(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Shown
        SelectFirstUsable()
        dgvMoves.ClearSelection()
    End Sub

    Private Sub LoadStock()
        Try
            dgvBatches.DataSource = InventoryRepository.GetBatches(ItemId)
            dgvBatches.Columns("ExpiryDate").HeaderText = "Expiry"
            dgvBatches.Columns("Quantity").HeaderText = "Left"
            dgvMoves.DataSource = InventoryRepository.GetMoves(ItemId)
            dgvMoves.Columns("MovedAt").HeaderText = "Date"
            dgvMoves.Columns("MovedAt").DefaultCellStyle.Format = "MMM d, yyyy"
            dgvMoves.Columns("Reason").HeaderText = "Type"
            dgvMoves.Columns("Reason").FillWeight = 130
            dgvMoves.Columns("ExpiryDate").HeaderText = "Expiry"
            dgvMoves.Columns("RecordedBy").HeaderText = "By"
            For Each grid As DataGridView In New DataGridView() {dgvBatches, dgvMoves}
                grid.Columns("ExpiryDate").DefaultCellStyle.Format = "MMM d, yyyy"
                grid.Columns("ExpiryDate").DefaultCellStyle.NullValue = "No expiry"
            Next
            dgvBatches.Columns("Quantity").DefaultCellStyle.Format = "#,##0.##"
            dgvMoves.Columns("Quantity").DefaultCellStyle.Format = "+#,##0.##;-#,##0.##"
            dgvMoves.ClearSelection()
            SelectFirstUsable()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    ' The stock that expires first should be used first.
    Private Sub SelectFirstUsable()
        dgvBatches.ClearSelection()
        If dgvBatches.Rows.Count > 0 Then dgvBatches.Rows(0).Selected = True
    End Sub

    Private Sub cboExpiry_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboExpiry.SelectedIndexChanged
        dtpExpiry.Visible = (cboExpiry.SelectedIndex = 0)
    End Sub

    Private Sub btnIn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnIn.Click
        Dim expiry As Object = DBNull.Value
        If cboExpiry.SelectedIndex = 0 Then expiry = dtpExpiry.Value.Date
        If NumberBox.Problem(txtIn, "quantity", True) <> "" Then
            MessageBox.Show(NumberBox.Problem(txtIn, "quantity", True), "Dental Clinic")
            Return
        End If
        If cboExpiry.SelectedIndex = 0 AndAlso dtpExpiry.Value.Date < Date.Today Then
            MessageBox.Show("This stock is already expired. Please check the expiry date.", "Dental Clinic")
            Return
        End If
        Try
            InventoryRepository.StockIn(ItemId, NumberBox.Value(txtIn), expiry)
            txtIn.Text = ""
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
        LoadStock()
    End Sub

    Private Sub btnOut_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOut.Click
        If NumberBox.Problem(txtOut, "quantity", True) <> "" Then
            MessageBox.Show(NumberBox.Problem(txtOut, "quantity", True), "Dental Clinic")
            Return
        End If
        If dgvBatches.SelectedRows.Count = 0 Then
            MessageBox.Show("Under In stock now, click the stock to take from.", "Dental Clinic")
            Return
        End If
        Try
            InventoryRepository.StockOut(ItemId, NumberBox.Value(txtOut), dgvBatches.SelectedRows(0).Cells("ExpiryDate").Value, cboReason.Text)
            txtOut.Text = ""
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
        LoadStock()
    End Sub

End Class
