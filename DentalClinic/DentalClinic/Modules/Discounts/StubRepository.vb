Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports System.Text

' Database work for discount stubs. Each stub has its own code, is printed once, and can be used once.
Module StubRepository

    Public Const MostStubs As Integer = 1000 ' per discount
    Private Const Letters As String = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789" ' no 0/O or 1/I, so a code can be typed from the paper

    Public Function GetDiscount(ByVal discountId As Integer) As DataRow
        Return Db.GetTable("SELECT DiscountID, DiscountName, DiscountPercent, MinimumSpend, StartsAt, EndsAt, IsActive FROM Discounts WHERE DiscountID = @id", _
                           New SqlParameter("@id", discountId)).Rows(0)
    End Function

    Public Function GetStubs(ByVal discountId As Integer) As DataTable
        Return Db.GetTable("SELECT s.StubID, s.StubNo, s.StubCode, " & _
            "CASE WHEN s.UsedAt IS NOT NULL THEN 'Used' WHEN s.PrintedAt IS NOT NULL THEN 'Printed' ELSE 'Not printed' END AS Status, " & _
            "s.PrintedAt, u.FullName AS PrintedBy, s.UsedAt, " & _
            "CASE WHEN s.BillID IS NOT NULL THEN 'Bill no. ' + CAST(s.BillID AS VARCHAR(10)) WHEN s.SaleID IS NOT NULL THEN 'Sale no. ' + CAST(s.SaleID AS VARCHAR(10)) ELSE '' END AS UsedOn " & _
            "FROM DiscountStubs s LEFT JOIN Users u ON u.UserID = s.PrintedBy WHERE s.DiscountID = @id ORDER BY s.StubNo", New SqlParameter("@id", discountId))
    End Function

    ' The highest stub number already printed, or 0.
    Public Function HighestPrinted(ByVal discountId As Integer) As Integer
        Return CInt(Db.GetTable("SELECT ISNULL(MAX(StubNo), 0) FROM DiscountStubs WHERE DiscountID = @id AND PrintedAt IS NOT NULL", _
                                New SqlParameter("@id", discountId)).Rows(0)(0))
    End Function

    ' Makes stubs no. 1 to count. Stubs above count that were not printed are removed; printed stubs always stay.
    Public Sub SetStubs(ByVal discountId As Integer, ByVal count As Integer)
        Db.Execute("DELETE FROM DiscountStubs WHERE DiscountID = @id AND StubNo > @count AND PrintedAt IS NULL", _
                   New SqlParameter("@id", discountId), New SqlParameter("@count", count))
        For tries As Integer = 1 To 20
            Dim have As New HashSet(Of Integer)
            For Each row As DataRow In Db.GetTable("SELECT StubNo FROM DiscountStubs WHERE DiscountID = @id", New SqlParameter("@id", discountId)).Rows
                have.Add(CInt(row(0)))
            Next
            Dim values As New StringBuilder()
            Dim codes As New HashSet(Of String)
            For number As Integer = 1 To count
                If have.Contains(number) Then Continue For
                Dim code As String = NewCode()
                While codes.Contains(code)
                    code = NewCode()
                End While
                codes.Add(code)
                If values.Length > 0 Then values.Append(", ")
                values.Append("(" & number & ", '" & code & "')") ' only digits and the letters above, so it is safe in the SQL
            Next
            If values.Length = 0 Then Return
            ' A code that is already used by another stub is skipped; the next round gives that stub a new code.
            Db.Execute("INSERT INTO DiscountStubs (DiscountID, StubNo, StubCode) SELECT @id, v.StubNo, v.StubCode FROM (VALUES " & values.ToString() & _
                       ") AS v (StubNo, StubCode) WHERE NOT EXISTS (SELECT 1 FROM DiscountStubs s WHERE s.StubCode = v.StubCode)", New SqlParameter("@id", discountId))
        Next
    End Sub

    ' A random code such as K7Q2-M9XA.
    Public Function NewCode() As String
        Dim bytes(7) As Byte
        Using random As New RNGCryptoServiceProvider()
            random.GetBytes(bytes)
        End Using
        Dim code As New StringBuilder()
        For i As Integer = 0 To 7
            If i = 4 Then code.Append("-")
            code.Append(Letters(bytes(i) Mod Letters.Length))
        Next
        Return code.ToString()
    End Function

    ' Marks the next stubs (lowest numbers first) as printed by this user and returns them.
    ' Stubs another PC is printing at the same moment are skipped, so a stub is never printed twice.
    Public Function Claim(ByVal discountId As Integer, ByVal count As Integer) As DataTable
        Return Db.GetTable("SET NOCOUNT ON; DECLARE @claimed TABLE (StubID INT, StubNo INT, StubCode VARCHAR(20)); " & _
            "WITH nextStubs AS (SELECT TOP (@count) StubID, StubNo, StubCode, PrintedAt, PrintedBy FROM DiscountStubs WITH (UPDLOCK, READPAST, ROWLOCK) " & _
            "WHERE DiscountID = @id AND PrintedAt IS NULL ORDER BY StubNo) " & _
            "UPDATE nextStubs SET PrintedAt = GETDATE(), PrintedBy = @user OUTPUT inserted.StubID, inserted.StubNo, inserted.StubCode INTO @claimed; " & _
            "SELECT StubID, StubNo, StubCode FROM @claimed ORDER BY StubNo", _
            New SqlParameter("@id", discountId), New SqlParameter("@count", count), New SqlParameter("@user", CurrentUserId))
    End Function

    ' Used when the printer refused the job: those stubs were not printed after all.
    Public Sub Release(ByVal claimed As DataTable)
        If claimed.Rows.Count = 0 Then Return
        Dim ids As New List(Of String)
        For Each row As DataRow In claimed.Rows
            ids.Add(CInt(row("StubID")).ToString())
        Next
        Db.Execute("UPDATE DiscountStubs SET PrintedAt = NULL, PrintedBy = NULL WHERE UsedAt IS NULL AND StubID IN (" & String.Join(",", ids.ToArray()) & ")")
    End Sub

End Module
