Imports System.Data.SqlClient

' The one discount used on a bill. Problem explains why it cannot be used.
Public Class Discount
    Public Kind As String = "None" ' None, Senior, PWD or Promo (a coupon or sale)
    Public DiscountId As Integer
    Public Percent As Decimal
    Public Reference As String = "" ' Senior/PWD ID number or coupon code
    Public Problem As String = ""

    Public Function AmountFor(ByVal subtotal As Decimal) As Decimal
        If Problem <> "" Then Return 0
        Return Math.Round(subtotal * Percent / 100D, 2, MidpointRounding.AwayFromZero)
    End Function
End Class

' Database work for coupons and sales, and the discount rules.
Module DiscountRepository

    Private Const SeniorAndPwdPercent As Decimal = 20D
    Private Const ValidNow As String = "IsActive = 1 AND StartsAt <= GETDATE() AND (EndsAt IS NULL OR GETDATE() < DATEADD(MINUTE, 1, EndsAt))"

    Public Function GetAll() As DataTable
        Return Db.GetTable("SELECT DiscountID, DiscountName, Code, DiscountPercent, MinimumSpend, StartsAt, EndsAt, " & _
            "CASE WHEN IsActive = 1 THEN 'Active' ELSE 'Disabled' END AS Status FROM Discounts ORDER BY DiscountID DESC")
    End Function

    ' id 0 adds a discount. An empty code makes it a sale; endsAt Nothing means no expiry.
    Public Sub Save(ByVal id As Integer, ByVal name As String, ByVal code As String, ByVal percent As Decimal, ByVal minimum As Decimal, _
                    ByVal startsAt As Date, ByVal endsAt As Date?, ByVal active As Boolean)
        Dim sql As String
        If id = 0 Then
            sql = "INSERT INTO Discounts (DiscountName, Code, DiscountPercent, MinimumSpend, StartsAt, EndsAt, IsActive) VALUES (@name, @code, @percent, @minimum, @starts, @ends, @active)"
        Else
            sql = "UPDATE Discounts SET DiscountName = @name, Code = @code, DiscountPercent = @percent, MinimumSpend = @minimum, StartsAt = @starts, EndsAt = @ends, IsActive = @active WHERE DiscountID = @id"
        End If
        Dim ends As New SqlParameter("@ends", SqlDbType.DateTime)
        If endsAt.HasValue Then ends.Value = endsAt.Value Else ends.Value = DBNull.Value
        Db.Execute(sql, _
            New SqlParameter("@name", name), _
            New SqlParameter("@code", code), _
            New SqlParameter("@percent", percent), _
            New SqlParameter("@minimum", minimum), _
            New SqlParameter("@starts", startsAt), _
            ends, _
            New SqlParameter("@active", active), _
            New SqlParameter("@id", id))
    End Sub

    ' The discount list on the Billing page. Sales that are running now are added at the end.
    Public Function GetChoices() As DataTable
        Return Db.GetTable("SELECT 'None' AS Choice, N'No discount' AS Label, 0 AS SortOrder " & _
            "UNION ALL SELECT 'Senior', N'Senior citizen (20%)', 1 " & _
            "UNION ALL SELECT 'PWD', N'PWD (20%)', 2 " & _
            "UNION ALL SELECT 'Coupon', N'Coupon code', 3 " & _
            "UNION ALL SELECT CAST(DiscountID AS VARCHAR(10)), DiscountName + N' (' + CAST(CAST(DiscountPercent AS FLOAT) AS NVARCHAR(10)) + N'%)', 4 " & _
            "FROM Discounts WHERE Code = '' AND " & ValidNow & " ORDER BY SortOrder, Label")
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
            result.Reference = reference
            found = Db.GetTable("SELECT DiscountID, DiscountPercent, MinimumSpend FROM Discounts WHERE Code = @code AND " & ValidNow, New SqlParameter("@code", reference))
        Else
            found = Db.GetTable("SELECT DiscountID, DiscountPercent, MinimumSpend FROM Discounts WHERE DiscountID = @id AND Code = '' AND " & ValidNow, New SqlParameter("@id", CInt(choice)))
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

End Module
