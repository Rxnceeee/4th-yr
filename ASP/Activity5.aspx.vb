Partial Class Activity5
    Inherits System.Web.UI.Page

    Protected Sub btnCompute_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCompute.Click
        Dim total As Decimal = GetTotal()

        If total > 0 Then
            lblTotal.Text = "Total: " & Peso(total)
        End If
    End Sub

    Protected Sub btnAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        Dim total As Decimal = GetTotal()
        If total = 0 Then Return

        Dim product As String = ddlProduct.SelectedValue
        Dim price As Decimal = Val(product)

        ' ViewState remembers how many of each product are already in the order
        Dim quantity As Integer = CInt(ViewState("Qty" & product)) + CInt(txtQuantity.Text)

        If quantity > 1000 Then
            lblError.Text = "The order can only have up to 1000 of each product."
            lblError.Visible = True
            Return
        End If

        ViewState("Qty" & product) = quantity

        Dim line As String = quantity & " x " & ddlProduct.SelectedItem.Text & " = " & Peso(price * quantity)

        ' If the product is already in the order, update its line instead of adding a new one
        Dim item As ListItem = lstOrder.Items.FindByValue(product)
        If item Is Nothing Then
            lstOrder.Items.Add(New ListItem(line, product))
        Else
            item.Text = line
        End If

        ' ViewState also remembers the total of the whole order
        ViewState("OrderTotal") = CDec(ViewState("OrderTotal")) + total
        lblOrderTotal.Text = "Order total: " & Peso(ViewState("OrderTotal"))
        pnlOrder.Visible = True
    End Sub

    Protected Sub btnPay_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPay.Click
        Dim total As Decimal = CDec(ViewState("OrderTotal"))
        Dim cash As Decimal

        If Not Decimal.TryParse(txtCash.Text, cash) OrElse cash < total Then
            lblPayError.Text = "Please enter at least " & Peso(total) & "."
            lblPayError.Visible = True
            Return
        End If

        For Each item As ListItem In lstOrder.Items
            lstReceipt.Items.Add(item.Text)
        Next

        lblDate.Text = Date.Now.ToString("MMMM d, yyyy h:mm tt")
        lblPaidTotal.Text = Peso(total)
        lblCash.Text = Peso(cash)
        lblChange.Text = Peso(cash - total)
        pnlReceipt.Visible = True

        ClearOrder()

        ' Scroll to the receipt
        ClientScript.RegisterStartupScript(Me.GetType(), "scroll", "document.getElementById('pnlReceipt').scrollIntoView({ block: 'nearest' });", True)
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        ClearOrder()
    End Sub

    Private Sub ClearOrder()
        For Each item As ListItem In lstOrder.Items
            ViewState.Remove("Qty" & item.Value)
        Next

        lstOrder.Items.Clear()
        ViewState("OrderTotal") = 0
        txtCash.Text = ""
        txtQuantity.Text = ""
        pnlOrder.Visible = False
    End Sub

    ' Price x quantity, or 0 if the quantity is wrong
    Private Function GetTotal() As Decimal
        Dim quantity As Integer

        If Not Integer.TryParse(txtQuantity.Text, quantity) OrElse quantity < 1 OrElse quantity > 1000 Then
            lblError.Text = "Please enter a quantity from 1 to 1000."
            lblError.Visible = True
            Return 0
        End If

        Dim price As Decimal = Val(ddlProduct.SelectedValue)
        Return price * quantity
    End Function

    ' 8369 is the peso sign
    Private Function Peso(ByVal amount As Decimal) As String
        Return ChrW(8369) & amount.ToString("N2")
    End Function

End Class
