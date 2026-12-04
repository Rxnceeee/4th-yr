Imports System.Data.SqlClient

' Admin and staff: inventory items and their alerts.
Public Class InventoryPage

    Private selectedId As Integer = 0

    Private Sub InventoryPage_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            LoadUnits()
        Catch ex As SqlException
            Db.ShowError(ex)
            Return
        End Try
        ClearForm()
        LoadItems()
    End Sub

    Private Sub LoadUnits()
        cboUnit.DisplayMember = "UnitName"
        cboUnit.ValueMember = "UnitID"
        cboUnit.DataSource = InventoryRepository.GetUnits()
    End Sub

    Private Sub LoadItems()
        Try
            Dim items As DataTable = InventoryRepository.GetItems(txtSearch.Text.Trim())
            dgvItems.DataSource = items
            For Each name As String In New String() {"ItemID", "UnitID", "LowStockLevel", "Price", "IsLow", "IsSoon", "IsExpired"}
                dgvItems.Columns(name).Visible = False
            Next
            dgvItems.Columns("ItemName").HeaderText = "Item"
            dgvItems.Columns("ItemName").FillWeight = 130
            dgvItems.Columns("ItemType").HeaderText = "Type"
            dgvItems.Columns("Stock").DefaultCellStyle.Format = "#,##0.##"
            dgvItems.Columns("Stock").FillWeight = 60
            dgvItems.Columns("UnitName").HeaderText = "Unit"
            dgvItems.Columns("UnitName").FillWeight = 60
            dgvItems.Columns("NextExpiry").HeaderText = "Next expiry"
            dgvItems.Columns("NextExpiry").DefaultCellStyle.Format = "MMM d, yyyy"
            dgvItems.Columns("Status").FillWeight = 150
            dgvItems.Columns("Status").DefaultCellStyle.WrapMode = DataGridViewTriState.True
            dgvItems.Columns("Status").DefaultCellStyle.Padding = New Padding(0, 8, 0, 8)
            If txtSearch.Text.Trim() = "" Then
                lblLowValue.Text = items.Select("IsLow = 1").Length.ToString()
                lblSoonValue.Text = items.Select("IsSoon = 1").Length.ToString()
                lblExpiredValue.Text = items.Select("IsExpired = 1").Length.ToString()
            End If
            CType(Me.FindForm(), Form1).ShowStockAlerts()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        ClearForm()
        LoadItems()
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If txtName.Text.Trim() = "" Then
            MessageBox.Show("Please enter the item name.", "Dental Clinic")
            Return
        End If
        If cboType.Text = "Retail" AndAlso numPrice.Value <= 0 Then
            MessageBox.Show("Please enter the selling price.", "Dental Clinic")
            Return
        End If
        Try
            InventoryRepository.SaveItem(selectedId, txtName.Text.Trim(), CInt(cboUnit.SelectedValue), numLow.Value, _
                                         cboType.Text, txtLocation.Text.Trim().ToUpper(), numPrice.Value)
            ClearForm()
            LoadItems()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    ' Only retail items are sold, so only they have a price.
    Private Sub cboType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboType.SelectedIndexChanged
        numPrice.Enabled = (cboType.Text = "Retail")
        If Not numPrice.Enabled Then numPrice.Value = 0
    End Sub

    Private Sub btnNewUnit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNewUnit.Click
        Dim name As String = InputBox("Name of the new unit, for example: box", "Dental Clinic").Trim()
        If name <> "" Then AddUnit(name)
    End Sub

    Private Sub AddUnit(ByVal name As String)
        Try
            InventoryRepository.AddUnit(name.Substring(0, Math.Min(name.Length, 20)))
            LoadUnits()
            cboUnit.SelectedIndex = cboUnit.FindStringExact(name)
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnStock_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnStock.Click
        Using form As New StockForm()
            form.ItemId = selectedId
            form.ItemName = txtName.Text
            form.UnitName = cboUnit.Text
            form.ShowDialog()
        End Using
        ClearForm()
        LoadItems()
    End Sub

    Private Sub btnExpired_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExpired.Click
        Using form As New ExpiredForm()
            form.ShowDialog()
        End Using
        ClearForm()
        LoadItems()
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MessageBox.Show("Delete " & txtName.Text & "?", "Dental Clinic", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
        Try
            InventoryRepository.DeleteItem(selectedId)
            ClearForm()
            LoadItems()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

    ' Click a row to edit that item or change its stock.
    Private Sub dgvItems_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvItems.CellClick
        If e.RowIndex >= 0 Then EditRow(dgvItems.Rows(e.RowIndex))
    End Sub

    Private Sub EditRow(ByVal row As DataGridViewRow)
        selectedId = CInt(row.Cells("ItemID").Value)
        txtName.Text = row.Cells("ItemName").Value.ToString()
        cboUnit.SelectedValue = row.Cells("UnitID").Value
        numLow.Value = CDec(row.Cells("LowStockLevel").Value)
        cboType.SelectedItem = row.Cells("ItemType").Value.ToString()
        txtLocation.Text = row.Cells("Location").Value.ToString()
        numPrice.Value = CDec(row.Cells("Price").Value)
        lblMode.Text = "Edit item"
        btnSave.Text = "Save changes"
        btnStock.Enabled = True
        btnDelete.Enabled = True
    End Sub

    Private Sub ClearForm()
        selectedId = 0
        txtName.Text = ""
        numLow.Value = 0
        cboType.SelectedItem = "Consumable"
        txtLocation.Text = ""
        numPrice.Value = 0
        lblMode.Text = "Add an item"
        btnSave.Text = "Add item"
        btnStock.Enabled = False
        btnDelete.Enabled = False
        dgvItems.ClearSelection()
    End Sub

    ' Shows alerts in red.
    Private Sub dgvItems_CellFormatting(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellFormattingEventArgs) Handles dgvItems.CellFormatting
        If dgvItems.Columns(e.ColumnIndex).Name = "Status" AndAlso e.Value.ToString() <> "OK" Then
            e.CellStyle.ForeColor = Color.FromArgb(200, 60, 60)
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor
        End If
    End Sub

    Private Sub dgvItems_DataBindingComplete(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles dgvItems.DataBindingComplete
        dgvItems.ClearSelection()
    End Sub

End Class
