Imports System.Data.SqlClient
Imports System.Globalization

' Admin only: coupons (with a code) and sales (without a code).
Public Class DiscountsPage

    Private selectedId As Integer = 0

    Private Sub DiscountsPage_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        For minutes As Integer = 0 To 23 * 60 + 30 Step 30
            cboStartTime.Items.Add(TimeText(Date.Today.AddMinutes(minutes)))
            cboEndTime.Items.Add(TimeText(Date.Today.AddMinutes(minutes)))
        Next
        cboEndTime.Items.Add("11:59 PM")
        ClearForm()
        LoadDiscounts()
    End Sub

    Private Function TimeText(ByVal value As Date) As String
        Return value.ToString("h:mm tt", CultureInfo.InvariantCulture)
    End Function

    Private Function Combine(ByVal day As Date, ByVal time As String) As Date
        Return day.Date.Add(Date.ParseExact(time, "h:mm tt", CultureInfo.InvariantCulture).TimeOfDay)
    End Function

    Private Sub LoadDiscounts()
        Try
            dgvDiscounts.DataSource = DiscountRepository.GetAll()
            dgvDiscounts.Columns("DiscountID").Visible = False
            dgvDiscounts.Columns("DiscountName").HeaderText = "Name"
            dgvDiscounts.Columns("DiscountPercent").HeaderText = "%"
            dgvDiscounts.Columns("DiscountPercent").DefaultCellStyle.Format = "0.##"
            dgvDiscounts.Columns("DiscountPercent").FillWeight = 45
            dgvDiscounts.Columns("MinimumSpend").HeaderText = "Minimum"
            dgvDiscounts.Columns("MinimumSpend").DefaultCellStyle.Format = PesoFormat
            dgvDiscounts.Columns("StartsAt").HeaderText = "Starts"
            dgvDiscounts.Columns("EndsAt").HeaderText = "Ends"
            dgvDiscounts.Columns("EndsAt").DefaultCellStyle.NullValue = "No expiry"
            For Each name As String In New String() {"StartsAt", "EndsAt"}
                dgvDiscounts.Columns(name).DefaultCellStyle.Format = "MMM d, yyyy h:mm tt"
            Next
            dgvDiscounts.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            dgvDiscounts.Columns("DiscountName").DefaultCellStyle.Padding = New Padding(0, 8, 0, 8)
            GridSearch.Filter(dgvDiscounts, txtSearch.Text)
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim startsAt As Date = Combine(dtpStart.Value, cboStartTime.Text)
        Dim endsAt As Date? = Nothing
        If cboExpiry.Text = "Ends on" Then endsAt = Combine(dtpEnd.Value, cboEndTime.Text)

        Dim problem As String = ""
        If txtName.Text.Trim() = "" Then
            problem = "Please enter a name."
        ElseIf numPercent.Value <= 0 Then
            problem = "Please enter the discount percent."
        ElseIf endsAt.HasValue AndAlso endsAt.Value <= startsAt Then
            problem = "The end must be after the start."
        End If
        If problem <> "" Then
            MessageBox.Show(problem, "Dental Clinic")
            Return
        End If

        Try
            DiscountRepository.Save(selectedId, txtName.Text.Trim(), txtCode.Text.Trim(), numPercent.Value, numMinimum.Value, startsAt, endsAt, cboStatus.Text = "Active")
            ClearForm()
            LoadDiscounts()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub cboExpiry_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboExpiry.SelectedIndexChanged
        Dim hasEnd As Boolean = (cboExpiry.Text = "Ends on")
        lblEnd.Visible = hasEnd
        dtpEnd.Visible = hasEnd
        cboEndTime.Visible = hasEnd
    End Sub

    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

    ' Click a row to edit that discount.
    Private Sub dgvDiscounts_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvDiscounts.CellClick
        If e.RowIndex >= 0 Then EditRow(dgvDiscounts.Rows(e.RowIndex))
    End Sub

    Private Sub EditRow(ByVal row As DataGridViewRow)
        ClearForm()
        selectedId = CInt(row.Cells("DiscountID").Value)
        txtName.Text = row.Cells("DiscountName").Value.ToString()
        txtCode.Text = row.Cells("Code").Value.ToString()
        numPercent.Value = CDec(row.Cells("DiscountPercent").Value)
        numMinimum.Value = CDec(row.Cells("MinimumSpend").Value)
        dtpStart.Value = CDate(row.Cells("StartsAt").Value).Date
        cboStartTime.SelectedItem = TimeText(CDate(row.Cells("StartsAt").Value))
        If Not IsDBNull(row.Cells("EndsAt").Value) Then
            cboExpiry.SelectedItem = "Ends on"
            dtpEnd.Value = CDate(row.Cells("EndsAt").Value).Date
            cboEndTime.SelectedItem = TimeText(CDate(row.Cells("EndsAt").Value))
        End If
        cboStatus.SelectedItem = row.Cells("Status").Value.ToString()
        lblMode.Text = "Edit discount"
        btnSave.Text = "Save changes"
    End Sub

    Private Sub ClearForm()
        selectedId = 0
        txtName.Text = ""
        txtCode.Text = ""
        numPercent.Value = 0
        numMinimum.Value = 0
        dtpStart.Value = Date.Today
        cboStartTime.SelectedItem = "12:00 AM"
        cboExpiry.SelectedItem = "No expiry"
        dtpEnd.Value = Date.Today
        cboEndTime.SelectedItem = "11:59 PM"
        cboStatus.SelectedItem = "Active"
        lblMode.Text = "Add a coupon or sale"
        btnSave.Text = "Add discount"
    End Sub

    Private Sub dgvDiscounts_DataBindingComplete(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles dgvDiscounts.DataBindingComplete
        dgvDiscounts.ClearSelection()
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        GridSearch.Filter(dgvDiscounts, txtSearch.Text)
    End Sub

End Class
