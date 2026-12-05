Imports System.Data.SqlClient
Imports System.Windows.Forms.DataVisualization.Charting

' Admin only: today's figures, the money collected, and what sells best.
Public Class DashboardPage

    Private ReadOnly Ink As Color = Color.FromArgb(15, 40, 65)
    Private ReadOnly Muted As Color = Color.FromArgb(76, 99, 122)
    Private ReadOnly GridLine As Color = Color.FromArgb(231, 231, 231)
    Private ReadOnly Baseline As Color = Color.FromArgb(194, 194, 194)
    Private ReadOnly BillsColor As Color = Color.FromArgb(0, 120, 212)  ' chart color 1
    Private ReadOnly SalesColor As Color = Color.FromArgb(244, 114, 48) ' chart color 2

    Private Sub DashboardPage_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadAll()
    End Sub

    Private Sub btnRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefresh.Click
        LoadAll()
    End Sub

    Private Sub LoadAll()
        lblToday.Text = Date.Today.ToString("dddd, MMMM d, yyyy")
        Try
            ShowFigures(DashboardRepository.GetFigures())
            ShowDaily(DashboardRepository.GetDaily())
            ShowRanking(chartServices, DashboardRepository.GetTopServices(), "ServiceName", "Times", "No paid bills in the last 30 days")
            ShowRanking(chartItems, DashboardRepository.GetTopItems(), "ItemName", "Sold", "No counter sales in the last 30 days")
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub ShowFigures(ByVal figures As DataRow)
        lblPatientsValue.Text = CInt(figures("PatientsToday")).ToString("#,##0")
        lblPatientsNote.Text = CInt(figures("WaitingNow")).ToString("#,##0") & " waiting now"
        lblTodayValue.Text = Peso(CDec(figures("CollectedToday")))
        lblMonthValue.Text = Peso(CDec(figures("CollectedMonth")))
        lblMonthNote.Text = "Since " & New Date(Date.Today.Year, Date.Today.Month, 1).ToString("MMMM d")
        lblUnpaidValue.Text = CInt(figures("Unpaid")).ToString("#,##0")
        lblUnpaidNote.Text = Peso(CDec(figures("UnpaidAmount"))) & " to collect"
    End Sub

    ' A clean chart: white, light grid lines, no tick marks, gray axis text.
    Private Sub PrepareChart(ByVal chart As Chart)
        chart.Series.Clear()
        chart.ChartAreas.Clear()
        chart.Legends.Clear()
        chart.Titles.Clear()
        chart.BackColor = Color.White
        Dim area As New ChartArea("Main")
        area.BackColor = Color.White
        For Each axis As Axis In New Axis() {area.AxisX, area.AxisY}
            axis.LineColor = Baseline
            axis.MajorGrid.LineColor = GridLine
            axis.MajorTickMark.Enabled = False
            axis.LabelStyle.Font = New Font("Segoe UI", 9)
            axis.LabelStyle.ForeColor = Muted
        Next
        area.AxisX.MajorGrid.Enabled = False
        area.AxisY.LineWidth = 0
        chart.ChartAreas.Add(area)
    End Sub

    ' ---------------------------------------------------------------- money per day

    Private Sub ShowDaily(ByVal days As DataTable)
        PrepareChart(chartDaily)
        Dim area As ChartArea = chartDaily.ChartAreas(0)
        Dim bills As Series = DaySeries("Patient bills", BillsColor)
        Dim sales As Series = DaySeries("Counter sales", SalesColor)
        Dim billTotal As Decimal = 0
        Dim saleTotal As Decimal = 0
        Dim most As Decimal = 0
        For i As Integer = 0 To days.Rows.Count - 1
            Dim day As Date = CDate(days.Rows(i)("Day"))
            Dim billAmount As Decimal = CDec(days.Rows(i)("Bills"))
            Dim saleAmount As Decimal = CDec(days.Rows(i)("Sales"))
            AddDay(bills, i + 1, billAmount, day, "Patient bills")
            AddDay(sales, i + 1, saleAmount, day, "Counter sales")
            billTotal += billAmount
            saleTotal += saleAmount
            most = Math.Max(most, billAmount + saleAmount)
            ' Every 5th day is named under the chart, ending with today.
            If (days.Rows.Count - 1 - i) Mod 5 = 0 Then area.AxisX.CustomLabels.Add(i - 1.5, i + 3.5, day.ToString("MMM d"))
        Next
        area.AxisX.Minimum = 0.5
        area.AxisX.Maximum = days.Rows.Count + 0.5
        area.AxisY.LabelStyle.Format = If(most >= 10000, "₱#,##0,K;-₱#,##0,K;₱0", "₱#,##0")
        chartDaily.Series.Add(bills)
        chartDaily.Series.Add(sales)
        Dim key As New Legend("Key")
        key.Docking = Docking.Top
        key.Alignment = StringAlignment.Far
        key.BackColor = Color.Transparent
        key.Font = New Font("Segoe UI", 9)
        key.ForeColor = Ink
        chartDaily.Legends.Add(key)
        lblDailyNote.Text = "Patient bills " & Peso(billTotal) & "    Counter sales " & Peso(saleTotal) & "    Point at a column to see that day."
        ShowDailyTable(days)
    End Sub

    Private Function DaySeries(ByVal name As String, ByVal color As Color) As Series
        Dim result As New Series(name)
        result.ChartType = SeriesChartType.StackedColumn
        result.Color = color
        result.BorderColor = Color.White ' a thin white gap between the two parts of a column
        result.BorderWidth = 1
        result("PointWidth") = "0.7"
        Return result
    End Function

    Private Sub AddDay(ByVal series As Series, ByVal x As Integer, ByVal amount As Decimal, ByVal day As Date, ByVal name As String)
        Dim at As Integer = series.Points.AddXY(x, amount)
        series.Points(at).ToolTip = day.ToString("ddd, MMM d") & vbCrLf & name & ": " & Peso(amount)
    End Sub

    ' The same numbers as a table, newest day first.
    Private Sub ShowDailyTable(ByVal days As DataTable)
        Dim table As New DataTable()
        table.Columns.Add("Day", GetType(Date))
        table.Columns.Add("Patient bills", GetType(Decimal))
        table.Columns.Add("Counter sales", GetType(Decimal))
        table.Columns.Add("Total", GetType(Decimal))
        For i As Integer = days.Rows.Count - 1 To 0 Step -1
            Dim billAmount As Decimal = CDec(days.Rows(i)("Bills"))
            Dim saleAmount As Decimal = CDec(days.Rows(i)("Sales"))
            table.Rows.Add(days.Rows(i)("Day"), billAmount, saleAmount, billAmount + saleAmount)
        Next
        dgvDaily.DataSource = table
        dgvDaily.Columns("Day").DefaultCellStyle.Format = "ddd, MMM d, yyyy"
        For Each name As String In New String() {"Patient bills", "Counter sales", "Total"}
            dgvDaily.Columns(name).DefaultCellStyle.Format = PesoFormat
        Next
    End Sub

    Private Sub btnTable_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTable.Click
        dgvDaily.Visible = Not dgvDaily.Visible
        chartDaily.Visible = Not dgvDaily.Visible
        btnTable.Text = If(dgvDaily.Visible, "Show chart", "Show table")
        dgvDaily.ClearSelection()
    End Sub

    ' ---------------------------------------------------------------- top services and items

    ' One color, the biggest at the top, and the number at the end of each bar.
    Private Sub ShowRanking(ByVal chart As Chart, ByVal rows As DataTable, ByVal nameColumn As String, ByVal valueColumn As String, ByVal empty As String)
        PrepareChart(chart)
        Dim area As ChartArea = chart.ChartAreas(0)
        area.AxisY.Enabled = AxisEnabled.False ' every bar shows its number
        area.AxisX.Interval = 1
        Dim bars As New Series("Bars")
        bars.ChartType = SeriesChartType.Bar
        bars.Color = BillsColor
        bars.IsValueShownAsLabel = True
        bars.LabelForeColor = Ink
        bars.Font = New Font("Segoe UI Semibold", 9)
        bars.LabelFormat = "#,##0.##"
        bars("PointWidth") = "0.6"
        Dim most As Decimal = 0
        For i As Integer = rows.Rows.Count - 1 To 0 Step -1
            Dim name As String = rows.Rows(i)(nameColumn).ToString()
            Dim amount As Decimal = CDec(rows.Rows(i)(valueColumn))
            Dim at As Integer = bars.Points.AddXY(name, amount)
            bars.Points(at).ToolTip = name & ": " & amount.ToString("#,##0.##")
            most = Math.Max(most, amount)
        Next
        area.AxisY.Minimum = 0
        If most > 0 Then area.AxisY.Maximum = CDbl(most) * 1.15 ' room for the numbers
        chart.Series.Add(bars)
        If rows.Rows.Count = 0 Then
            Dim note As New Title(empty)
            note.ForeColor = Muted
            note.Font = New Font("Segoe UI", 10)
            chart.Titles.Add(note)
        End If
    End Sub

    Private Sub dgvDaily_DataBindingComplete(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles dgvDaily.DataBindingComplete
        dgvDaily.ClearSelection()
    End Sub

End Class
