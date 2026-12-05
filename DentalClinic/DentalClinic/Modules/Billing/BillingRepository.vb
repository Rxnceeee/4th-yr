Imports System.Data.SqlClient
Imports System.Text

' Database work for service prices and bills.
Module BillingRepository

    Public Function GetServices() As DataTable
        Return Db.GetTable("SELECT ServiceID, ServiceName, Kind, Price, ServiceName + N' - ' + FORMAT(Price, 'N2') AS Label FROM Services ORDER BY Kind, ServiceName")
    End Function

    ' id 0 adds a service.
    Public Sub SaveService(ByVal id As Integer, ByVal name As String, ByVal kind As String, ByVal price As Decimal)
        Dim sql As String
        If id = 0 Then
            sql = "INSERT INTO Services (ServiceName, Kind, Price) VALUES (@name, @kind, @price)"
        Else
            sql = "UPDATE Services SET ServiceName = @name, Kind = @kind, Price = @price WHERE ServiceID = @id"
        End If
        Db.Execute(sql, New SqlParameter("@name", name), New SqlParameter("@kind", kind), New SqlParameter("@price", price), New SqlParameter("@id", id))
    End Sub

    ' Visits sent to billing that are not paid yet, from any day.
    Public Function GetUnpaid() As DataTable
        Return Db.GetTable("SELECT q.QueueID, q.QueueDate, q.QueueNumber, p.FullName, p.BirthDate, s.ServiceName " & _
            "FROM QueueEntries q JOIN Patients p ON p.PatientID = q.PatientID JOIN Services s ON s.ServiceID = q.ServiceID " & _
            "WHERE q.Status = 'For billing' ORDER BY q.QueueDate, q.QueueNumber")
    End Function

    ' Everything billed and sold in the last 12 months, before discounts.
    Public Function GetYearSales() As Decimal
        Return CDec(Db.GetTable("SELECT ISNULL(SUM(Subtotal), 0) FROM (SELECT Subtotal, PaidAt FROM Bills UNION ALL SELECT Subtotal, SoldAt FROM Sales) s WHERE PaidAt >= DATEADD(YEAR, -1, GETDATE())").Rows(0)(0))
    End Function

    Public Function GetBill(ByVal billId As Integer) As DataRow
        Return Db.GetTable("SELECT b.*, p.FullName, u.FullName AS PaidBy FROM Bills b JOIN QueueEntries q ON q.QueueID = b.QueueID " & _
            "JOIN Patients p ON p.PatientID = q.PatientID JOIN Users u ON u.UserID = b.UserID WHERE b.BillID = @id", New SqlParameter("@id", billId)).Rows(0)
    End Function

    ' The same columns as a bill being made, so the same list shows both.
    Public Function GetBillItems(ByVal billId As Integer) As DataTable
        Return Db.GetTable("SELECT ServiceID, ServiceName, Price FROM BillItems WHERE BillID = @id ORDER BY BillItemID", New SqlParameter("@id", billId))
    End Function

    Public Function GetPaid() As DataTable
        Return Db.GetTable("SELECT TOP 500 b.BillID, b.PaidAt, p.FullName, b.Subtotal, b.DiscountKind, b.DiscountAmount, b.Total " & _
            "FROM Bills b JOIN QueueEntries q ON q.QueueID = b.QueueID JOIN Patients p ON p.PatientID = q.PatientID ORDER BY b.BillID DESC")
    End Function

    ' Saves the bill and finishes the visit, and returns the bill number. Either everything is saved or nothing is.
    Public Function Pay(ByVal queueId As Integer, ByVal items As DataTable, ByVal discount As Discount, ByVal cash As Decimal) As Integer
        Dim subtotal As Decimal = SumOf(items)
        Dim amount As Decimal = discount.AmountFor(subtotal)
        Dim args As New List(Of SqlParameter)
        Dim rows As New StringBuilder()
        For i As Integer = 0 To items.Rows.Count - 1
            If i > 0 Then rows.Append(", ")
            rows.Append("(@bill, @service" & i & ", @name" & i & ", @price" & i & ")")
            args.Add(New SqlParameter("@service" & i, items.Rows(i)("ServiceID")))
            args.Add(New SqlParameter("@name" & i, items.Rows(i)("ServiceName")))
            args.Add(New SqlParameter("@price" & i, items.Rows(i)("Price")))
        Next
        args.Add(New SqlParameter("@queue", queueId))
        args.Add(New SqlParameter("@subtotal", subtotal))
        args.Add(New SqlParameter("@kind", discount.Kind))
        args.Add(New SqlParameter("@discountId", discount.DiscountId))
        args.Add(New SqlParameter("@reference", discount.Reference))
        args.Add(New SqlParameter("@percent", discount.Percent))
        args.Add(New SqlParameter("@amount", amount))
        args.Add(New SqlParameter("@total", subtotal - amount))
        args.Add(New SqlParameter("@cash", cash))
        args.Add(New SqlParameter("@stub", discount.StubId))
        args.Add(New SqlParameter("@user", CurrentUserId))

        Return CInt(Db.GetTable("SET NOCOUNT ON; SET XACT_ABORT ON; BEGIN TRAN; " & _
            "UPDATE QueueEntries SET Status = 'Done' WHERE QueueID = @queue AND Status = 'For billing'; " & _
            "IF @@ROWCOUNT = 0 BEGIN ROLLBACK; THROW 50001, 'This visit was already paid.', 1; END; " & _
            "DECLARE @bill INT; " & _
            "INSERT INTO Bills (QueueID, Subtotal, DiscountKind, DiscountID, Reference, DiscountPercent, DiscountAmount, Total, Cash, UserID) " & _
            "VALUES (@queue, @subtotal, @kind, NULLIF(@discountId, 0), @reference, @percent, @amount, @total, @cash, @user); " & _
            "SET @bill = SCOPE_IDENTITY(); " & _
            "IF @stub <> 0 BEGIN UPDATE DiscountStubs SET UsedAt = GETDATE(), BillID = @bill WHERE StubID = @stub AND UsedAt IS NULL AND PrintedAt IS NOT NULL; " & _
            "IF @@ROWCOUNT = 0 BEGIN ROLLBACK; THROW 50001, 'This stub was already used. Scan another stub or choose no discount.', 1; END; END; " & _
            "INSERT INTO BillItems (BillID, ServiceID, ServiceName, Price) VALUES " & rows.ToString() & "; COMMIT; SELECT @bill AS BillID;", args.ToArray()).Rows(0)(0))
    End Function

    Public Function SumOf(ByVal items As DataTable) As Decimal
        Dim sum As Decimal = 0
        For Each row As DataRow In items.Rows
            sum += CDec(row("Price"))
        Next
        Return sum
    End Function

End Module
