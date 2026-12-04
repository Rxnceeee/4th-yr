Imports System.Data.SqlClient
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.IO

' Adding and listing students.
Module Students

    Private Const PhotoSize As Integer = 400 ' longest side, in pixels

    ' Newest first.
    Public Function GetAll() As DataTable
        Return Connection.GetTable("SELECT student_id AS ID, photo AS Photo, name AS Name, age AS Age, gender AS Gender, address AS Address, " & _
            "contact AS Contact, course AS Course, year_level AS Year FROM students ORDER BY student_id DESC")
    End Function

    Public Sub Add(ByVal name As String, ByVal age As Integer, ByVal gender As String, ByVal address As String, _
                   ByVal contact As String, ByVal course As String, ByVal yearLevel As String, ByVal photo As Byte())
        Connection.Execute("INSERT INTO students (name, age, gender, address, contact, course, year_level, photo) " & _
            "VALUES (@name, @age, @gender, @address, @contact, @course, @year, @photo)", _
            New SqlParameter("@name", name), _
            New SqlParameter("@age", age), _
            New SqlParameter("@gender", gender), _
            New SqlParameter("@address", address), _
            New SqlParameter("@contact", contact), _
            New SqlParameter("@course", course), _
            New SqlParameter("@year", yearLevel), _
            New SqlParameter("@photo", photo))
    End Sub

    ' Makes the picture small enough to send quickly over the cable.
    Public Function ReadPhoto(ByVal fileName As String) As Byte()
        Using picture As Image = Image.FromFile(fileName)
            TurnUpright(picture)
            Dim scale As Double = Math.Min(1, PhotoSize / Math.Max(picture.Width, picture.Height))
            Dim width As Integer = Math.Max(1, CInt(picture.Width * scale))
            Dim height As Integer = Math.Max(1, CInt(picture.Height * scale))
            Using small As New Bitmap(width, height), canvas As Graphics = Graphics.FromImage(small), result As New MemoryStream()
                canvas.Clear(Color.White)
                canvas.InterpolationMode = InterpolationMode.HighQualityBicubic
                canvas.DrawImage(picture, 0, 0, width, height)
                small.Save(result, ImageFormat.Jpeg)
                Return result.ToArray()
            End Using
        End Using
    End Function

    ' Phones save photos sideways, with a note on how to turn them.
    Private Sub TurnUpright(ByVal picture As Image)
        Const Orientation As Integer = &H112
        If Not picture.PropertyIdList.Contains(Orientation) Then Return
        Select Case picture.GetPropertyItem(Orientation).Value(0)
            Case 3 : picture.RotateFlip(RotateFlipType.Rotate180FlipNone)
            Case 6 : picture.RotateFlip(RotateFlipType.Rotate90FlipNone)
            Case 8 : picture.RotateFlip(RotateFlipType.Rotate270FlipNone)
        End Select
    End Sub

End Module