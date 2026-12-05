Imports System.Data.SqlClient

' Adds an inventory item, or changes the one in Item.
Public Class ItemForm

    Public Item As DataRow ' Nothing adds a new item

    Private Sub ItemForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        NumberBox.Allow(txtPrice, 2)
        NumberBox.Allow(txtLow, 2)
        Look.AddStyle(btnNewUnit, True)
        Try
            LoadUnits()
        Catch ex As SqlException
            Db.ShowError(ex)
            btnSave.Enabled = False
            Return
        End Try
        cboType.SelectedItem = "Consumable"
        If Item Is Nothing Then
            Look.AddStyle(btnSave)
            Return
        End If
        lblTitle.Text = "Edit item"
        btnSave.Text = "Save changes"
        Look.EditStyle(btnSave)
        txtName.Text = Item("ItemName").ToString()
        cboUnit.SelectedValue = Item("UnitID")
        cboType.SelectedItem = Item("ItemType").ToString()
        txtLocation.Text = Item("Location").ToString()
        NumberBox.SetValue(txtPrice, CDec(Item("Price")), "0.00")
        NumberBox.SetValue(txtLow, CDec(Item("LowStockLevel")))
    End Sub

    Private Sub LoadUnits()
        cboUnit.DisplayMember = "UnitName"
        cboUnit.ValueMember = "UnitID"
        cboUnit.DataSource = InventoryRepository.GetUnits()
    End Sub

    ' Only retail items are sold, so only they have a price.
    Private Sub cboType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboType.SelectedIndexChanged
        txtPrice.Enabled = (cboType.Text = "Retail")
        If Not txtPrice.Enabled Then txtPrice.Text = ""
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

    ' Returns "" when everything is filled in correctly, otherwise what to fix.
    Private Function FormProblem() As String
        If txtName.Text.Trim() = "" Then Return "Please enter the item name."
        Dim price As String = NumberBox.Problem(txtPrice, "selling price", cboType.Text = "Retail")
        If price <> "" Then Return price
        Return NumberBox.Problem(txtLow, "low stock alert level", False)
    End Function

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If FormProblem() <> "" Then
            MessageBox.Show(FormProblem(), "Dental Clinic")
            Return
        End If
        Try
            InventoryRepository.SaveItem(If(Item Is Nothing, 0, CInt(Item("ItemID"))), txtName.Text.Trim(), CInt(cboUnit.SelectedValue), NumberBox.Value(txtLow), _
                                         cboType.Text, txtLocation.Text.Trim().ToUpper(), NumberBox.Value(txtPrice))
            DialogResult = DialogResult.OK
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        DialogResult = DialogResult.Cancel
    End Sub

End Class
