Imports System.Data.SqlClient
Imports System.IO
Imports System.Text

' Database work for a patient's consultations, treatments and PDF files.
Module HistoryRepository

    Private Const MaxFileBytes As Integer = 10 * 1024 * 1024 ' 10 MB

    Public Function GetRecords(ByVal patientId As Integer) As DataTable
        Return Db.GetTable("SELECT h.RecordID, h.VisitDate, s.Kind, s.ServiceName, h.Notes, u.FullName AS RecordedBy " & _
            "FROM HistoryRecords h JOIN Services s ON s.ServiceID = h.ServiceID JOIN Users u ON u.UserID = h.UserID " & _
            "WHERE h.PatientID = @patient ORDER BY h.VisitDate DESC, h.RecordID DESC", New SqlParameter("@patient", patientId))
    End Function

    Public Sub AddRecord(ByVal patientId As Integer, ByVal serviceId As Integer, ByVal visitDate As Date, ByVal notes As String)
        Db.Execute("INSERT INTO HistoryRecords (PatientID, ServiceID, VisitDate, Notes, UserID) VALUES (@patient, @service, @date, @notes, @user)", _
            New SqlParameter("@patient", patientId), _
            New SqlParameter("@service", serviceId), _
            New SqlParameter("@date", visitDate.Date), _
            New SqlParameter("@notes", notes), _
            New SqlParameter("@user", CurrentUserId))
    End Sub

    Public Sub DeleteRecord(ByVal recordId As Integer)
        Db.Execute("DELETE FROM HistoryRecords WHERE RecordID = @id", New SqlParameter("@id", recordId))
    End Sub

    Public Function GetFiles(ByVal patientId As Integer) As DataTable
        Return Db.GetTable("SELECT f.FileID, f.FileName, f.AddedAt, u.FullName AS AddedBy " & _
            "FROM PatientFiles f JOIN Users u ON u.UserID = f.UserID " & _
            "WHERE f.PatientID = @patient ORDER BY f.FileID DESC", New SqlParameter("@patient", patientId))
    End Function

    ' Returns "" when the file was saved, otherwise the reason. Only real PDF files are accepted.
    Public Function AddFile(ByVal patientId As Integer, ByVal fileName As String) As String
        If New FileInfo(fileName).Length > MaxFileBytes Then Return "The file is larger than 10 MB."
        Dim content() As Byte = File.ReadAllBytes(fileName)
        If Path.GetExtension(fileName).ToLowerInvariant() <> ".pdf" OrElse _
            Not Encoding.ASCII.GetString(content, 0, Math.Min(content.Length, 1024)).Contains("%PDF-") Then Return "Only PDF files can be added."

        Db.Execute("INSERT INTO PatientFiles (PatientID, FileName, Content, UserID) VALUES (@patient, @name, @content, @user)", _
            New SqlParameter("@patient", patientId), _
            New SqlParameter("@name", Path.GetFileName(fileName)), _
            New SqlParameter("@content", content), _
            New SqlParameter("@user", CurrentUserId))
        Return ""
    End Function

    Public Sub DeleteFile(ByVal fileId As Integer)
        Db.Execute("DELETE FROM PatientFiles WHERE FileID = @id", New SqlParameter("@id", fileId))
    End Sub

    ' Copies the PDF to a temporary folder so the PDF viewer can open it.
    Public Function SaveTempCopy(ByVal fileId As Integer) As String
        Dim found As DataTable = Db.GetTable("SELECT Content FROM PatientFiles WHERE FileID = @id", New SqlParameter("@id", fileId))
        Directory.CreateDirectory(TempFolder())
        Dim copy As String = Path.Combine(TempFolder(), fileId.ToString() & "-" & Guid.NewGuid().ToString("N") & ".pdf")
        File.WriteAllBytes(copy, CType(found.Rows(0)("Content"), Byte()))
        Return copy
    End Function

    ' Runs at login and when the program closes, so patient files do not stay on the PC.
    Public Sub DeleteTempCopies()
        If Not Directory.Exists(TempFolder()) Then Return
        For Each copy As String In Directory.GetFiles(TempFolder())
            Try
                File.Delete(copy)
            Catch ex As IOException
                ' Still open in the PDF viewer; it is deleted next time.
            End Try
        Next
    End Sub

    Private Function TempFolder() As String
        Return Path.Combine(Path.GetTempPath(), "DentalClinic")
    End Function

End Module
