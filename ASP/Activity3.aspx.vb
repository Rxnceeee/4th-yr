Partial Class Activity3
    Inherits System.Web.UI.Page

    Protected Sub btnCalculate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCalculate.Click
        Dim num1 As Double
        Dim num2 As Double
        Dim result As Double
        Dim operation As String = ddlOperation.SelectedValue

        If Not Double.TryParse(txtNum1.Text, num1) OrElse Not Double.TryParse(txtNum2.Text, num2) Then
            lblResult.Text = "Please enter numbers only."
            Return
        End If

        If num2 = 0 AndAlso (operation = "/" OrElse operation = "mod") Then
            lblResult.Text = "Cannot divide by zero."
            Return
        End If

        Select Case operation
            Case "+"
                result = num1 + num2
            Case "-"
                result = num1 - num2
            Case "x"
                result = num1 * num2
            Case "/"
                result = num1 / num2
            Case "^"
                result = num1 ^ num2
            Case "mod"
                result = num1 Mod num2
        End Select

        lblResult.Text = "Result: " & result.ToString()

        ' Newest calculation goes on top
        lstHistory.Items.Insert(0, num1 & " " & operation & " " & num2 & " = " & result)
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        lstHistory.Items.Clear()
    End Sub

    Protected Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
        btnClear.Visible = lstHistory.Items.Count > 0
    End Sub

End Class
