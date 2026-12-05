Imports System.Data.SqlClient

' Admin and staff: sell retail items over the counter, and look back at past sales. The buyer's name is not needed.
Public Class CounterPage

    Private ReadOnly OnColor As Color = Color.FromArgb(0, 120, 212)
    Private ReadOnly OffColor As Color = Color.FromArgb(76, 99, 122)

    Private cart As New DataTable()
    Private pastSaleId As Integer = 0

    Private Sub CounterPage_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        cart.Columns.Add("ItemID", GetType(Integer))
        cart.Columns.Add("ItemName", GetType(String))
        cart.Columns.Add("UnitName", GetType(String))
        cart.Columns.Add("Price", GetType(Decimal))
        cart.Columns.Add("Quantity", GetType(Decimal))
        cart.Columns.Add("Amount", GetType(Decimal))
        Try
            cboDiscount.DisplayMember = "Label"
            cboDiscount.ValueMember = "Choice"
            cboDiscount.DataSource = DiscountRepository.GetChoices()
        Catch ex As SqlException
            Db.ShowError(ex)
            Return
        End Try
        ClearSale()
        ShowView() ' this also loads the list
    End Sub

    ' The switch at the top: a new sale, or past sales.
    Private Sub tglPast_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tglPast.CheckedChanged
        ShowView()
    End Sub

    Private Sub lblNew_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblNew.Click
        tglPast.Checked = False
    End Sub

    Private Sub lblPast_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblPast.Click
        tglPast.Checked = True
    End Sub

    ' The sale being made stays in place while past sales are shown.
    Private Sub ShowView()
        Dim past As Boolean = tglPast.Checked
        lblNew.ForeColor = If(past, OffColor, OnColor)
        lblPast.ForeColor = If(past, OnColor, OffColor)
        For Each control As Control In New Control() {btnRemove, btnClear, cboDiscount, numCash, lblChange, btnPay}
            control.Visible = Not past
        Next
        btnReceipt.Visible = past
        If past Then
            ClearPastSale()
        Else
            ShowCart()
        End If
        LoadList()
    End Sub

    Private Sub LoadList()
        Try
            dgvItems.DataSource = Nothing
            If Not tglPast.Checked Then
                lblHint.Text = "Click an item to add it"
                dgvItems.DataSource = SalesRepository.GetItems()
                dgvItems.Columns("ItemID").Visible = False
                dgvItems.Columns("ItemName").HeaderText = "Item"
                dgvItems.Columns("ItemName").FillWeight = 170
                dgvItems.Columns("Price").DefaultCellStyle.Format = PesoFormat
                dgvItems.Columns("Stock").DefaultCellStyle.Format = "#,##0.##"
                dgvItems.Columns("Stock").FillWeight = 70
                dgvItems.Columns("UnitName").HeaderText = "Unit"
                dgvItems.Columns("UnitName").FillWeight = 70
            Else
                lblHint.Text = "Click a sale to see what was sold"
                dgvItems.DataSource = SalesRepository.GetPast()
                dgvItems.Columns("SaleID").HeaderText = "No."
                dgvItems.Columns("SaleID").FillWeight = 50
                dgvItems.Columns("SoldAt").HeaderText = "Date"
                dgvItems.Columns("SoldAt").DefaultCellStyle.Format = "MMM d, yyyy h:mm tt"
                dgvItems.Columns("SoldAt").FillWeight = 160
                dgvItems.Columns("DiscountKind").HeaderText = "Discount"
                dgvItems.Columns("Total").DefaultCellStyle.Format = PesoFormat
            End If
            GridSearch.Filter(dgvItems, txtSearch.Text)
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
        numQuantity.Visible = Not tglPast.Checked
        lblQuantity.Visible = numQuantity.Visible
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        GridSearch.Filter(dgvItems, txtSearch.Text)
    End Sub

    Private Sub dgvItems_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvItems.CellClick
        If e.RowIndex < 0 Then Return
        If tglPast.Checked Then
            ShowPastSale(CInt(dgvItems.Rows(e.RowIndex).Cells("SaleID").Value))
        Else
            AddToCart(dgvItems.Rows(e.RowIndex))
        End If
    End Sub

    Private Sub ShowCart()
        dgvCart.DataSource = cart
        SetupCartColumns()
        lblMode.Text = "This sale"
        lblDiscount.Text = "Discount (one per sale)"
        lblCash.Text = "Cash received"
        ShowReferenceBox()
        UpdateTotals()
    End Sub

    ' Used for the sale being made and for past sales.
    Private Sub SetupCartColumns()
        For Each name As String In New String() {"ItemID", "UnitName", "Price"}
            If dgvCart.Columns.Contains(name) Then dgvCart.Columns(name).Visible = False
        Next
        If Not dgvCart.Columns.Contains("ItemName") Then Return
        dgvCart.Columns("ItemName").HeaderText = "Item"
        dgvCart.Columns("ItemName").FillWeight = 170
        dgvCart.Columns("Quantity").HeaderText = "Qty"
        dgvCart.Columns("Quantity").FillWeight = 55
        dgvCart.Columns("Quantity").DefaultCellStyle.Format = "#,##0.##"
        dgvCart.Columns("Amount").DefaultCellStyle.Format = PesoFormat
    End Sub

    Private Sub ClearPastSale()
        pastSaleId = 0
        dgvCart.DataSource = Nothing
        lblMode.Text = "Click a past sale to see it"
        For Each label As Label In New Label() {lblDiscount, lblReference, lblSubtotal, lblLess, lblTotal, lblCash}
            label.Text = ""
        Next
        lblReference.Visible = False
        txtReference.Visible = False
        btnReceipt.Enabled = False
    End Sub

    ' What was sold, the discount and the cash. Nothing can be changed.
    Private Sub ShowPastSale(ByVal saleId As Integer)
        Try
            Dim sale As DataRow = SalesRepository.GetSale(saleId)
            dgvCart.DataSource = SalesRepository.GetSaleItems(saleId)
            SetupCartColumns()
            lblMode.Text = "Sale no. " & saleId.ToString("000000")
            lblDiscount.Text = "Sold " & CDate(sale("SoldAt")).ToString("MMM d, yyyy h:mm tt") & vbCrLf & "by " & sale("Cashier").ToString()
            lblSubtotal.Text = "Subtotal: " & Peso(CDec(sale("Subtotal")))
            Dim kind As String = sale("DiscountKind").ToString()
            lblLess.Text = DiscountRepository.Describe(kind, CDec(sale("DiscountPercent")), sale("Reference").ToString()) & _
                If(kind = "None", "", ": " & Peso(CDec(sale("DiscountAmount"))))
            lblTotal.Text = "Total: " & Peso(CDec(sale("Total")))
            lblCash.Text = "Cash " & Peso(CDec(sale("Cash"))) & ",  change " & Peso(CDec(sale("Cash")) - CDec(sale("Total")))
            pastSaleId = saleId
            btnReceipt.Enabled = True
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnReceipt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReceipt.Click
        ShowReceipt(pastSaleId)
    End Sub

    ' Clicking the same item again adds more of it.
    Private Sub AddToCart(ByVal row As DataGridViewRow)
        If numQuantity.Value <= 0 Then Return
        Dim line As DataRow = Nothing
        For Each existing As DataRow In cart.Rows
            If CInt(existing("ItemID")) = CInt(row.Cells("ItemID").Value) Then line = existing
        Next
        Dim quantity As Decimal = numQuantity.Value
        If line IsNot Nothing Then quantity += CDec(line("Quantity"))
        If quantity > CDec(row.Cells("Stock").Value) Then
            lblHint.Text = "Not enough stock: " & CDec(row.Cells("Stock").Value).ToString("#,##0.##") & " left"
            Return
        End If

        If line Is Nothing Then line = cart.Rows.Add(row.Cells("ItemID").Value, row.Cells("ItemName").Value, row.Cells("UnitName").Value, row.Cells("Price").Value, 0D, 0D)
        line("Quantity") = quantity
        line("Amount") = Math.Round(quantity * CDec(line("Price")), 2, MidpointRounding.AwayFromZero)
        lblHint.Text = "Click an item to add it"
        numQuantity.Value = 1
        UpdateTotals()
    End Sub

    Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click
        If dgvCart.SelectedRows.Count = 0 Then
            MessageBox.Show("Click an item in the sale first.", "Dental Clinic")
            Return
        End If
        cart.Rows.Remove(CType(dgvCart.SelectedRows(0).DataBoundItem, DataRowView).Row)
        UpdateTotals()
    End Sub

    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        ClearSale()
    End Sub

    Private Sub ClearSale()
        cart.Rows.Clear()
        cboDiscount.SelectedIndex = 0
        txtReference.Text = ""
        numCash.Value = 0
        numQuantity.Value = 1
        UpdateTotals()
    End Sub

    Private Sub cboDiscount_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboDiscount.SelectedIndexChanged
        txtReference.Text = ""
        ShowReferenceBox()
        UpdateTotals()
    End Sub

    ' Senior, PWD and coupons need an ID number or code.
    Private Sub ShowReferenceBox()
        Dim choice As String = DiscountChoice()
        lblReference.Text = If(choice = "Coupon", "Scan the stub or type the coupon code", choice & " ID number")
        lblReference.Visible = (choice = "Senior" OrElse choice = "PWD" OrElse choice = "Coupon")
        txtReference.Visible = lblReference.Visible
        If choice = "Coupon" AndAlso txtReference.CanFocus Then txtReference.Focus() ' a USB scanner types the stub's code here
    End Sub

    Private Sub Totals_Changed(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtReference.TextChanged, numCash.ValueChanged
        UpdateTotals()
    End Sub

    Private Function DiscountChoice() As String
        If TypeOf cboDiscount.SelectedValue Is String Then Return CStr(cboDiscount.SelectedValue)
        Return "None"
    End Function

    ' The buyer is not a patient record, so staff check the age on the Senior ID.
    Private Function CurrentDiscount() As Discount
        Return DiscountRepository.Check(DiscountChoice(), txtReference.Text.Trim(), SalesRepository.SumOf(cart), New Date(1900, 1, 1))
    End Function

    Private Sub UpdateTotals()
        If cart.Columns.Count = 0 OrElse tglPast.Checked Then Return ' still loading, or showing a past sale
        Dim subtotal As Decimal = SalesRepository.SumOf(cart)
        Dim discount As New Discount()
        Try
            If cart.Rows.Count > 0 Then discount = CurrentDiscount()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
        Dim total As Decimal = subtotal - discount.AmountFor(subtotal)
        lblSubtotal.Text = "Subtotal: " & Peso(subtotal)
        lblLess.Text = If(discount.Problem <> "", discount.Problem, "Discount: " & Peso(discount.AmountFor(subtotal)))
        lblTotal.Text = "Total: " & Peso(total)
        lblChange.Text = "Change: " & Peso(Math.Max(0, numCash.Value - total))
        btnPay.Enabled = (cart.Rows.Count > 0)
        btnRemove.Enabled = btnPay.Enabled
    End Sub

    Private Function PayProblem(ByVal discount As Discount) As String
        Dim subtotal As Decimal = SalesRepository.SumOf(cart)
        If discount.Kind = "Senior" AndAlso discount.Reference = "" Then Return "Enter the Senior ID number."
        If discount.Problem <> "" Then Return discount.Problem
        If numCash.Value < subtotal - discount.AmountFor(subtotal) Then Return "The cash received is less than the total."
        Return ""
    End Function

    Private Sub btnPay_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPay.Click
        Try
            Dim discount As Discount = CurrentDiscount()
            If PayProblem(discount) <> "" Then
                MessageBox.Show(PayProblem(discount), "Dental Clinic")
            Else
                ShowReceipt(Sell(discount))
            End If
        Catch ex As SqlException
            Db.ShowError(ex)
            LoadList()
        End Try
    End Sub

    Private Function Sell(ByVal discount As Discount) As Integer
        Dim saleId As Integer = SalesRepository.Sell(cart, discount, numCash.Value)
        ClearSale()
        LoadList()
        CType(Me.FindForm(), Form1).ShowStockAlerts()
        Return saleId
    End Function

    Private Sub ShowReceipt(ByVal saleId As Integer)
        Using form As New ReceiptForm()
            form.SaleId = saleId
            form.ShowDialog()
        End Using
    End Sub

    Private Sub Grids_DataBindingComplete(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles dgvItems.DataBindingComplete, dgvCart.DataBindingComplete
        CType(sender, DataGridView).ClearSelection()
    End Sub

End Class
