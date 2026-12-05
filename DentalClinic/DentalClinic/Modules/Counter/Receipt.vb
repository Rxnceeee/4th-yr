Imports System.Text

' Writes the receipts of counter sales and patient bills. The clinic's name, address and TIN are set in Global.vb.
Module Receipt

    Public Const Width As Integer = 32 ' letters per line

    Public Function BuildText(ByVal saleId As Integer) As String
        Dim sale As DataRow = SalesRepository.GetSale(saleId)
        Dim text As New StringBuilder()
        AddHeader(text, "SALES RECEIPT")
        text.AppendLine("No. " & CInt(sale("SaleID")).ToString("000000"))
        text.AppendLine(CDate(sale("SoldAt")).ToString("MMM d, yyyy h:mm tt"))
        AddWrapped(text, "Cashier: " & sale("Cashier").ToString())
        text.AppendLine(New String("-"c, Width))

        For Each item As DataRow In SalesRepository.GetSaleItems(saleId).Rows
            AddWrapped(text, item("ItemName").ToString())
            AddPair(text, "  " & CDec(item("Quantity")).ToString("0.##") & " " & item("UnitName").ToString() & " x " & Money(item("Price")), Money(item("Amount")))
        Next
        text.AppendLine(New String("-"c, Width))

        AddTotals(text, sale)
        Return text.ToString()
    End Function

    ' The receipt of a patient's bill: the services availed, the discount, and the cash and change.
    Public Function BuildBillText(ByVal billId As Integer) As String
        Dim bill As DataRow = BillingRepository.GetBill(billId)
        Dim text As New StringBuilder()
        AddHeader(text, "PAYMENT RECEIPT")
        text.AppendLine("Bill no. " & billId.ToString("000000"))
        text.AppendLine(CDate(bill("PaidAt")).ToString("MMM d, yyyy h:mm tt"))
        AddWrapped(text, "Patient: " & bill("FullName").ToString())
        AddWrapped(text, "Received by: " & bill("PaidBy").ToString())
        text.AppendLine(New String("-"c, Width))

        For Each item As DataRow In BillingRepository.GetBillItems(billId).Rows
            Dim lines As List(Of String) = Wrap(item("ServiceName").ToString())
            For i As Integer = 0 To lines.Count - 2
                text.AppendLine(lines(i))
            Next
            AddPair(text, lines(lines.Count - 1), Money(item("Price")))
        Next
        text.AppendLine(New String("-"c, Width))

        AddTotals(text, bill)
        Return text.ToString()
    End Function

    Private Sub AddHeader(ByVal text As StringBuilder, ByVal title As String)
        AddCentered(text, ClinicName)
        AddCentered(text, ClinicAddress)
        If ClinicTin <> "" Then AddCentered(text, "TIN " & ClinicTin)
        text.AppendLine()
        AddCentered(text, title)
    End Sub

    ' Subtotal, discount, total, cash and change, then the signature line for Senior and PWD discounts.
    ' Bills paid before the cash was recorded have no cash and change.
    Private Sub AddTotals(ByVal text As StringBuilder, ByVal row As DataRow)
        Dim kind As String = row("DiscountKind").ToString()
        Dim reference As String = row("Reference").ToString()
        AddPair(text, "Subtotal", Money(row("Subtotal")))
        If kind <> "None" Then
            Dim label As String = If(kind <> "Promo", kind & " discount", If(reference <> "", "Coupon", "Sale discount"))
            AddPair(text, label & " " & CDec(row("DiscountPercent")).ToString("0.##") & "%", "-" & Money(row("DiscountAmount")))
            If kind = "Promo" AndAlso reference <> "" Then text.AppendLine("Code: " & reference)
        End If
        AddPair(text, "TOTAL (PHP)", Money(row("Total")))
        If Not IsDBNull(row("Cash")) Then
            AddPair(text, "Cash", Money(row("Cash")))
            AddPair(text, "Change", Money(CDec(row("Cash")) - CDec(row("Total"))))
        End If

        If kind = "Senior" OrElse kind = "PWD" Then
            text.AppendLine()
            text.AppendLine(kind & " ID: " & reference)
            text.AppendLine()
            text.AppendLine("Signature: " & New String("_"c, Width - 11))
        End If
        text.AppendLine()
        AddCentered(text, ReceiptNote)
        AddCentered(text, "Thank you!")
    End Sub

    Private Function Money(ByVal amount As Object) As String
        Return CDec(amount).ToString("#,##0.00")
    End Function

    Private Sub AddCentered(ByVal text As StringBuilder, ByVal value As String)
        If value = "" Then Return
        For Each line As String In Wrap(value)
            text.AppendLine(New String(" "c, Math.Max(0, (Width - line.Length) \ 2)) & line)
        Next
    End Sub

    Private Sub AddWrapped(ByVal text As StringBuilder, ByVal value As String)
        For Each line As String In Wrap(value)
            text.AppendLine(line)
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
