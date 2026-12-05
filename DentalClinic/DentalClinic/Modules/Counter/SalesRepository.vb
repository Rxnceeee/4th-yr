Imports System.Data.SqlClient
Imports System.Text

' Database work for counter sales.
Module SalesRepository

    ' Retail items and the stock that is not expired.
    Public Function GetItems() As DataTable
        Return Db.GetTable("SELECT i.ItemID, i.ItemName, i.Location, i.Price, " & _
            "ISNULL((SELECT SUM(m.Quantity) FROM StockMoves m WHERE m.ItemID = i.ItemID AND (m.ExpiryDate IS NULL OR m.ExpiryDate >= CAST(GETDATE() AS DATE))), 0) AS Stock, u.UnitName " & _
            "FROM Items i JOIN Units u ON u.UnitID = i.UnitID WHERE i.ItemType = 'Retail' ORDER BY i.ItemName")
    End Function

    ' Saves the sale and takes the items out of the inventory, earliest expiry first. Returns the receipt number.
    ' Either everything is saved or nothing is. The lock stops two PCs from selling the same stock.
    Public Function Sell(ByVal items As DataTable, ByVal discount As Discount, ByVal cash As Decimal) As Integer
        Dim subtotal As Decimal = SumOf(items)
        Dim amount As Decimal = discount.AmountFor(subtotal)
        Dim args As New List(Of SqlParameter)
        Dim rows As New StringBuilder()
        For i As Integer = 0 To items.Rows.Count - 1
            If i > 0 Then rows.Append(", ")
            rows.Append("(@sale, @item" & i & ", @name" & i & ", @unit" & i & ", @quantity" & i & ", @price" & i & ", @amount" & i & ")")
            args.Add(New SqlParameter("@item" & i, items.Rows(i)("ItemID")))
            args.Add(New SqlParameter("@name" & i, items.Rows(i)("ItemName")))
            args.Add(New SqlParameter("@unit" & i, items.Rows(i)("UnitName")))
            args.Add(New SqlParameter("@quantity" & i, items.Rows(i)("Quantity")))
            args.Add(New SqlParameter("@price" & i, items.Rows(i)("Price")))
            args.Add(New SqlParameter("@amount" & i, items.Rows(i)("Amount")))
        Next
        args.Add(New SqlParameter("@subtotal", subtotal))
        args.Add(New SqlParameter("@kind", discount.Kind))
        args.Add(New SqlParameter("@discountId", discount.DiscountId))
        args.Add(New SqlParameter("@reference", discount.Reference))
        args.Add(New SqlParameter("@percent", discount.Percent))
        args.Add(New SqlParameter("@discount", amount))
        args.Add(New SqlParameter("@total", subtotal - amount))
        args.Add(New SqlParameter("@cash", cash))
        args.Add(New SqlParameter("@stub", discount.StubId))
        args.Add(New SqlParameter("@user", CurrentUserId))

        Dim result As DataTable = Db.GetTable("SET NOCOUNT ON; SET XACT_ABORT ON; BEGIN TRAN; " & _
            "EXEC sp_getapplock @Resource = 'DentalClinicStock', @LockMode = 'Exclusive', @LockOwner = 'Transaction'; " & _
            "DECLARE @sale INT, @today DATE = GETDATE(); DECLARE @needed TABLE (ItemID INT PRIMARY KEY, Quantity DECIMAL(12,2)); " & _
            "INSERT INTO Sales (Subtotal, DiscountKind, DiscountID, Reference, DiscountPercent, DiscountAmount, Total, Cash, UserID) " & _
            "VALUES (@subtotal, @kind, NULLIF(@discountId, 0), @reference, @percent, @discount, @total, @cash, @user); " & _
            "SET @sale = SCOPE_IDENTITY(); " & _
            "IF @stub <> 0 BEGIN UPDATE DiscountStubs SET UsedAt = GETDATE(), SaleID = @sale WHERE StubID = @stub AND UsedAt IS NULL AND PrintedAt IS NOT NULL; " & _
            "IF @@ROWCOUNT = 0 BEGIN ROLLBACK; THROW 50001, 'This stub was already used. Scan another stub or choose no discount.', 1; END; END; " & _
            "INSERT INTO SaleItems (SaleID, ItemID, ItemName, UnitName, Quantity, Price, Amount) VALUES " & rows.ToString() & "; " & _
            "INSERT INTO @needed SELECT ItemID, SUM(Quantity) FROM SaleItems WHERE SaleID = @sale GROUP BY ItemID; " & _
            "IF EXISTS (SELECT 1 FROM @needed n WHERE n.Quantity > ISNULL((SELECT SUM(m.Quantity) FROM StockMoves m " & _
            "WHERE m.ItemID = n.ItemID AND (m.ExpiryDate IS NULL OR m.ExpiryDate >= @today)), 0)) " & _
            "THROW 50001, 'There is not enough stock for this sale. Another PC may have sold some. Please check the items.', 1; " & _
            "INSERT INTO StockMoves (ItemID, Quantity, ExpiryDate, Reason, UserID) " & _
            "SELECT ItemID, -CASE WHEN Quantity < Needed - Earlier THEN Quantity ELSE Needed - Earlier END, ExpiryDate, 'Sold', @user FROM " & _
            "(SELECT b.ItemID, b.ExpiryDate, b.Quantity, n.Quantity AS Needed, " & _
            "ISNULL(SUM(b.Quantity) OVER (PARTITION BY b.ItemID ORDER BY ISNULL(b.ExpiryDate, '9999-12-31') ROWS BETWEEN UNBOUNDED PRECEDING AND 1 PRECEDING), 0) AS Earlier " & _
            "FROM (SELECT ItemID, ExpiryDate, SUM(Quantity) AS Quantity FROM StockMoves WHERE ExpiryDate IS NULL OR ExpiryDate >= @today " & _
            "GROUP BY ItemID, ExpiryDate HAVING SUM(Quantity) > 0) b JOIN @needed n ON n.ItemID = b.ItemID) x WHERE Earlier < Needed; " & _
            "COMMIT; SELECT @sale;", args.ToArray())
        Return CInt(result.Rows(0)(0))
    End Function

    Public Function GetPast() As DataTable
        Return Db.GetTable("SELECT TOP 500 s.SaleID, s.SoldAt, s.DiscountKind, s.Total, u.FullName AS Cashier " & _
            "FROM Sales s JOIN Users u ON u.UserID = s.UserID ORDER BY s.SaleID DESC")
    End Function

    Public Function GetSale(ByVal saleId As Integer) As DataRow
        Return Db.GetTable("SELECT s.*, u.FullName AS Cashier FROM Sales s JOIN Users u ON u.UserID = s.UserID WHERE s.SaleID = @id", New SqlParameter("@id", saleId)).Rows(0)
    End Function

    Public Function GetSaleItems(ByVal saleId As Integer) As DataTable
        Return Db.GetTable("SELECT ItemName, UnitName, Quantity, Price, Amount FROM SaleItems WHERE SaleID = @id ORDER BY SaleItemID", New SqlParameter("@id", saleId))
    End Function

    Public Function SumOf(ByVal items As DataTable) As Decimal
        Dim sum As Decimal = 0
        For Each row As DataRow In items.Rows
            sum += CDec(row("Amount"))
        Next
        Return sum
    End Function

End Module
