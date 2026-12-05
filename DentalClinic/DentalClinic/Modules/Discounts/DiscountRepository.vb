Imports System.Data.SqlClient

' The one discount used on a bill. Problem explains why it cannot be used.
Public Class Discount
    Public Kind As String = "None" ' None, Senior, PWD or Promo (a coupon or sale)
    Public DiscountId As Integer
    Public Percent As Decimal
    Public Reference As String = "" ' Senior/PWD ID number, coupon code or stub code
    Public StubId As Integer ' the scanned stub, 0 when none
    Public Problem As String = ""

    Public Function AmountFor(ByVal subtotal As Decimal) As Decimal
        If Problem <> "" Then Return 0
        Return Math.Round(subtotal * Percent / 100D, 2, MidpointRounding.AwayFromZero)
    End Function
End Class

' Database work for coupons and sales, and the discount rules.
Module DiscountRepository

    Private Const SeniorAndPwdPercent As Decimal = 20D
    Private Const NoStubs As String = " AND NOT EXISTS (SELECT 1 FROM DiscountStubs s WHERE s.DiscountID = Discounts.DiscountID)"
    Private Const ValidNow As String = "IsActive = 1 AND StartsAt <= GETDATE() AND (EndsAt IS NULL OR GETDATE() < DATEADD(MINUTE, 1, EndsAt))"

    Public Function GetAll() As DataTable
        Return Db.GetTable("SELECT d.DiscountID, d.DiscountName, d.Code, d.DiscountPercent, d.MinimumSpend, d.StartsAt, d.EndsAt, " & _
            "CASE WHEN d.IsActive = 1 THEN 'Active' ELSE 'Disabled' END AS Status, " & _
            "CASE WHEN st.Made IS NULL THEN '' ELSE CAST(st.Made AS VARCHAR(10)) + ' (' + CAST(st.Printed AS VARCHAR(10)) + ' printed, ' + CAST(st.Used AS VARCHAR(10)) + ' used)' END AS Stubs, " & _
            "ISNULL(st.Made, 0) AS StubCount FROM Discounts d OUTER APPLY (SELECT COUNT(*) AS Made, COUNT(s.PrintedAt) AS Printed, COUNT(s.UsedAt) AS Used " & _
            "FROM DiscountStubs s WHERE s.DiscountID = d.DiscountID HAVING COUNT(*) > 0) st ORDER BY d.DiscountID DESC")
    End Function

    ' id 0 adds a discount. An empty code makes it a sale (unless it has stubs); endsAt Nothing means no expiry. Returns its ID.
    Public Function Save(ByVal id As Integer, ByVal name As String, ByVal code As String, ByVal percent As Decimal, ByVal minimum As Decimal, _
                    ByVal startsAt As Date, ByVal endsAt As Date?, ByVal active As Boolean) As Integer
        Dim sql As String
        If id = 0 Then
            sql = "INSERT INTO Discounts (DiscountName, Code, DiscountPercent, MinimumSpend, StartsAt, EndsAt, IsActive) VALUES (@name, @code, @percent, @minimum, @starts, @ends, @active); SELECT CAST(SCOPE_IDENTITY() AS INT)"
        Else
            sql = "UPDATE Discounts SET DiscountName = @name, Code = @code, DiscountPercent = @percent, MinimumSpend = @minimum, StartsAt = @starts, EndsAt = @ends, IsActive = @active WHERE DiscountID = @id; SELECT @id"
        End If
        Dim ends As New SqlParameter("@ends", SqlDbType.DateTime)
        If endsAt.HasValue Then ends.Value = endsAt.Value Else ends.Value = DBNull.Value
        Return CInt(Db.GetTable(sql, _
            New SqlParameter("@name", name), _
            New SqlParameter("@code", code), _
            New SqlParameter("@percent", percent), _
            New SqlParameter("@minimum", minimum), _
            New SqlParameter("@starts", startsAt), _
            ends, _
            New SqlParameter("@active", active), _
            New SqlParameter("@id", id)).Rows(0)(0))
    End Function

    ' The discount list on the Billing page. Sales that are running now are added at the end.
    Public Function GetChoices() As DataTable
        Return Db.GetTable("SELECT 'None' AS Choice, N'No discount' AS Label, 0 AS SortOrder " & _
            "UNION ALL SELECT 'Senior', N'Senior citizen (20%)', 1 " & _
            "UNION ALL SELECT 'PWD', N'PWD (20%)', 2 " & _
            "UNION ALL SELECT 'Coupon', N'Coupon or stub', 3 " & _
            "UNION ALL SELECT CAST(DiscountID AS VARCHAR(10)), DiscountName + N' (' + CAST(CAST(DiscountPercent AS FLOAT) AS NVARCHAR(10)) + N'%)', 4 " & _
            "FROM Discounts WHERE Code = '' AND " & ValidNow & NoStubs & " ORDER BY SortOrder, Label")
    End Function

    ' How a used discount is written on screen, for example "Senior discount 20% (ID SC-123)".
    Public Function Describe(ByVal kind As String, ByVal percent As Decimal, ByVal reference As String) As String
        Select Case kind
            Case "None" : Return "No discount"
            Case "Senior", "PWD" : Return kind & " discount " & percent.ToString("0.##") & "% (ID " & reference & ")"
            Case Else : Return If(reference <> "", "Coupon " & reference, "Sale discount") & " " & percent.ToString("0.##") & "%"
        End Select
    End Function

    Public Function IsSenior(ByVal birthDate As Date) As Boolean
        Return birthDate.AddYears(60) <= Date.Today
    End Function

    ' Applies the rules for one choice from GetChoices.
    Public Function Check(ByVal choice As String, ByVal reference As String, ByVal subtotal As Decimal, ByVal birthDate As Date) As Discount
        Dim result As New Discount()
        Select Case choice
            Case "None"
                Return result
            Case "Senior", "PWD"
                result.Kind = choice
                result.Percent = SeniorAndPwdPercent
                result.Reference = reference
                If choice = "Senior" AndAlso Not IsSenior(birthDate) Then
                    result.Problem = "This patient is under 60."
                ElseIf choice = "PWD" AndAlso reference = "" Then
                    result.Problem = "Enter the PWD ID number."
                End If
                Return result
        End Select

        ' A coupon (found by its code) or a sale (found by its ID)
        result.Kind = "Promo"
        If choice = "Coupon" AndAlso reference = "" Then
            result.Problem = "Enter the coupon code."
            Return result
        End If
        Dim found As DataTable
        If choice = "Coupon" Then
            Dim code As String = reference.ToUpperInvariant()
            Dim stub As DataTable = Db.GetTable("SELECT s.StubID, s.PrintedAt, s.UsedAt, s.BillID, s.SaleID, d.DiscountID, d.DiscountPercent, d.MinimumSpend, " & _
                "CASE WHEN " & ValidNow & " THEN 1 ELSE 0 END AS IsValid FROM DiscountStubs s JOIN Discounts d ON d.DiscountID = s.DiscountID WHERE s.StubCode = @code", _
                New SqlParameter("@code", code))
            If stub.Rows.Count > 0 Then Return CheckStub(result, stub.Rows(0), code, subtotal)
            result.Reference = reference
            found = Db.GetTable("SELECT DiscountID, DiscountPercent, MinimumSpend FROM Discounts WHERE Code = @code AND " & ValidNow & NoStubs, New SqlParameter("@code", reference))
        Else
            found = Db.GetTable("SELECT DiscountID, DiscountPercent, MinimumSpend FROM Discounts WHERE DiscountID = @id AND Code = '' AND " & ValidNow & NoStubs, New SqlParameter("@id", CInt(choice)))
        End If
        If found.Rows.Count = 0 Then
            result.Problem = "This discount is not valid now."
        ElseIf subtotal < CDec(found.Rows(0)("MinimumSpend")) Then
            result.Problem = "Needs a minimum spend of " & Peso(CDec(found.Rows(0)("MinimumSpend"))) & "."
        Else
            result.DiscountId = CInt(found.Rows(0)("DiscountID"))
            result.Percent = CDec(found.Rows(0)("DiscountPercent"))
        End If
        Return result
    End Function

    ' A scanned stub works once, only after it was printed, and only while its discount is valid.
    Private Function CheckStub(ByVal result As Discount, ByVal stub As DataRow, ByVal code As String, ByVal subtotal As Decimal) As Discount
        result.Reference = code
        If IsDBNull(stub("PrintedAt")) Then
            result.Problem = "This stub was never printed."
        ElseIf Not IsDBNull(stub("UsedAt")) Then
            result.Problem = "Stub already used on " & CDate(stub("UsedAt")).ToString("MMM d, yyyy") & _
                If(Not IsDBNull(stub("BillID")), " (bill no. " & stub("BillID").ToString() & ")", If(Not IsDBNull(stub("SaleID")), " (sale no. " & stub("SaleID").ToString() & ")", "")) & "."
        ElseIf CInt(stub("IsValid")) = 0 Then
            result.Problem = "This discount is not valid now."
        ElseIf subtotal < CDec(stub("MinimumSpend")) Then
            result.Problem = "Needs a minimum spend of " & Peso(CDec(stub("MinimumSpend"))) & "."
        Else
            result.DiscountId = CInt(stub("DiscountID"))
            result.Percent = CDec(stub("DiscountPercent"))
            result.StubId = CInt(stub("StubID"))
        End If
        Return result
    End Function

End Module
