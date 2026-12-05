' Figures for the admin dashboard. "Last 30 days" means today and the 29 days before it.
Module DashboardRepository

    ' One row: patients today, money collected today and this month, and the visits waiting for payment.
    Public Function GetFigures() As DataRow
        Return Db.GetTable("DECLARE @today DATE = GETDATE(); DECLARE @month DATE = DATEADD(DAY, 1 - DAY(@today), @today); " & _
            "SELECT (SELECT COUNT(*) FROM QueueEntries WHERE QueueDate = @today AND Status <> 'Cancelled') AS PatientsToday, " & _
            "(SELECT COUNT(*) FROM QueueEntries WHERE QueueDate = @today AND Status = 'Waiting') AS WaitingNow, " & _
            "ISNULL((SELECT SUM(Total) FROM Bills WHERE PaidAt >= @today), 0) + ISNULL((SELECT SUM(Total) FROM Sales WHERE SoldAt >= @today), 0) AS CollectedToday, " & _
            "ISNULL((SELECT SUM(Total) FROM Bills WHERE PaidAt >= @month), 0) + ISNULL((SELECT SUM(Total) FROM Sales WHERE SoldAt >= @month), 0) AS CollectedMonth, " & _
            "(SELECT COUNT(*) FROM QueueEntries WHERE Status = 'For billing') AS Unpaid, " & _
            "ISNULL((SELECT SUM(s.Price) FROM QueueEntries q JOIN Services s ON s.ServiceID = q.ServiceID WHERE q.Status = 'For billing'), 0) + " & _
            "ISNULL((SELECT SUM(s.Price) FROM AddedServices a JOIN QueueEntries q ON q.QueueID = a.QueueID JOIN Services s ON s.ServiceID = a.ServiceID WHERE q.Status = 'For billing'), 0) AS UnpaidAmount").Rows(0)
    End Function

    ' Money collected each day of the last 30 days, oldest first: patient bills and counter sales.
    Public Function GetDaily() As DataTable
        Return Db.GetTable("DECLARE @today DATE = GETDATE(); " & _
            "WITH Days AS (SELECT TOP 30 DATEADD(DAY, 1 - ROW_NUMBER() OVER (ORDER BY (SELECT NULL)), @today) AS Day FROM sys.all_objects) " & _
            "SELECT d.Day, " & _
            "ISNULL((SELECT SUM(Total) FROM Bills WHERE PaidAt >= d.Day AND PaidAt < DATEADD(DAY, 1, d.Day)), 0) AS Bills, " & _
            "ISNULL((SELECT SUM(Total) FROM Sales WHERE SoldAt >= d.Day AND SoldAt < DATEADD(DAY, 1, d.Day)), 0) AS Sales " & _
            "FROM Days d ORDER BY d.Day")
    End Function

    ' The 6 services paid for most often in the last 30 days.
    Public Function GetTopServices() As DataTable
        Return Db.GetTable("SELECT TOP 6 i.ServiceName, COUNT(*) AS Times FROM BillItems i JOIN Bills b ON b.BillID = i.BillID " & _
            "WHERE b.PaidAt >= DATEADD(DAY, -29, CAST(GETDATE() AS DATE)) GROUP BY i.ServiceName ORDER BY COUNT(*) DESC, i.ServiceName")
    End Function

    ' The 6 counter items sold most in the last 30 days.
    Public Function GetTopItems() As DataTable
        Return Db.GetTable("SELECT TOP 6 i.ItemName, SUM(i.Quantity) AS Sold FROM SaleItems i JOIN Sales s ON s.SaleID = i.SaleID " & _
            "WHERE s.SoldAt >= DATEADD(DAY, -29, CAST(GETDATE() AS DATE)) GROUP BY i.ItemName ORDER BY SUM(i.Quantity) DESC, i.ItemName")
    End Function

End Module
