Imports Guna.UI2.WinForms

' The eye at the right of a password box shows or hides what was typed.
Module PasswordEye

    Public Sub Add(ByVal ParamArray boxes() As Guna2TextBox)
        For Each box As Guna2TextBox In boxes
            box.UseSystemPasswordChar = True
            box.IconRight = My.Resources.icon_eye_gray
            box.IconRightCursor = Cursors.Hand
            AddHandler box.IconRightClick, AddressOf ShowOrHide
        Next
    End Sub

    Private Sub ShowOrHide(ByVal sender As Object, ByVal e As EventArgs)
        Dim box As Guna2TextBox = CType(sender, Guna2TextBox)
        box.UseSystemPasswordChar = Not box.UseSystemPasswordChar
        box.IconRight = If(box.UseSystemPasswordChar, My.Resources.icon_eye_gray, My.Resources.icon_eyehide_gray)
        box.Focus()
        box.SelectionStart = box.Text.Length ' keep typing at the end
        box.SelectionLength = 0
    End Sub

End Module