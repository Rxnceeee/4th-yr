Imports System.IO

Public Class Photo

    ' Turns an uploaded picture into a small square photo that an asp:Image can show.
    ' Returns "" if the file is not a picture.
    Public Shared Function ToImageUrl(ByVal upload As FileUpload) As String
        Try
            Using original As Drawing.Image = Drawing.Image.FromStream(upload.PostedFile.InputStream)
                Rotate(original)

                ' Cut a square from the middle
                Dim side As Integer = Math.Min(original.Width, original.Height)
                Dim part As New Drawing.Rectangle((original.Width - side) \ 2, (original.Height - side) \ 2, side, side)

                Using small As New Drawing.Bitmap(400, 400)
                    Using g As Drawing.Graphics = Drawing.Graphics.FromImage(small)
                        g.Clear(Drawing.Color.White)
                        g.InterpolationMode = Drawing.Drawing2D.InterpolationMode.HighQualityBicubic
                        g.DrawImage(original, New Drawing.Rectangle(0, 0, 400, 400), part, Drawing.GraphicsUnit.Pixel)
                    End Using

                    Using result As New MemoryStream()
                        small.Save(result, Drawing.Imaging.ImageFormat.Jpeg)
                        Return "data:image/jpeg;base64," & Convert.ToBase64String(result.ToArray())
                    End Using
                End Using
            End Using
        Catch ex As ArgumentException
            Return ""
        End Try
    End Function

    ' Phones save some photos sideways, with a note (274) that says how to turn them
    Private Shared Sub Rotate(ByVal picture As Drawing.Image)
        If Array.IndexOf(picture.PropertyIdList, 274) < 0 Then Return

        Select Case picture.GetPropertyItem(274).Value(0)
            Case 3
                picture.RotateFlip(Drawing.RotateFlipType.Rotate180FlipNone)
            Case 6
                picture.RotateFlip(Drawing.RotateFlipType.Rotate90FlipNone)
            Case 8
                picture.RotateFlip(Drawing.RotateFlipType.Rotate270FlipNone)
        End Select
    End Sub

End Class
