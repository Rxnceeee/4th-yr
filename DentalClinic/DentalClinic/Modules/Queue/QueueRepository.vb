Imports System.Data.SqlClient

' Database work for booking and the daily queue.
' Status order: Waiting > In treatment > For billing > Done (or Cancelled while waiting).
Module QueueRepository

    Public Function GetServices() As DataTable
        Return Db.GetTable("SELECT ServiceID, CASE WHEN Kind = 'Treatment' THEN 'Treatment: ' ELSE '' END + ServiceName AS Label " & _
            "FROM Services ORDER BY Kind, ServiceName")
    End Function

    Public Function GetDay(ByVal day As Date) As DataTable
        Return Db.GetTable("SELECT q.QueueID, q.PatientID, q.QueueNumber, p.FullName, s.ServiceName, q.Status, ISNULL(u.FullName, '') AS Dentist " & _
            "FROM QueueEntries q JOIN Patients p ON p.PatientID = q.PatientID JOIN Services s ON s.ServiceID = q.ServiceID LEFT JOIN Users u ON u.UserID = q.DentistID " & _
            "WHERE q.QueueDate = @day ORDER BY q.QueueNumber", New SqlParameter("@day", day.Date))
    End Function

    Public Function GetForPatient(ByVal patientId As Integer) As DataTable
        Return Db.GetTable("SELECT q.QueueID, q.QueueDate, q.QueueNumber, s.ServiceName, q.Status " & _
            "FROM QueueEntries q JOIN Services s ON s.ServiceID = q.ServiceID " & _
            "WHERE q.PatientID = @patient ORDER BY q.QueueDate DESC, q.QueueNumber DESC", New SqlParameter("@patient", patientId))
    End Function

    ' Adds the patient to that day's queue and returns the queue number.
    ' The lock stops two PCs from giving out the same number.
    Public Function Book(ByVal patientId As Integer, ByVal serviceId As Integer, ByVal day As Date) As Integer
        Dim result As DataTable = Db.GetTable("INSERT INTO QueueEntries (PatientID, ServiceID, QueueDate, QueueNumber, Status) " & _
            "OUTPUT inserted.QueueNumber " & _
            "SELECT @patient, @service, @day, ISNULL(MAX(QueueNumber), 0) + 1, 'Waiting' " & _
            "FROM QueueEntries WITH (UPDLOCK, HOLDLOCK) WHERE QueueDate = @day", _
            New SqlParameter("@patient", patientId), New SqlParameter("@service", serviceId), New SqlParameter("@day", day.Date))
        Return CInt(result.Rows(0)(0))
    End Function

    ' Does nothing if another PC already changed the status. A dentist who starts a treatment becomes the patient's dentist.
    Public Sub ChangeStatus(ByVal queueId As Integer, ByVal fromStatus As String, ByVal toStatus As String)
        Db.Execute("UPDATE QueueEntries SET Status = @to, DentistID = CASE WHEN @to = 'In treatment' AND @role = 'Dentist' THEN @user ELSE DentistID END " & _
            "WHERE QueueID = @id AND Status = @from", _
            New SqlParameter("@role", CurrentRole), New SqlParameter("@user", CurrentUserId), _
            New SqlParameter("@to", toStatus), New SqlParameter("@id", queueId), New SqlParameter("@from", fromStatus))
    End Sub

End Module
