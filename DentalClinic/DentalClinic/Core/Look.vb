Imports Guna.UI2.WinForms

' Button colors used on every page: green for adding something new, yellow for changing something that exists.
' "light" is for the smaller buttons beside a box, like "Add" or "Edit item".
Module Look

    Public Sub AddStyle(ByVal button As Guna2Button, Optional ByVal light As Boolean = False)
        If light Then
            Colorize(button, Color.FromArgb(220, 252, 231), Color.FromArgb(187, 247, 208), Color.FromArgb(22, 101, 52))
        Else
            Colorize(button, Color.FromArgb(21, 128, 61), Color.FromArgb(22, 101, 52), Color.White)
        End If
    End Sub

    Public Sub EditStyle(ByVal button As Guna2Button, Optional ByVal light As Boolean = False)
        If light Then
            Colorize(button, Color.FromArgb(254, 249, 195), Color.FromArgb(254, 240, 138), Color.FromArgb(113, 63, 18))
        Else
            Colorize(button, Color.FromArgb(250, 204, 21), Color.FromArgb(234, 179, 8), Color.FromArgb(66, 32, 6))
        End If
    End Sub

    Private Sub Colorize(ByVal button As Guna2Button, ByVal fill As Color, ByVal hover As Color, ByVal ink As Color)
        button.FillColor = fill
        button.HoverState.FillColor = hover
        button.ForeColor = ink
        button.HoverState.ForeColor = ink
        If button.Image IsNot Nothing Then button.Image = Tint(button.Image, ink)
    End Sub

    ' The same icon, drawn in the button's text color.
    Private Function Tint(ByVal image As Image, ByVal ink As Color) As Image
        Using source As New Bitmap(image)
            Dim result As New Bitmap(source.Width, source.Height)
            For x As Integer = 0 To source.Width - 1
                For y As Integer = 0 To source.Height - 1
                    result.SetPixel(x, y, Color.FromArgb(source.GetPixel(x, y).A, ink))
                Next
            Next
            Return result
        End Using
    End Function

End Module
