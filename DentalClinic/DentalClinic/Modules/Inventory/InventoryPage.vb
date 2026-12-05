Imports System.Data.SqlClient
Imports System.Drawing.Drawing2D
Imports Guna.UI2.WinForms

' Admin and staff: inventory items and their alerts. Click an alert card to show only those items.
Public Class InventoryPage

    Private alertFilter As String = "" ' "", "IsLow", "IsSoon" or "IsExpired"
    Private ReadOnly BadgeFont As New Font("Segoe UI Semibold", 9)

    ' One colored label in the Status column, like "Expired: 12 pcs".
    Private Class Badge
        Public Text As String
        Public Back As Color
        Public Fore As Color
        Public Sub New(ByVal text As String, ByVal back As Color, ByVal fore As Color)
            Me.Text = text
            Me.Back = back
            Me.Fore = fore
        End Sub
    End Class

    Private Sub InventoryPage_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Look.AddStyle(btnAdd)
        Look.EditStyle(btnEdit, True)
        dgvItems.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None
        cardLow.Tag = "IsLow"
        cardSoon.Tag = "IsSoon"
        cardExpired.Tag = "IsExpired"
        For Each card As Guna2Panel In Cards()
            AddHandler card.Click, AddressOf Card_Click
            For Each part As Control In card.Controls
                AddHandler part.Click, AddressOf Card_Click
            Next
        Next
        LoadItems()
    End Sub

    Private Function Cards() As Guna2Panel()
        Return New Guna2Panel() {cardLow, cardSoon, cardExpired}
    End Function

    Private Sub LoadItems()
        Try
            Dim items As DataTable = InventoryRepository.GetItems(txtSearch.Text.Trim())
            If txtSearch.Text.Trim() = "" Then
                lblLowValue.Text = items.Select("IsLow = 1").Length.ToString()
                lblSoonValue.Text = items.Select("IsSoon = 1").Length.ToString()
                lblExpiredValue.Text = items.Select("IsExpired = 1").Length.ToString()
            End If
            Dim view As New DataView(items)
            If alertFilter <> "" Then view.RowFilter = alertFilter & " = 1"
            dgvItems.DataSource = view
            For Each name As String In New String() {"ItemID", "UnitID", "LowStockLevel", "Price", "IsLow", "IsSoon", "IsExpired", "ExpiredQty", "DaysLeft"}
                dgvItems.Columns(name).Visible = False
            Next
            dgvItems.Columns("ItemName").HeaderText = "Item"
            dgvItems.Columns("ItemName").FillWeight = 170
            dgvItems.Columns("ItemType").HeaderText = "Type"
            dgvItems.Columns("ItemType").FillWeight = 90
            dgvItems.Columns("Location").FillWeight = 80
            dgvItems.Columns("Stock").DefaultCellStyle.Format = "#,##0.##"
            dgvItems.Columns("Stock").FillWeight = 60
            dgvItems.Columns("UnitName").HeaderText = "Unit"
            dgvItems.Columns("UnitName").FillWeight = 65
            dgvItems.Columns("NextExpiry").HeaderText = "Next expiry"
            dgvItems.Columns("NextExpiry").DefaultCellStyle.Format = "MMM d, yyyy"
            dgvItems.Columns("NextExpiry").FillWeight = 95
            dgvItems.Columns("Status").FillWeight = 230
            SizeRows()
            ShowFilter(view.Count)
            CType(Me.FindForm(), Form1).ShowStockAlerts()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    ' ---------------------------------------------------------------- status labels

    ' Red: out of stock or expired. Amber: low stock. Blue: expires soon. Green: nothing to do.
    Private Function Badges(ByVal item As DataRow) As List(Of Badge)
        Dim list As New List(Of Badge)
        Dim stock As Decimal = CDec(item("Stock"))
        If CInt(item("IsLow")) = 1 Then
            If stock = 0 Then
                list.Add(New Badge("Out of stock", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28)))
            Else
                list.Add(New Badge("Low stock: " & stock.ToString("#,##0.##") & " left", Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14)))
            End If
        End If
        If CInt(item("IsExpired")) = 1 Then
            list.Add(New Badge("Expired: " & CDec(item("ExpiredQty")).ToString("#,##0.##") & " " & item("UnitName").ToString(), Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28)))
        End If
        If CInt(item("IsSoon")) = 1 Then
            Dim days As Integer = CInt(item("DaysLeft"))
            Dim text As String = If(days = 0, "Expires today", If(days = 1, "Expires tomorrow", "Expires in " & days & " days"))
            list.Add(New Badge(text, Color.FromArgb(224, 242, 254), Color.FromArgb(3, 105, 161)))
        End If
        If list.Count = 0 Then list.Add(New Badge("OK", Color.FromArgb(220, 252, 231), Color.FromArgb(21, 128, 61)))
        Return list
    End Function

    ' Where each label goes inside a cell of the given width. Labels that do not fit go to the next line.
    Private Function Place(ByVal list As List(Of Badge), ByVal width As Integer) As List(Of Rectangle)
        Dim spots As New List(Of Rectangle)
        Dim x As Integer = 6
        Dim y As Integer = 0
        For Each badge As Badge In list
            Dim w As Integer = TextRenderer.MeasureText(badge.Text, BadgeFont).Width + 14
            If x > 6 AndAlso x + w > width - 6 Then
                x = 6
                y += 28
            End If
            spots.Add(New Rectangle(x, y, w, 24))
            x += w + 6
        Next
        Return spots
    End Function

    ' Rows grow when an item has more labels than fit on one line.
    Private Sub SizeRows()
        Dim width As Integer = dgvItems.Columns("Status").Width
        For Each row As DataGridViewRow In dgvItems.Rows
            Dim spots As List(Of Rectangle) = Place(Badges(ItemOf(row)), width)
            row.Height = spots(spots.Count - 1).Bottom + 14
        Next
    End Sub

    Private Function ItemOf(ByVal row As DataGridViewRow) As DataRow
        Return CType(row.DataBoundItem, DataRowView).Row
    End Function

    Private Sub dgvItems_CellPainting(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellPaintingEventArgs) Handles dgvItems.CellPainting
        If e.RowIndex < 0 OrElse dgvItems.Columns(e.ColumnIndex).Name <> "Status" Then Return
        e.Paint(e.CellBounds, DataGridViewPaintParts.Background Or DataGridViewPaintParts.Border Or DataGridViewPaintParts.SelectionBackground)
        Dim list As List(Of Badge) = Badges(ItemOf(dgvItems.Rows(e.RowIndex)))
        Dim spots As List(Of Rectangle) = Place(list, e.CellBounds.Width)
        Dim top As Integer = e.CellBounds.Y + (e.CellBounds.Height - spots(spots.Count - 1).Bottom) \ 2
        Dim before As GraphicsState = e.Graphics.Save() ' the grid draws its other cells with this same Graphics
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        For i As Integer = 0 To list.Count - 1
            Dim box As New Rectangle(e.CellBounds.X + spots(i).X, top + spots(i).Y, spots(i).Width, spots(i).Height)
            Using path As GraphicsPath = Rounded(box, 12), brush As New SolidBrush(list(i).Back)
                e.Graphics.FillPath(brush, path)
            End Using
            TextRenderer.DrawText(e.Graphics, list(i).Text, BadgeFont, box, list(i).Fore, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
        Next
        e.Graphics.Restore(before)
        e.Handled = True
    End Sub

    Private Function Rounded(ByVal box As Rectangle, ByVal radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Integer = radius * 2
        path.AddArc(box.X, box.Y, d, d, 180, 90)
        path.AddArc(box.Right - d, box.Y, d, d, 270, 90)
        path.AddArc(box.Right - d, box.Bottom - d, d, d, 0, 90)
        path.AddArc(box.X, box.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function

    ' ---------------------------------------------------------------- filters

    ' Clicking a card shows only its items. Clicking it again shows all items.
    Private Sub Card_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim card As Control = CType(sender, Control)
        If Not TypeOf card Is Guna2Panel Then card = card.Parent
        alertFilter = If(alertFilter = CStr(card.Tag), "", CStr(card.Tag))
        LoadItems()
    End Sub

    Private Sub ShowFilter(ByVal count As Integer)
        Dim title As String = ""
        For Each card As Guna2Panel In Cards()
            Dim chosen As Boolean = (CStr(card.Tag) = alertFilter)
            card.BorderThickness = If(chosen, 2, 0)
            card.BorderColor = Color.FromArgb(0, 120, 212)
            card.FillColor = If(chosen, Color.FromArgb(240, 248, 255), Color.White)
            If chosen Then title = card.Controls(card.Name.Replace("card", "lbl")).Text
        Next
        If alertFilter = "" Then
            lblFilter.Text = "All items (" & count & "). Click a card above to show only those items."
        Else
            lblFilter.Text = title & ": " & count & " item" & If(count = 1, "", "s") & ". Click the card again to show all."
        End If
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        LoadItems()
    End Sub

    ' ---------------------------------------------------------------- the item clicked in the list

    Private Function SelectedItem() As DataRow
        If dgvItems.SelectedRows.Count = 0 Then Return Nothing
        Return ItemOf(dgvItems.SelectedRows(0))
    End Function

    Private Sub dgvItems_SelectionChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dgvItems.SelectionChanged
        Dim chosen As Boolean = (dgvItems.SelectedRows.Count > 0)
        btnEdit.Enabled = chosen
        btnStock.Enabled = chosen
        btnDelete.Enabled = chosen
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        OpenItem(Nothing)
    End Sub

    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click
        If SelectedItem() IsNot Nothing Then OpenItem(SelectedItem())
    End Sub

    Private Sub dgvItems_CellDoubleClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvItems.CellDoubleClick
        If e.RowIndex >= 0 Then OpenItem(SelectedItem())
    End Sub

    Private Sub OpenItem(ByVal item As DataRow)
        Using form As New ItemForm()
            form.Item = item
            If form.ShowDialog() = DialogResult.OK Then LoadItems()
        End Using
    End Sub

    Private Sub btnStock_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnStock.Click
        Dim item As DataRow = SelectedItem()
        If item Is Nothing Then Return
        Using form As New StockForm()
            form.ItemId = CInt(item("ItemID"))
            form.ItemName = item("ItemName").ToString()
            form.UnitName = item("UnitName").ToString()
            form.ShowDialog()
        End Using
        LoadItems()
    End Sub

    Private Sub btnExpired_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExpired.Click
        Using form As New ExpiredForm()
            form.ShowDialog()
        End Using
        LoadItems()
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Dim item As DataRow = SelectedItem()
        If item Is Nothing Then Return
        If MessageBox.Show("Delete " & item("ItemName").ToString() & "?", "Dental Clinic", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
        Try
            InventoryRepository.DeleteItem(CInt(item("ItemID")))
            LoadItems()
        Catch ex As SqlException
            Db.ShowError(ex)
        End Try
    End Sub

    Private Sub dgvItems_DataBindingComplete(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles dgvItems.DataBindingComplete
        dgvItems.ClearSelection()
    End Sub

End Class
