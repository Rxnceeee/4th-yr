Imports System.Data.SqlClient
Imports System.Drawing.Printing

' Admin: the stubs of one discount. Prints the stubs not printed yet, 10 on a page.
' A printed stub is never printed again, and a used stub is refused at Billing and Counter sales.
Public Class StubsForm

    Public DiscountId As Integer
    Private discount As DataRow
    Private stubs As DataTable
    Private printing As DataTable ' the stubs being sent to the printer
    Private nextStub As Integer

    Private Sub StubsForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        NumberBox.Allow(txtCount, 0)
        LoadStubs()
    End Sub

    Private Function NotPrinted() As Integer
        Return stubs.Select("Status = 'Not printed'").Length
    End Function

    Private Sub LoadStubs()
        Try
            discount = StubRepository.GetDiscount(DiscountId)
            stubs = StubRepository.GetStubs(DiscountId)
        Catch ex As SqlException
            Db.ShowError(ex)
            btnPrint.Enabled = False
            Return
        End Try
        lblTitle.Text = discount("DiscountName").ToString()
        Dim used As Integer = stubs.Select("Status = 'Used'").Length
        lblCounts.Text = stubs.Rows.Count & " stubs:  " & (stubs.Rows.Count - NotPrinted()) & " printed (" & used & " used),  " & NotPrinted() & " not printed yet"
        dgvStubs.DataSource = stubs
        dgvStubs.Columns("StubID").Visible = False
        dgvStubs.Columns("StubNo").HeaderText = "No."
        dgvStubs.Columns("StubNo").FillWeight = 38
        dgvStubs.Columns("StubCode").HeaderText = "Code"
        dgvStubs.Columns("StubCode").FillWeight = 92
        dgvStubs.Columns("Status").FillWeight = 82
        dgvStubs.Columns("PrintedAt").FillWeight = 100
        dgvStubs.Columns("PrintedBy").FillWeight = 90
        dgvStubs.Columns("UsedAt").FillWeight = 100
        dgvStubs.Columns("UsedOn").FillWeight = 80
        dgvStubs.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        dgvStubs.Columns("PrintedAt").HeaderText = "Printed"
        dgvStubs.Columns("PrintedBy").HeaderText = "By"
        dgvStubs.Columns("UsedAt").HeaderText = "Used"
        dgvStubs.Columns("UsedOn").HeaderText = "On"
        For Each name As String In New String() {"PrintedAt", "UsedAt"}
            dgvStubs.Columns(name).DefaultCellStyle.Format = "MMM d, yyyy h:mm tt"
        Next
        GridSearch.Filter(dgvStubs, txtSearch.Text)

        ' The preview shows the next stub to print, or the first one when all are printed.
        Dim shown As DataRow() = stubs.Select("Status = 'Not printed'", "StubNo")
        If shown.Length = 0 AndAlso stubs.Rows.Count > 0 Then shown = New DataRow() {stubs.Rows(0)}
        If picStub.Image IsNot Nothing Then picStub.Image.Dispose()
        picStub.Image = Nothing
        If shown.Length > 0 Then picStub.Image = StubPrinter.Preview(discount, CInt(shown(0)("StubNo")), shown(0)("StubCode").ToString(), stubs.Rows.Count)
        lblPreview.Text = If(NotPrinted() > 0, "Next stub to print", "All stubs are printed. A stub can be printed only once.")
        txtCount.Text = If(NotPrinted() > 0, NotPrinted().ToString(), "")
        txtCount.Enabled = (NotPrinted() > 0)
        btnPrint.Enabled = (NotPrinted() > 0)
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Dim count As Integer = CInt(NumberBox.Value(txtCount))
        If count < 1 OrElse count > NotPrinted() Then
            MessageBox.Show("Enter how many stubs to print, from 1 to " & NotPrinted() & ".", "Dental Clinic")
            Return
        End If
        If MessageBox.Show("Print " & count & " stub" & If(count = 1, "", "s") & " on " & Math.Ceiling(count / StubPrinter.PerPage) & " page(s)?" & vbCrLf & vbCrLf & _
                           "Check that the printer has paper. Printed stubs cannot be printed again.", "Dental Clinic", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Using dialog As New PrintDialog()
            dialog.UseEXDialog = True
            If dialog.ShowDialog() = DialogResult.OK Then PrintStubs(dialog.PrinterSettings, count)
        End Using
    End Sub

    ' Marks the stubs as printed first, so another PC cannot print the same ones, and gives them back if the printer refuses the job.
    Public Sub PrintStubs(ByVal settings As PrinterSettings, ByVal count As Integer)
        If Not settings.IsValid Then
            MessageBox.Show("That printer is not set up on this PC.", "Dental Clinic")
            Return
        End If
        Try
            printing = StubRepository.Claim(DiscountId, count)
        Catch ex As SqlException
            Db.ShowError(ex)
            Return
        End Try
        If printing.Rows.Count = 0 Then
            MessageBox.Show("These stubs were just printed on another PC.", "Dental Clinic")
            LoadStubs()
            Return
        End If
        Try
            Using document As New PrintDocument()
                document.PrinterSettings = settings
                document.DocumentName = "Discount stubs - " & discount("DiscountName").ToString()
                document.DefaultPageSettings.Margins = New Margins(40, 40, 40, 40)
                nextStub = 0
                AddHandler document.PrintPage, AddressOf PrintPage
                document.Print()
            End Using
        Catch ex As Exception
            If Not (TypeOf ex Is System.ComponentModel.Win32Exception OrElse TypeOf ex Is InvalidPrinterException) Then Throw
            Try
                StubRepository.Release(printing)
            Catch sqlProblem As SqlException
                Db.ShowError(sqlProblem)
            End Try
            MessageBox.Show("The stubs could not be printed, so they stay not printed:" & vbCrLf & ex.Message, "Dental Clinic")
        End Try
        LoadStubs()
    End Sub

    Private Sub PrintPage(ByVal sender As Object, ByVal e As PrintPageEventArgs)
        nextStub += StubPrinter.DrawPage(e.Graphics, e.MarginBounds, discount, printing, nextStub, stubs.Rows.Count)
        e.HasMorePages = (nextStub < printing.Rows.Count)
    End Sub

    ' Scan a stub here to see whether it was printed or used.
    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        GridSearch.Filter(dgvStubs, txtSearch.Text)
    End Sub

    Private Sub dgvStubs_DataBindingComplete(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles dgvStubs.DataBindingComplete
        dgvStubs.ClearSelection()
    End Sub

    Private Sub dgvStubs_CellFormatting(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellFormattingEventArgs) Handles dgvStubs.CellFormatting
        If e.RowIndex < 0 OrElse dgvStubs.Columns(e.ColumnIndex).Name <> "Status" Then Return
        Select Case CStr(e.Value)
            Case "Used" : e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14)
            Case "Printed" : e.CellStyle.ForeColor = Color.FromArgb(21, 128, 61)
            Case Else : e.CellStyle.ForeColor = Color.FromArgb(76, 99, 122)
        End Select
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub

End Class
