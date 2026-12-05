Imports System.Data.SqlClient
Imports System.Globalization

' Admin only: sales (no code), coupons (a code to type) and stubs (printed, each with its own QR code).
Public Class DiscountsPage

    Private selectedId As Integer = 0

    Private Sub DiscountsPage_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        For minutes As Integer = 0 To 23 * 60 + 30 Step 30
            cboStartTime.Items.Add(TimeText(Date.Today.AddMinutes(minutes)))
            cboEndTime.Items.Add(TimeText(Date.Today.AddMinutes(minutes)))
        Next
        cboEndTime.Items.Add("11:59 PM")
        NumberBox.Allow(txtStubs, 0)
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
            dgvDiscounts.Columns("StubCount").Visible = False
            dgvDiscounts.Columns("Stubs").FillWeight = 130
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

    Private Function StubCount() As Integer
        Return CInt(Math.Min(NumberBox.Value(txtStubs), Integer.MaxValue))
    End Function

    ' Returns "" when the form can be saved, otherwise what to fix.
    Private Function FormProblem(ByVal startsAt As Date, ByVal endsAt As Date?) As String
        If txtName.Text.Trim() = "" Then Return "Please enter a name."
        If numPercent.Value <= 0 Then Return "Please enter the discount percent."
        If endsAt.HasValue AndAlso endsAt.Value <= startsAt Then Return "The end must be after the start."
        If StubCount() > 0 AndAlso txtCode.Text.Trim() <> "" Then Return "A discount with stubs has no code: each stub has its own. Clear the code, or set the stubs to 0."
        If StubCount() > StubRepository.MostStubs Then Return "At most " & StubRepository.MostStubs & " stubs per discount."
        If selectedId <> 0 Then
            Dim printed As Integer = StubRepository.HighestPrinted(selectedId)
            If StubCount() < printed Then Return "Stubs up to no. " & printed & " are already printed, so the number of stubs cannot be less than " & printed & "."
        End If
        Return ""
    End Function

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim startsAt As Date = Combine(dtpStart.Value, cboStartTime.Text)
        Dim endsAt As Date? = Nothing
        If cboExpiry.Text = "Ends on" Then endsAt = Combine(dtpEnd.Value, cboEndTime.Text)
        Try
            Dim problem As String = FormProblem(startsAt, endsAt)
            If problem <> "" Then
                MessageBox.Show(problem, "Dental Clinic")
                Return
            End If
            Dim id As Integer = DiscountRepository.Save(selectedId, txtName.Text.Trim(), txtCode.Text.Trim(), numPercent.Value, numMinimum.Value, startsAt, endsAt, cboStatus.Text = "Active")
            StubRepository.SetStubs(id, StubCount())
            ClearForm()
            LoadDiscounts()
            If StubRepository.GetStubs(id).Select("Status = 'Not printed'").Length > 0 AndAlso _
               MessageBox.Show("Saved. Print the stubs now?", "Dental Clinic", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then OpenStubs(id)
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub OpenStubs(ByVal id As Integer)
        Using form As New StubsForm()
            form.DiscountId = id
            form.ShowDialog()
        End Using
        LoadDiscounts()
    End Sub

    Private Sub btnStubs_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnStubs.Click
        If selectedId <> 0 Then OpenStubs(selectedId)
    End Sub

    ' What kind of discount the form makes, so a sale for everyone is never made by mistake.
    Private Sub ShowKind(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCode.TextChanged, txtStubs.TextChanged
        If StubCount() > 0 Then
            lblStubsNote.Text = "Stubs: each has its own QR code and works once."
        ElseIf txtCode.Text.Trim() <> "" Then
            lblStubsNote.Text = "Coupon: works when the code is typed."
        Else
            lblStubsNote.Text = "Sale: no code and no stubs, so it is for everyone."
        End If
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
        NumberBox.SetValue(txtStubs, CInt(row.Cells("StubCount").Value))
        btnStubs.Visible = (CInt(row.Cells("StubCount").Value) > 0)
        lblMode.Text = "Edit discount"
        btnSave.Text = "Save changes"
        Look.EditStyle(btnSave)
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
        txtStubs.Text = ""
        btnStubs.Visible = False
        ShowKind(Nothing, EventArgs.Empty)
        lblMode.Text = "Add a coupon or sale"
        btnSave.Text = "Add discount"
        Look.AddStyle(btnSave)
    End Sub

    Private Sub dgvDiscounts_DataBindingComplete(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles dgvDiscounts.DataBindingComplete
        dgvDiscounts.ClearSelection()
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        GridSearch.Filter(dgvDiscounts, txtSearch.Text)
    End Sub

End Class
