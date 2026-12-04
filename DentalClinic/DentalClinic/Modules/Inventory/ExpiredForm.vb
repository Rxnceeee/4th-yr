Imports System.Data.SqlClient

' Expired stock. It cannot be used or sold, and only an admin can delete it.
Public Class ExpiredForm

    Private Sub ExpiredForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        btnDelete.Visible = (CurrentRole = "Admin")
        lblHint.Text = If(btnDelete.Visible, "Click an item, then delete it.", "Only an admin can delete expired items.")
        LoadExpired()
    End Sub

    Private Sub LoadExpired()
        Try
            dgvExpired.DataSource = InventoryRepository.GetExpired()
            dgvExpired.Columns("ItemID").Visible = False
            dgvExpired.Columns("ItemName").HeaderText = "Item"
            dgvExpired.Columns("ItemName").FillWeight = 160
            dgvExpired.Columns("ExpiryDate").HeaderText = "Expired on"
            dgvExpired.Columns("ExpiryDate").DefaultCellStyle.Format = "MMM d, yyyy"
            dgvExpired.Columns("Quantity").DefaultCellStyle.Format = "#,##0.##"
            dgvExpired.Columns("UnitName").HeaderText = "Unit"
            GridSearch.Filter(dgvExpired, txtSearch.Text)
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        GridSearch.Filter(dgvExpired, txtSearch.Text)
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If dgvExpired.SelectedRows.Count = 0 Then
            MessageBox.Show("Click an expired item first.", "Dental Clinic")
            Return
        End If
        Dim row As DataGridViewRow = dgvExpired.SelectedRows(0)
        If MessageBox.Show("Delete the expired stock of " & row.Cells("ItemName").Value.ToString() & "?", "Dental Clinic", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
        DeleteRow(row)
    End Sub

    Private Sub DeleteRow(ByVal row As DataGridViewRow)
        Try
            InventoryRepository.DeleteExpired(CInt(row.Cells("ItemID").Value), CDate(row.Cells("ExpiryDate").Value))
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
        LoadExpired()
    End Sub

    Private Sub dgvExpired_DataBindingComplete(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles dgvExpired.DataBindingComplete
        dgvExpired.ClearSelection()
    End Sub

End Class