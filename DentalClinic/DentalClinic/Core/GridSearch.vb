Imports System.Text

' The search boxes above the lists.
Module GridSearch

    ' Shows only the rows that contain the text in a visible text or number column.
    Public Sub Filter(ByVal grid As DataGridView, ByVal text As String)
        Dim table As DataTable = TryCast(grid.DataSource, DataTable)
        If table Is Nothing Then Return
        Dim conditions As New List(Of String)
        For Each column As DataGridViewColumn In grid.Columns
            Dim type As Type = table.Columns(column.DataPropertyName).DataType
            If column.Visible AndAlso (type Is GetType(String) OrElse type Is GetType(Integer)) Then
                conditions.Add("CONVERT([" & column.DataPropertyName & "], 'System.String') LIKE '%" & Escape(text.Trim()) & "%'")
            End If
        Next
        table.DefaultView.RowFilter = If(text.Trim() = "", "", String.Join(" OR ", conditions))
    End Sub

    ' Makes special characters work as normal text in a filter.
    Public Function Escape(ByVal text As String) As String
        Dim result As New StringBuilder()
        For Each letter As Char In text
            Select Case letter
                Case "["c, "]"c, "%"c, "*"c : result.Append("[").Append(letter).Append("]")
                Case "'"c : result.Append("''")
                Case Else : result.Append(letter)
            End Select
        Next
        Return result.ToString()
    End Function

End Module
