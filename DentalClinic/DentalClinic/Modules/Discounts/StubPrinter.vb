Imports System.Drawing.Drawing2D
Imports ZXing
Imports ZXing.Common

' Draws discount stubs: 10 on an A4 or Letter page, 2 across and 5 down, with cut lines.
' Each stub has its code as a QR code and as a barcode, so any USB scanner can read it.
' Sizes are in hundredths of an inch, the unit of a printed page.
Module StubPrinter

    Public Const PerPage As Integer = 10
    Private Const Across As Integer = 2

    ' Draws the stubs from "first" onward that fit on one page. Returns how many were drawn.
    Public Function DrawPage(ByVal g As Graphics, ByVal area As RectangleF, ByVal discount As DataRow, ByVal stubs As DataTable, ByVal first As Integer, ByVal total As Integer) As Integer
        Dim width As Single = area.Width / Across
        Dim height As Single = area.Height / (PerPage \ Across)
        Dim drawn As Integer = 0
        While drawn < PerPage AndAlso first + drawn < stubs.Rows.Count
            Dim box As New RectangleF(area.X + (drawn Mod Across) * width, area.Y + (drawn \ Across) * height, width, height)
            DrawStub(g, box, discount, CInt(stubs.Rows(first + drawn)("StubNo")), stubs.Rows(first + drawn)("StubCode").ToString(), total)
            drawn += 1
        End While
        Return drawn
    End Function

    Public Sub DrawStub(ByVal g As Graphics, ByVal box As RectangleF, ByVal discount As DataRow, ByVal number As Integer, ByVal code As String, ByVal total As Integer)
        Using cut As New Pen(Color.FromArgb(150, 150, 150), 1)
            cut.DashStyle = DashStyle.Dash
            g.DrawRectangle(cut, box.X, box.Y, box.Width, box.Height)
        End Using
        Dim x As Single = box.X + 14
        Dim y As Single = box.Y + 14
        Dim qrSize As Single = Math.Min(118, box.Height - 56)
        DrawMatrix(g, Matrix(code, BarcodeFormat.QR_CODE), New RectangleF(x, y, qrSize, qrSize))

        Using small As New Font("Segoe UI", 7.5F), label As New Font("Segoe UI Semibold", 8.5F), name As New Font("Segoe UI Semibold", 11), big As New Font("Segoe UI", 22, FontStyle.Bold), mono As New Font("Consolas", 9)
            g.DrawString("No. " & number.ToString("0000") & " of " & total.ToString("0000"), small, Brushes.Black, x, y + qrSize + 6)
            Dim left As Single = x + qrSize + 14
            Dim room As Single = box.Right - 14 - left
            Using oneLine As New StringFormat(StringFormatFlags.NoWrap)
                oneLine.Trimming = StringTrimming.EllipsisCharacter
                g.DrawString(ClinicName, label, Brushes.Black, New RectangleF(left, y - 2, room, 16), oneLine)
                g.DrawString(discount("DiscountName").ToString(), name, Brushes.Black, New RectangleF(left, y + 13, room, 22), oneLine)
            End Using
            g.DrawString(CDec(discount("DiscountPercent")).ToString("0.##") & "% OFF", big, Brushes.Black, left - 3, y + 32)
            Dim notes As New List(Of String)
            notes.Add(Validity(discount))
            If CDec(discount("MinimumSpend")) > 0 Then notes.Add("Minimum spend " & Peso(CDec(discount("MinimumSpend"))))
            notes.Add("One use only. Copies are refused.")
            For i As Integer = 0 To notes.Count - 1
                g.DrawString(notes(i), small, Brushes.Black, left, y + 76 + i * 13)
            Next
            Dim barTop As Single = box.Bottom - 14 - 15 - 30
            DrawMatrix(g, Matrix(code, BarcodeFormat.CODE_128), New RectangleF(left, barTop, room, 30))
            Using center As New StringFormat()
                center.Alignment = StringAlignment.Center
                g.DrawString(code, mono, Brushes.Black, New RectangleF(left, barTop + 31, room, 16), center)
            End Using
        End Using
    End Sub

    Private Function Validity(ByVal discount As DataRow) As String
        Dim starts As Date = CDate(discount("StartsAt"))
        Dim text As String = If(starts > Date.Now, "Valid from " & starts.ToString("MMM d, yyyy"), "Valid")
        If IsDBNull(discount("EndsAt")) Then Return If(text = "Valid", "No expiry", text)
        Return If(text = "Valid", "Valid until ", text & " to ") & CDate(discount("EndsAt")).ToString("MMM d, yyyy h:mm tt")
    End Function

    ' The black and white squares (QR) or bars (barcode) of a code, with the blank margin scanners need.
    Private Function Matrix(ByVal code As String, ByVal format As BarcodeFormat) As BitMatrix
        Dim hints As New Dictionary(Of EncodeHintType, Object)
        If format = BarcodeFormat.QR_CODE Then
            hints(EncodeHintType.MARGIN) = 4
            hints(EncodeHintType.ERROR_CORRECTION) = ZXing.QrCode.Internal.ErrorCorrectionLevel.M
        Else
            hints(EncodeHintType.MARGIN) = 10
        End If
        Return New MultiFormatWriter().encode(code, format, 0, 1, hints)
    End Function

    ' Draws the squares or bars to fill the box. A barcode has one row, drawn full height.
    Private Sub DrawMatrix(ByVal g As Graphics, ByVal bits As BitMatrix, ByVal box As RectangleF)
        Dim cell As Single = box.Width / bits.Width
        Dim rows As Integer = If(bits.Height = 1, 1, bits.Height)
        Dim rowHeight As Single = If(bits.Height = 1, box.Height, box.Height / bits.Height)
        Dim before As GraphicsState = g.Save()
        g.SmoothingMode = SmoothingMode.None
        g.PixelOffsetMode = PixelOffsetMode.Half
        For row As Integer = 0 To rows - 1
            Dim column As Integer = 0
            While column < bits.Width
                If Not bits(column, row) Then
                    column += 1
                    Continue While
                End If
                Dim run As Integer = column
                While run < bits.Width AndAlso bits(run, row)
                    run += 1
                End While
                ' A little overlap, so no thin white lines show between rows
                g.FillRectangle(Brushes.Black, box.X + column * cell, box.Y + row * rowHeight, (run - column) * cell, rowHeight + If(rows = 1, 0, 0.4F))
                column = run
            End While
        Next
        g.Restore(before)
    End Sub

    ' A picture of one stub for the screen, the same as it prints.
    Public Function Preview(ByVal discount As DataRow, ByVal number As Integer, ByVal code As String, ByVal total As Integer) As Bitmap
        Dim picture As New Bitmap(380, 200)
        picture.SetResolution(100, 100)
        Using g As Graphics = Graphics.FromImage(picture)
            g.Clear(Color.White)
            g.PageUnit = GraphicsUnit.Inch
            g.PageScale = 0.01F
            g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAliasGridFit
            DrawStub(g, New RectangleF(0, 0, 379, 199), discount, number, code, total)
        End Using
        Return picture
    End Function

End Module
