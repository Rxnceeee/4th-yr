Imports System.Data.SqlClient

' The connection to the SERVER PC. All database access goes through this module.
Module Connection

    ' ================= CONFIGURE HERE =================
    Public Const DatabasePassword As String = "rancerios123" ' the password you chose in Setup-Server
    Public Const ServerIP As String = "192.168.10.200"
    Public Const ServerPort As String = "1433"
    Public Const DatabaseName As String = "StudentDB"
    Public Const DatabaseUser As String = "student_app"
    ' ==================================================

    Public ConnectionString As String = "Data Source=" & ServerIP & "," & ServerPort & ";Initial Catalog=" & DatabaseName & _
        ";User ID=" & DatabaseUser & ";Password=" & DatabasePassword & ";Connect Timeout=5;Encrypt=True;TrustServerCertificate=True"

    Public Function GetTable(ByVal sql As String, ByVal ParamArray args() As SqlParameter) As DataTable
        Using con As New SqlConnection(ConnectionString), cmd As New SqlCommand(sql, con)
            cmd.Parameters.AddRange(args)
            Dim table As New DataTable()
            con.Open()
            Using reader As SqlDataReader = cmd.ExecuteReader()
                table.Load(reader)
            End Using
            Return table
        End Using
    End Function

    Public Sub Execute(ByVal sql As String, ByVal ParamArray args() As SqlParameter)
        Using con As New SqlConnection(ConnectionString), cmd As New SqlCommand(sql, con)
            cmd.Parameters.AddRange(args)
            con.Open()
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' Says what to check when something goes wrong.
    Public Function Explain(ByVal ex As SqlException) As String
        If ex.Number = 18456 Then Return "The server refused the login: this program has a different password. On the server PC, run Build-App.cmd with the password from Setup-Server, then copy Client\App to this PC again."
        If ex.Number = 4060 Then Return "The database was not found. Run StudentDatabase.sql on the server PC."
        If ex.Class >= 20 Then Return "The server PC (" & ServerIP & ") cannot be reached." & vbCrLf & vbCrLf & _
            "Check that it is on, the cable is connected, and Setup-Server and Setup-Client were run."
        Return "Database problem:" & vbCrLf & ex.Message
    End Function

End Module