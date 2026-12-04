Imports System.Data.SqlClient

' Database work for user accounts and login.
Module UserRepository

    Public Function AnyUsers() As Boolean
        Return Db.GetTable("SELECT TOP 1 UserID FROM Users").Rows.Count > 0
    End Function

    Public Function GetAll() As DataTable
        Return Db.GetTable("SELECT UserID, FullName, Username, Role, CASE WHEN IsActive = 1 THEN 'Active' ELSE 'Disabled' END AS Status " & _
            "FROM Users WHERE Role <> 'Patient' ORDER BY FullName")
    End Function

    ' Returns "" when the login worked, otherwise the reason. Five wrong tries lock the account for 5 minutes.
    Public Function Login(ByVal username As String, ByVal password As String) As String
        Dim found As DataTable = Db.GetTable("SELECT UserID, FullName, Role, ISNULL(PatientID, 0) AS PatientID, PasswordHash, PasswordSalt, " & _
            "CASE WHEN LockedUntil > GETDATE() THEN 1 ELSE 0 END AS Locked " & _
            "FROM Users WHERE Username = @username AND IsActive = 1", New SqlParameter("@username", username))
        If found.Rows.Count = 0 Then Return "Wrong username or password."

        Dim user As DataRow = found.Rows(0)
        Dim id As Integer = CInt(user("UserID"))
        If CInt(user("Locked")) = 1 Then Return "Too many wrong tries. Please try again in 5 minutes."

        If Not Passwords.Hash(password, CType(user("PasswordSalt"), Byte())).SequenceEqual(CType(user("PasswordHash"), Byte())) Then
            Db.Execute("UPDATE Users SET " & _
                "LockedUntil = CASE WHEN FailedLogins >= 4 THEN DATEADD(MINUTE, 5, GETDATE()) END, " & _
                "FailedLogins = CASE WHEN FailedLogins >= 4 THEN 0 ELSE FailedLogins + 1 END WHERE UserID = @id", New SqlParameter("@id", id))
            Return "Wrong username or password."
        End If

        Db.Execute("UPDATE Users SET FailedLogins = 0, LockedUntil = NULL WHERE UserID = @id", New SqlParameter("@id", id))
        CurrentUserId = id
        CurrentUserName = user("FullName").ToString()
        CurrentRole = user("Role").ToString()
        CurrentPatientId = CInt(user("PatientID"))
        Return ""
    End Function

    ' id 0 adds a user. When editing, an empty password keeps the old one.
    Public Sub Save(ByVal id As Integer, ByVal fullName As String, ByVal username As String, ByVal role As String, ByVal active As Boolean, ByVal password As String, Optional ByVal patientId As Integer = 0)
        Dim sql As String
        If id = 0 Then
            sql = "INSERT INTO Users (FullName, Username, Role, IsActive, PasswordHash, PasswordSalt, PatientID) VALUES (@name, @username, @role, @active, @hash, @salt, NULLIF(@patient, 0))"
        Else
            sql = "UPDATE Users SET FullName = @name, Username = @username, Role = @role, IsActive = @active"
            If password <> "" Then sql &= ", PasswordHash = @hash, PasswordSalt = @salt, FailedLogins = 0, LockedUntil = NULL"
            sql &= " WHERE UserID = @id"
        End If
        Dim salt() As Byte = Passwords.NewSalt()
        Db.Execute(sql, _
            New SqlParameter("@name", fullName), _
            New SqlParameter("@username", username), _
            New SqlParameter("@role", role), _
            New SqlParameter("@active", active), _
            New SqlParameter("@hash", Passwords.Hash(password, salt)), _
            New SqlParameter("@salt", salt), _
            New SqlParameter("@patient", patientId), _
            New SqlParameter("@id", id))
    End Sub

    Private Function FindPatientLogin(ByVal patientId As Integer) As DataTable
        Return Db.GetTable("SELECT UserID, Username FROM Users WHERE PatientID = @patient", New SqlParameter("@patient", patientId))
    End Function

    Public Function GetPatientUsername(ByVal patientId As Integer) As String
        Dim found As DataTable = FindPatientLogin(patientId)
        If found.Rows.Count = 0 Then Return ""
        Return found.Rows(0)("Username").ToString()
    End Function

    Public Sub SavePatientLogin(ByVal patientId As Integer, ByVal fullName As String, ByVal username As String, ByVal password As String)
        Dim found As DataTable = FindPatientLogin(patientId)
        Dim userId As Integer = 0
        If found.Rows.Count > 0 Then userId = CInt(found.Rows(0)("UserID"))
        Save(userId, fullName, username, "Patient", True, password, patientId)
    End Sub

    ' True when no other active admin would be left to manage users.
    Public Function IsLastAdmin(ByVal id As Integer) As Boolean
        Return Db.GetTable("SELECT UserID FROM Users WHERE Role = 'Admin' AND IsActive = 1 AND UserID <> @id", New SqlParameter("@id", id)).Rows.Count = 0
    End Function

End Module
