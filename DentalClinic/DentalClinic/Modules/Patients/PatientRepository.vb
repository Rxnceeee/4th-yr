Imports System.Data.SqlClient

' Database work for patient records.
Module PatientRepository

    Public Function Search(ByVal text As String) As DataTable
        Return Db.GetTable("SELECT PatientID, FullName, Phone, BirthDate, Notes FROM Patients " & _
            "WHERE @s = '' OR CHARINDEX(@s, FullName) > 0 OR CHARINDEX(@s, Phone) > 0 ORDER BY FullName", _
            New SqlParameter("@s", text))
    End Function

    ' For drop-down lists. The first choice has ID 0, so nobody is picked by accident.
    Public Function GetChoices() As DataTable
        Return Db.GetTable("SELECT 0 AS PatientID, N'Choose a patient' AS FullName, 0 AS SortOrder " & _
            "UNION ALL SELECT PatientID, FullName, 1 FROM Patients ORDER BY SortOrder, FullName")
    End Function

    Public Function GetOne(ByVal id As Integer) As DataRow
        Return Db.GetTable("SELECT FullName, Phone, BirthDate, Notes FROM Patients WHERE PatientID = @id", New SqlParameter("@id", id)).Rows(0)
    End Function

    ' id 0 adds a patient.
    Public Sub Save(ByVal id As Integer, ByVal fullName As String, ByVal phone As String, ByVal birthDate As Date, ByVal notes As String)
        Dim sql As String
        If id = 0 Then
            sql = "INSERT INTO Patients (FullName, Phone, BirthDate, Notes) VALUES (@name, @phone, @birth, @notes)"
        Else
            sql = "UPDATE Patients SET FullName = @name, Phone = @phone, BirthDate = @birth, Notes = @notes WHERE PatientID = @id"
        End If
        Db.Execute(sql, _
            New SqlParameter("@name", fullName), _
            New SqlParameter("@phone", phone), _
            New SqlParameter("@birth", birthDate), _
            New SqlParameter("@notes", notes), _
            New SqlParameter("@id", id))
    End Sub

    ' Also deletes the patient's login. If the patient has visits, nothing is deleted.
    Public Sub Delete(ByVal id As Integer)
        Db.Execute("SET XACT_ABORT ON; BEGIN TRAN; DELETE FROM Users WHERE PatientID = @id; DELETE FROM Patients WHERE PatientID = @id; COMMIT", New SqlParameter("@id", id))
    End Sub

End Module
