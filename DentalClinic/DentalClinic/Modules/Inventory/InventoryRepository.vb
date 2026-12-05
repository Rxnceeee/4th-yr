Imports System.Data.SqlClient

' Database work for inventory items, units and stock.
' Stock is the sum of all stock in (+) and stock out (-), kept separately for each expiry date.
Module InventoryRepository

    ' Items that need attention come first. Expired stock is not counted in Stock.
    Public Function GetItems(ByVal search As String) As DataTable
        Return Db.GetTable("DECLARE @today DATE = GETDATE(); " & _
            "WITH Batches AS (SELECT ItemID, ExpiryDate, SUM(Quantity) AS Quantity FROM StockMoves GROUP BY ItemID, ExpiryDate HAVING SUM(Quantity) > 0), " & _
            "Totals AS (SELECT i.ItemID, i.ItemName, i.ItemType, i.Location, i.Price, i.UnitID, u.UnitName, i.LowStockLevel, " & _
            "ISNULL(SUM(CASE WHEN b.ExpiryDate < @today THEN 0 ELSE b.Quantity END), 0) AS Stock, " & _
            "MIN(CASE WHEN b.ExpiryDate >= @today THEN b.ExpiryDate END) AS NextExpiry, " & _
            "MAX(CASE WHEN b.ExpiryDate < @today THEN 1 ELSE 0 END) AS IsExpired, ISNULL(SUM(CASE WHEN b.ExpiryDate < @today THEN b.Quantity END), 0) AS ExpiredQty " & _
            "FROM Items i JOIN Units u ON u.UnitID = i.UnitID LEFT JOIN Batches b ON b.ItemID = i.ItemID " & _
            "GROUP BY i.ItemID, i.ItemName, i.ItemType, i.Location, i.Price, i.UnitID, u.UnitName, i.LowStockLevel), " & _
            "Flags AS (SELECT *, CASE WHEN LowStockLevel > 0 AND Stock <= LowStockLevel THEN 1 ELSE 0 END AS IsLow, " & _
            "CASE WHEN NextExpiry <= DATEADD(DAY, 30, @today) THEN 1 ELSE 0 END AS IsSoon FROM Totals) " & _
            "SELECT ItemID, ItemName, ItemType, Location, Price, Stock, UnitID, UnitName, LowStockLevel, NextExpiry, IsLow, IsSoon, IsExpired, ExpiredQty, DATEDIFF(DAY, @today, NextExpiry) AS DaysLeft, " & _
            "ISNULL(STUFF(CASE WHEN IsLow = 1 AND Stock = 0 THEN ', Out of stock' WHEN IsLow = 1 THEN ', Low stock' ELSE '' END + " & _
            "CASE WHEN IsExpired = 1 THEN ', Has expired stock' ELSE '' END + CASE WHEN IsSoon = 1 THEN ', Expires soon' ELSE '' END, 1, 2, ''), 'OK') AS Status " & _
            "FROM Flags WHERE @s = '' OR CHARINDEX(@s, ItemName) > 0 OR CHARINDEX(@s, Location) > 0 OR CHARINDEX(@s, ItemType) > 0 ORDER BY CASE WHEN IsLow + IsSoon + IsExpired > 0 THEN 0 ELSE 1 END, ItemName", _
            New SqlParameter("@s", search))
    End Function

    Public Function CountAlerts() As Integer
        Return GetItems("").Select("Status <> 'OK'").Length
    End Function

    ' id 0 adds an item. Types: Consumable, Equipment, or Retail (sold on the Counter sales page).
    Public Sub SaveItem(ByVal id As Integer, ByVal name As String, ByVal unitId As Integer, ByVal lowStockLevel As Decimal, _
                        ByVal itemType As String, ByVal location As String, ByVal price As Decimal)
        Dim sql As String
        If id = 0 Then
            sql = "INSERT INTO Items (ItemName, UnitID, LowStockLevel, ItemType, Location, Price) VALUES (@name, @unit, @low, @type, @location, @price)"
        Else
            sql = "UPDATE Items SET ItemName = @name, UnitID = @unit, LowStockLevel = @low, ItemType = @type, Location = @location, Price = @price WHERE ItemID = @id"
        End If
        Db.Execute(sql, New SqlParameter("@name", name), New SqlParameter("@unit", unitId), New SqlParameter("@low", lowStockLevel), _
            New SqlParameter("@type", itemType), New SqlParameter("@location", location), New SqlParameter("@price", price), New SqlParameter("@id", id))
    End Sub

    ' Refused by the database when the item has stock records.
    Public Sub DeleteItem(ByVal id As Integer)
        Db.Execute("DELETE FROM Items WHERE ItemID = @id", New SqlParameter("@id", id))
    End Sub

    Public Function GetUnits() As DataTable
        Return Db.GetTable("SELECT UnitID, UnitName FROM Units ORDER BY UnitName")
    End Function

    Public Sub AddUnit(ByVal name As String)
        Db.Execute("INSERT INTO Units (UnitName) VALUES (@name)", New SqlParameter("@name", name))
    End Sub

    ' What is left for each expiry date, earliest first. Expired stock is in GetExpired.
    Public Function GetBatches(ByVal itemId As Integer) As DataTable
        Return Db.GetTable("SELECT ExpiryDate, SUM(Quantity) AS Quantity " & _
            "FROM StockMoves WHERE ItemID = @item AND (ExpiryDate IS NULL OR ExpiryDate >= CAST(GETDATE() AS DATE)) GROUP BY ExpiryDate HAVING SUM(Quantity) > 0 ORDER BY ISNULL(ExpiryDate, '9999-12-31')", New SqlParameter("@item", itemId))
    End Function

    Public Function GetMoves(ByVal itemId As Integer) As DataTable
        Return Db.GetTable("SELECT TOP 500 m.MovedAt, m.Reason, m.Quantity, m.ExpiryDate, u.FullName AS RecordedBy " & _
            "FROM StockMoves m JOIN Users u ON u.UserID = m.UserID WHERE m.ItemID = @item ORDER BY m.MoveID DESC", New SqlParameter("@item", itemId))
    End Function

    ' expiry is a Date, or DBNull for no expiry.
    Public Sub StockIn(ByVal itemId As Integer, ByVal quantity As Decimal, ByVal expiry As Object)
        Db.Execute("INSERT INTO StockMoves (ItemID, Quantity, ExpiryDate, Reason, UserID) VALUES (@item, @quantity, @expiry, 'Stock in', @user)", _
            New SqlParameter("@item", itemId), New SqlParameter("@quantity", quantity), ExpiryParameter(expiry), New SqlParameter("@user", CurrentUserId))
    End Sub

    ' Takes stock with this expiry date. The lock stops two PCs from taking the same stock.
    Public Sub StockOut(ByVal itemId As Integer, ByVal quantity As Decimal, ByVal expiry As Object, ByVal reason As String)
        Db.Execute("SET XACT_ABORT ON; BEGIN TRAN; " & _
            "EXEC sp_getapplock @Resource = 'DentalClinicStock', @LockMode = 'Exclusive', @LockOwner = 'Transaction'; " & _
            "IF @expiry < CAST(GETDATE() AS DATE) THROW 50001, 'This stock is expired. Only an admin can delete it, under Expired items.', 1; " & _
            "IF @quantity > (SELECT ISNULL(SUM(Quantity), 0) FROM StockMoves WHERE ItemID = @item AND (ExpiryDate = @expiry OR (ExpiryDate IS NULL AND @expiry IS NULL))) " & _
            "THROW 50001, 'There is not enough stock with this expiry date.', 1; " & _
            "INSERT INTO StockMoves (ItemID, Quantity, ExpiryDate, Reason, UserID) VALUES (@item, -@quantity, @expiry, @reason, @user); COMMIT;", _
            New SqlParameter("@item", itemId), New SqlParameter("@quantity", quantity), ExpiryParameter(expiry), _
            New SqlParameter("@reason", reason), New SqlParameter("@user", CurrentUserId))
    End Sub

    Public Function GetExpired() As DataTable
        Return Db.GetTable("SELECT i.ItemID, i.ItemName, i.Location, m.ExpiryDate, SUM(m.Quantity) AS Quantity, u.UnitName " & _
            "FROM StockMoves m JOIN Items i ON i.ItemID = m.ItemID JOIN Units u ON u.UnitID = i.UnitID WHERE m.ExpiryDate < CAST(GETDATE() AS DATE) " & _
            "GROUP BY i.ItemID, i.ItemName, i.Location, m.ExpiryDate, u.UnitName HAVING SUM(m.Quantity) > 0 ORDER BY m.ExpiryDate, i.ItemName")
    End Function

    ' Admin only. Takes out all that is left, and keeps a record of who did it.
    Public Sub DeleteExpired(ByVal itemId As Integer, ByVal expiry As Date)
        Db.Execute("SET XACT_ABORT ON; BEGIN TRAN; " & _
            "EXEC sp_getapplock @Resource = 'DentalClinicStock', @LockMode = 'Exclusive', @LockOwner = 'Transaction'; " & _
            "IF NOT EXISTS (SELECT 1 FROM Users WHERE UserID = @user AND Role = 'Admin') THROW 50001, 'Only an admin can delete expired items.', 1; " & _
            "INSERT INTO StockMoves (ItemID, Quantity, ExpiryDate, Reason, UserID) SELECT ItemID, -SUM(Quantity), ExpiryDate, 'Expired or damaged', @user " & _
            "FROM StockMoves WHERE ItemID = @item AND ExpiryDate = @expiry AND ExpiryDate < CAST(GETDATE() AS DATE) GROUP BY ItemID, ExpiryDate HAVING SUM(Quantity) > 0; COMMIT;", _
            New SqlParameter("@item", itemId), ExpiryParameter(expiry), New SqlParameter("@user", CurrentUserId))
    End Sub

    Private Function ExpiryParameter(ByVal expiry As Object) As SqlParameter
        Dim result As New SqlParameter("@expiry", SqlDbType.Date)
        result.Value = expiry
        Return result
    End Function

End Module
