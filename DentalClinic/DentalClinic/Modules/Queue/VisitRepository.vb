Imports System.Data.SqlClient

' Database work for the services of one visit.
' Waiting: services can be added and removed. In treatment: dentist and admin can add. For billing: only admin can add.
Module VisitRepository

    ' The booked service (AddedID 0), then the added ones.
    Public Function GetItems(ByVal queueId As Integer) As DataTable
        Return Db.GetTable("SELECT i.AddedID, s.ServiceID, s.ServiceName, s.Price FROM " & _
            "(SELECT 0 AS AddedID, ServiceID FROM QueueEntries WHERE QueueID = @queue " & _
            "UNION ALL SELECT AddedID, ServiceID FROM AddedServices WHERE QueueID = @queue) i " & _
            "JOIN Services s ON s.ServiceID = i.ServiceID ORDER BY i.AddedID", New SqlParameter("@queue", queueId))
    End Function

    Public Function CanAdd(ByVal status As String) As Boolean
        Select Case status
            Case "Waiting" : Return CurrentRole <> "Patient"
            Case "In treatment" : Return CurrentRole = "Dentist" OrElse CurrentRole = "Admin"
            Case "For billing" : Return CurrentRole = "Admin"
            Case Else : Return False
        End Select
    End Function

    ' status is what this PC shows. If another PC changed it, nothing is added.
    Public Sub AddService(ByVal queueId As Integer, ByVal status As String, ByVal serviceId As Integer)
        If Not CanAdd(status) Then Return
        Db.Execute("INSERT INTO AddedServices (QueueID, ServiceID) SELECT QueueID, @service FROM QueueEntries WITH (UPDLOCK) WHERE QueueID = @queue AND Status = @status; " & _
            "IF @@ROWCOUNT = 0 THROW 50001, 'This visit was changed on another PC. Please open it again.', 1;", _
            New SqlParameter("@queue", queueId), New SqlParameter("@status", status), New SqlParameter("@service", serviceId))
    End Sub

    ' Only before treatment starts. If the booked service is removed, the first added one takes its place.
    Public Sub RemoveService(ByVal queueId As Integer, ByVal addedId As Integer)
        Db.Execute("SET XACT_ABORT ON; BEGIN TRAN; " & _
            "IF NOT EXISTS (SELECT 1 FROM QueueEntries WITH (UPDLOCK) WHERE QueueID = @queue AND Status = 'Waiting') " & _
            "THROW 50001, 'Services can only be removed before treatment starts.', 1; " & _
            "IF @added = 0 BEGIN " & _
            "SELECT TOP 1 @added = AddedID FROM AddedServices WHERE QueueID = @queue ORDER BY AddedID; " & _
            "IF @added = 0 THROW 50001, 'A visit needs at least one service. Add the right one first, then remove this one.', 1; " & _
            "UPDATE QueueEntries SET ServiceID = (SELECT ServiceID FROM AddedServices WHERE AddedID = @added) WHERE QueueID = @queue; END; " & _
            "DELETE FROM AddedServices WHERE AddedID = @added AND QueueID = @queue; COMMIT;", _
            New SqlParameter("@queue", queueId), New SqlParameter("@added", addedId))
    End Sub

    ' Gives today's first waiting patient to this dentist, unless the dentist is still treating someone.
    ' The lock stops two dentists from getting the same patient.
    Public Sub TakeNext(ByVal dentistId As Integer)
        Db.Execute("SET XACT_ABORT ON; BEGIN TRAN; " & _
            "EXEC sp_getapplock @Resource = 'DentalClinicQueue', @LockMode = 'Exclusive', @LockOwner = 'Transaction'; " & _
            "WITH NextPatient AS (SELECT TOP 1 Status, DentistID FROM QueueEntries " & _
            "WHERE QueueDate = CAST(GETDATE() AS DATE) AND Status = 'Waiting' ORDER BY QueueNumber) " & _
            "UPDATE NextPatient SET Status = 'In treatment', DentistID = @dentist " & _
            "WHERE NOT EXISTS (SELECT 1 FROM QueueEntries WHERE Status = 'In treatment' AND DentistID = @dentist); COMMIT;", _
            New SqlParameter("@dentist", dentistId))
    End Sub

    ' The patients this dentist is treating now, and those started by staff or admin.
    Public Function GetInTreatment() As DataTable
        Return Db.GetTable("SELECT q.QueueID, q.PatientID, q.QueueNumber, p.FullName, p.BirthDate, p.Notes " & _
            "FROM QueueEntries q JOIN Patients p ON p.PatientID = q.PatientID " & _
            "WHERE q.Status = 'In treatment' AND (q.DentistID = @user OR q.DentistID IS NULL) ORDER BY CASE WHEN q.DentistID IS NULL THEN 1 ELSE 0 END, q.QueueDate, q.QueueNumber", _
            New SqlParameter("@user", CurrentUserId))
    End Function

End Module
