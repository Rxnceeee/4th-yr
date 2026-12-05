Imports System.Data.SqlClient

' All database access goes through this module.
Module Db

    Public Function GetTable(ByVal sql As String, ByVal ParamArray args() As SqlParameter) As DataTable
        Using con As New SqlConnection(ConnectionString()), cmd As New SqlCommand(sql, con)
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
        Using con As New SqlConnection(ConnectionString()), cmd As New SqlCommand(sql, con)
            cmd.Parameters.AddRange(args)
            con.Open()
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' Returns "" when the server can be reached, otherwise the reason.
    Public Function TestConnection() As String
        Try
            Using con As New SqlConnection(ConnectionString())
                con.Open()
            End Using
            Return ""
        Catch ex As SqlException
            Return ex.Message
        End Try
    End Function

    Public Sub ShowError(ByVal ex As SqlException)
        Dim message As String
        Select Case ex.Number
            Case 547
                If ex.Message.Contains("dbo.StockMoves") OrElse ex.Message.Contains("dbo.SaleItems") Then
                    message = "This item has stock records and cannot be deleted. To stop its low stock alert, set the alert level to 0."
                Else
                    message = "This patient has visits, history or files and cannot be deleted."
                End If
            Case 2601, 2627
                If ex.Message.Contains("UX_QueueEntries_Open") Then
                    message = "This patient is already in the queue for that day."
                ElseIf ex.Message.Contains("dbo.Services") Then
                    message = "That service already exists."
                ElseIf ex.Message.Contains("dbo.Items") Then
                    message = "That item already exists."
                ElseIf ex.Message.Contains("dbo.Units") Then
                    message = "That unit already exists."
                ElseIf ex.Message.Contains("dbo.DiscountStubs") Then
                    message = "Stubs were being made on two PCs at once. Please save again."
                ElseIf ex.Message.Contains("dbo.Discounts") Then
                    message = "That coupon code is already used."
                Else
                    message = "That username is already taken."
                End If
            Case 50001 : message = ex.Message
            Case Else : message = "Database problem:" & vbCrLf & ex.Message
        End Select
        MessageBox.Show(message, "Dental Clinic", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

End Module
