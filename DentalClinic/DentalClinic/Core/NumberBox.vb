Imports System.Globalization
Imports System.Text
Imports Guna.UI2.WinForms

' Text boxes for prices and quantities: they take digits and, when decimals are allowed, one decimal point.
' Letters and other characters cannot be typed, and are removed from pasted text.
Module NumberBox

    Public Const Largest As Decimal = 999999.99D

    Public Sub Allow(ByVal box As Guna2TextBox, ByVal decimals As Integer)
        box.Tag = decimals
        box.MaxLength = 10
        AddHandler box.KeyPress, AddressOf Box_KeyPress
        AddHandler box.TextChanged, AddressOf Box_TextChanged
    End Sub

    Private Sub Box_KeyPress(ByVal sender As Object, ByVal e As KeyPressEventArgs)
        Dim box As Guna2TextBox = CType(sender, Guna2TextBox)
        If Char.IsControl(e.KeyChar) OrElse (e.KeyChar >= "0"c AndAlso e.KeyChar <= "9"c) Then Return
        If e.KeyChar = "."c AndAlso CInt(box.Tag) > 0 AndAlso Not box.Text.Contains(".") Then Return
        e.Handled = True
    End Sub

    Private Sub Box_TextChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim box As Guna2TextBox = CType(sender, Guna2TextBox)
        Dim cleaned As String = Clean(box.Text, CInt(box.Tag))
        If cleaned = box.Text Then Return
        Dim at As Integer = box.SelectionStart
        box.Text = cleaned
        box.SelectionStart = Math.Min(at, cleaned.Length)
    End Sub

    ' "1a2.345" becomes "12.34" when 2 decimals are allowed.
    Public Function Clean(ByVal text As String, ByVal decimals As Integer) As String
        Dim result As New StringBuilder()
        Dim seenPoint As Boolean = False
        Dim after As Integer = 0
        For Each c As Char In text
            If c >= "0"c AndAlso c <= "9"c Then
                If seenPoint Then
                    If after >= decimals Then Continue For
                    after += 1
                End If
                result.Append(c)
            ElseIf c = "."c AndAlso decimals > 0 AndAlso Not seenPoint Then
                seenPoint = True
                result.Append(c)
            End If
        Next
        Return result.ToString()
    End Function

    ' The number in the box. An empty box is 0.
    Public Function Value(ByVal box As Guna2TextBox) As Decimal
        Dim number As Decimal
        If Decimal.TryParse(box.Text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, number) Then Return number
        Return 0
    End Function

    ' Shows a number in the box. Prices use the format "0.00"; 0 leaves the box empty.
    Public Sub SetValue(ByVal box As Guna2TextBox, ByVal number As Decimal, Optional ByVal format As String = "0.##")
        box.Text = If(number = 0, "", number.ToString(format, CultureInfo.InvariantCulture))
    End Sub

    ' Returns "" when the number is fine, otherwise what to tell the user.
    Public Function Problem(ByVal box As Guna2TextBox, ByVal what As String, ByVal mustBeAboveZero As Boolean) As String
        If mustBeAboveZero AndAlso Value(box) <= 0 Then Return "Please enter the " & what & "."
        If Value(box) > Largest Then Return "The " & what & " is too large."
        Return ""
    End Function

End Module
