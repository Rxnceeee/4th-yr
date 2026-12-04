Imports System.Text

' Writes the receipt of a counter sale. The clinic's name, address and TIN are set in Global.vb.
Module Receipt

    Public Const Width As Integer = 32 ' letters per line

    Public Function BuildText(ByVal saleId As Integer) As String
        Dim sale As DataRow = SalesRepository.GetSale(saleId)
        Dim text As New StringBuilder()
        AddCentered(text, ClinicName)
        AddCentered(text, ClinicAddress)
        If ClinicTin <> "" Then AddCentered(text, "TIN " & ClinicTin)
        text.AppendLine()
        AddCentered(text, "SALES RECEIPT")
        text.AppendLine("No. " & CInt(sale("SaleID")).ToString("000000"))
        text.AppendLine(CDate(sale("SoldAt")).ToString("MMM d, yyyy h:mm tt"))
        For Each line As String In Wrap("Cashier: " & sale("Cashier").ToString())
            text.AppendLine(line)
        Next
        text.AppendLine(New String("-"c, Width))

        For Each item As DataRow In SalesRepository.GetSaleItems(saleId).Rows
            For Each line As String In Wrap(item("ItemName").ToString())
                text.AppendLine(line)
            Next
            AddPair(text, "  " & CDec(item("Quantity")).ToString("0.##") & " " & item("UnitName").ToString() & " x " & Money(item("Price")), Money(item("Amount")))
        Next
        text.AppendLine(New String("-"c, Width))

        Dim kind As String = sale("DiscountKind").ToString()
        Dim reference As String = sale("Reference").ToString()
        AddPair(text, "Subtotal", Money(sale("Subtotal")))
        If kind <> "None" Then
            Dim label As String = If(kind <> "Promo", kind & " discount", If(reference <> "", "Coupon", "Sale discount"))
            AddPair(text, label & " " & CDec(sale("DiscountPercent")).ToString("0.##") & "%", "-" & Money(sale("DiscountAmount")))
            If kind = "Promo" AndAlso reference <> "" Then text.AppendLine("Code: " & reference)
        End If
        AddPair(text, "TOTAL (PHP)", Money(sale("Total")))
        AddPair(text, "Cash", Money(sale("Cash")))
        AddPair(text, "Change", Money(CDec(sale("Cash")) - CDec(sale("Total"))))

        If kind = "Senior" OrElse kind = "PWD" Then
            text.AppendLine()
            text.AppendLine(kind & " ID: " & reference)
            text.AppendLine()
            text.AppendLine("Signature: " & New String("_"c, Width - 11))
        End If
        text.AppendLine()
        AddCentered(text, ReceiptNote)
        AddCentered(text, "Thank you!")
        Return text.ToString()
    End Function

    Private Function Money(ByVal amount As Object) As String
        Return CDec(amount).ToString("#,##0.00")
    End Function

    Private Sub AddCentered(ByVal text As StringBuilder, ByVal value As String)
        If value = "" Then Return
        For Each line As String In Wrap(value)
            text.AppendLine(New String(" "c, Math.Max(0, (Width - line.Length) \ 2)) & line)
        Next
    End Sub

    ' Puts the amount at the right side, on its own line if it does not fit.
    Private Sub AddPair(ByVal text As StringBuilder, ByVal label As String, ByVal amount As String)
        If label.Length + 1 + amount.Length > Width Then
            text.AppendLine(label)
            label = ""
        End If
        text.AppendLine(label & amount.PadLeft(Width - label.Length))
    End Sub

    Private Function Wrap(ByVal value As String) As List(Of String)
        Dim lines As New List(Of String)
        Dim current As String = ""
        For Each word As String In value.Split(" "c)
            If current <> "" AndAlso current.Length + 1 + word.Length > Width Then
                lines.Add(current)
                current = ""
            End If
            current = (current & " " & word).Trim()
        Next
        lines.Add(current)
        Return lines
    End Function

End Module
