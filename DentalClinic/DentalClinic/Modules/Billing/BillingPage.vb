Imports System.Data.SqlClient

' Admin and staff: bill the visits that were sent to billing, and look back at paid bills.
Public Class BillingPage

    Private Const VatLimit As Decimal = 3000000D ' yearly sales in pesos
    Private ReadOnly OnColor As Color = Color.FromArgb(0, 120, 212)
    Private ReadOnly OffColor As Color = Color.FromArgb(76, 99, 122)

    Private selectedId As Integer = 0 ' the visit being billed
    Private paidBillId As Integer = 0 ' the paid bill being shown
    Private birthDate As Date
    Private items As DataTable
    Private services As DataTable

    Private Sub BillingPage_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Look.AddStyle(btnAddItem, True)
        ClearBill()
        Try
            services = BillingRepository.GetServices()
            cboService.DisplayMember = "Label"
            cboService.ValueMember = "ServiceID"
            cboService.DataSource = services
            cboDiscount.DisplayMember = "Label"
            cboDiscount.ValueMember = "Choice"
            cboDiscount.DataSource = DiscountRepository.GetChoices()
        Catch ex As SqlException
            Db.ShowError(ex)
            Return
        End Try
        ShowView() ' this also loads the list
    End Sub

    ' The switch at the top: bills to pay, or bills already paid.
    Private Sub tglPaid_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tglPaid.CheckedChanged
        ShowView()
    End Sub

    Private Sub lblUnpaid_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblUnpaid.Click
        tglPaid.Checked = False
    End Sub

    Private Sub lblPaid_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblPaid.Click
        tglPaid.Checked = True
    End Sub

    Private Sub ShowView()
        Dim paid As Boolean = tglPaid.Checked
        lblUnpaid.ForeColor = If(paid, OffColor, OnColor)
        lblPaid.ForeColor = If(paid, OnColor, OffColor)
        cboService.Visible = Not paid AndAlso VisitRepository.CanAdd("For billing")
        btnAddItem.Visible = cboService.Visible
        cboDiscount.Visible = Not paid
        btnPay.Visible = Not paid
        btnReceipt.Visible = paid
        LoadList()
    End Sub

    Private Sub LoadList()
        ClearBill()
        Try
            dgvBills.DataSource = Nothing
            If Not tglPaid.Checked Then
                dgvBills.DataSource = BillingRepository.GetUnpaid()
                For Each name As String In New String() {"QueueID", "BirthDate"}
                    dgvBills.Columns(name).Visible = False
                Next
                dgvBills.Columns("QueueDate").HeaderText = "Date"
                dgvBills.Columns("QueueDate").DefaultCellStyle.Format = "MMM d, yyyy"
                dgvBills.Columns("QueueNumber").HeaderText = "No."
                dgvBills.Columns("QueueNumber").FillWeight = 40
                dgvBills.Columns("ServiceName").HeaderText = "Service"
            Else
                dgvBills.DataSource = BillingRepository.GetPaid()
                dgvBills.Columns("BillID").HeaderText = "Bill"
                dgvBills.Columns("BillID").FillWeight = 45
                dgvBills.Columns("PaidAt").HeaderText = "Paid"
                dgvBills.Columns("PaidAt").DefaultCellStyle.Format = "MMM d, yyyy"
                dgvBills.Columns("Subtotal").Visible = False
                dgvBills.Columns("DiscountKind").HeaderText = "Discount"
                dgvBills.Columns("DiscountAmount").HeaderText = "Less"
                dgvBills.Columns("DiscountAmount").DefaultCellStyle.Format = PesoFormat
                dgvBills.Columns("Total").DefaultCellStyle.Format = PesoFormat
            End If
            dgvBills.Columns("FullName").HeaderText = "Patient"
            GridSearch.Filter(dgvBills, txtSearch.Text)
            If CurrentRole = "Admin" Then ShowVatStatus()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    ' The clinic is VAT-exempt while its yearly sales are below the limit.
    Private Sub ShowVatStatus()
        Dim sales As Decimal = BillingRepository.GetYearSales()
        lblVat.Text = If(sales < VatLimit, "VAT-exempt", "VAT LIMIT REACHED - ask your accountant") & vbCrLf & _
            "Last 12 months: " & Peso(sales) & " of " & Peso(VatLimit)
    End Sub

    Private Sub dgvBills_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvBills.CellClick
        If e.RowIndex < 0 Then Return
        If tglPaid.Checked Then
            ShowPaidBill(dgvBills.Rows(e.RowIndex))
        Else
            SelectRow(dgvBills.Rows(e.RowIndex))
        End If
    End Sub

    ' Shows the patient's bill. The senior discount is chosen by itself at age 60 and up.
    Private Sub SelectRow(ByVal row As DataGridViewRow)
        ClearBill()
        selectedId = CInt(row.Cells("QueueID").Value)
        birthDate = CDate(row.Cells("BirthDate").Value)
        lblMode.Text = row.Cells("FullName").Value.ToString()
        btnAddItem.Enabled = True
        btnPay.Enabled = True
        If DiscountRepository.IsSenior(birthDate) Then cboDiscount.SelectedValue = "Senior"
        Try
            LoadItems()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    ' The services availed on a paid bill. Nothing can be changed.
    Private Sub ShowPaidBill(ByVal row As DataGridViewRow)
        Try
            Dim billId As Integer = CInt(row.Cells("BillID").Value)
            Dim bill As DataRow = BillingRepository.GetBill(billId)
            paidBillId = billId
            btnReceipt.Enabled = True
            items = BillingRepository.GetBillItems(billId)
            ShowItems()
            lblMode.Text = bill("FullName").ToString()
            lblDiscount.Text = "Bill no. " & billId & ", paid " & CDate(bill("PaidAt")).ToString("MMM d, yyyy h:mm tt") & vbCrLf & "by " & bill("PaidBy").ToString() & _
                If(IsDBNull(bill("Cash")), "", vbCrLf & "Cash " & Peso(CDec(bill("Cash"))) & ",  change " & Peso(CDec(bill("Cash")) - CDec(bill("Total"))))
            lblSubtotal.Text = "Subtotal: " & Peso(CDec(bill("Subtotal")))
            Dim kind As String = bill("DiscountKind").ToString()
            lblLess.Text = DiscountRepository.Describe(kind, CDec(bill("DiscountPercent")), bill("Reference").ToString()) & _
                If(kind = "None", "", ": " & Peso(CDec(bill("DiscountAmount"))))
            lblTotal.Text = "Total: " & Peso(CDec(bill("Total")))
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub LoadItems()
        items.Rows.Clear()
        For Each row As DataRow In VisitRepository.GetItems(selectedId).Rows
            items.Rows.Add(row("ServiceID"), row("ServiceName"), row("Price"))
        Next
        UpdateTotals()
    End Sub

    Private Sub ShowItems()
        dgvItems.DataSource = items
        dgvItems.Columns("ServiceID").Visible = False
        dgvItems.Columns("ServiceName").HeaderText = "Service"
        dgvItems.Columns("Price").DefaultCellStyle.Format = PesoFormat
    End Sub

    Private Sub ClearBill()
        selectedId = 0
        paidBillId = 0
        btnReceipt.Enabled = False
        items = New DataTable()
        items.Columns.Add("ServiceID", GetType(Integer))
        items.Columns.Add("ServiceName", GetType(String))
        items.Columns.Add("Price", GetType(Decimal))
        ShowItems()
        lblMode.Text = If(tglPaid.Checked, "Click a paid bill to see its services", "Click a patient to bill")
        lblDiscount.Text = If(tglPaid.Checked, "", "Discount (one per bill)")
        txtReference.Text = ""
        If cboDiscount.Items.Count > 0 Then cboDiscount.SelectedIndex = 0
        btnAddItem.Enabled = False
        btnPay.Enabled = False
        UpdateTotals()
        If tglPaid.Checked Then
            lblSubtotal.Text = ""
            lblLess.Text = ""
            lblTotal.Text = ""
        End If
    End Sub

    ' Services stay on the bill once they are added, so ask first.
    Private Sub btnAddItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddItem.Click
        If MessageBox.Show("Add this to the bill of " & lblMode.Text & "?" & vbCrLf & cboService.Text & vbCrLf & vbCrLf & "It cannot be removed afterwards.", "Dental Clinic", _
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then AddService()
    End Sub

    Private Sub AddService()
        Try
            VisitRepository.AddService(selectedId, "For billing", CInt(cboService.SelectedValue))
            LoadItems()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub cboDiscount_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboDiscount.SelectedIndexChanged
        txtReference.Text = ""
        Dim choice As String = DiscountChoice()
        lblReference.Text = If(choice = "Coupon", "Scan the stub or type the coupon code", choice & " ID number")
        lblReference.Visible = (choice = "Senior" OrElse choice = "PWD" OrElse choice = "Coupon")
        txtReference.Visible = lblReference.Visible
        If choice = "Coupon" AndAlso txtReference.CanFocus Then txtReference.Focus() ' a USB scanner types the stub's code here
        UpdateTotals()
    End Sub

    Private Sub txtReference_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtReference.TextChanged
        UpdateTotals()
    End Sub

    Private Function DiscountChoice() As String
        If TypeOf cboDiscount.SelectedValue Is String Then Return CStr(cboDiscount.SelectedValue)
        Return "None"
    End Function

    Private Function CurrentDiscount() As Discount
        Return DiscountRepository.Check(DiscountChoice(), txtReference.Text.Trim(), BillingRepository.SumOf(items), birthDate)
    End Function

    Private Sub UpdateTotals()
        Dim subtotal As Decimal = BillingRepository.SumOf(items)
        Dim discount As New Discount()
        Try
            If selectedId <> 0 Then discount = CurrentDiscount()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
        lblSubtotal.Text = "Subtotal: " & Peso(subtotal)
        lblLess.Text = If(discount.Problem <> "", discount.Problem, "Discount: " & Peso(discount.AmountFor(subtotal)))
        lblTotal.Text = "Total: " & Peso(subtotal - discount.AmountFor(subtotal))
    End Sub

    Private Sub btnPay_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPay.Click
        Try
            LoadItems() ' includes services just added on another PC
            Dim discount As Discount = CurrentDiscount()
            If PayProblem(discount) <> "" Then
                MessageBox.Show(PayProblem(discount), "Dental Clinic")
                Return
            End If
            Dim subtotal As Decimal = BillingRepository.SumOf(items)
            Dim cash As Decimal
            Using form As New PaymentForm()
                form.PatientName = lblMode.Text
                form.AmountDue = subtotal - discount.AmountFor(subtotal)
                If form.ShowDialog() <> DialogResult.OK Then Return
                cash = form.Cash
            End Using
            ShowReceipt(Pay(discount, cash))
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Function PayProblem(ByVal discount As Discount) As String
        If discount.Kind = "Senior" AndAlso discount.Reference = "" Then Return "Enter the Senior ID number."
        Return discount.Problem
    End Function

    ' Saves the bill and returns its number.
    Private Function Pay(ByVal discount As Discount, ByVal cash As Decimal) As Integer
        Dim billId As Integer = BillingRepository.Pay(selectedId, items, discount, cash)
        LoadList()
        Return billId
    End Function

    Private Sub btnReceipt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReceipt.Click
        If paidBillId <> 0 Then ShowReceipt(paidBillId)
    End Sub

    Private Sub ShowReceipt(ByVal billId As Integer)
        Using form As New ReceiptForm()
            form.BillId = billId
            form.ShowDialog()
        End Using
    End Sub

    Private Sub Grids_DataBindingComplete(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles dgvBills.DataBindingComplete, dgvItems.DataBindingComplete
        CType(sender, DataGridView).ClearSelection()
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        GridSearch.Filter(dgvBills, txtSearch.Text)
    End Sub

End Class
