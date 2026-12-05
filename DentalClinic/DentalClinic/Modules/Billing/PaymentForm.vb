' Asks how much the patient paid and shows the change. The bill is saved only after Confirm payment.
Public Class PaymentForm

    Public PatientName As String
    Public AmountDue As Decimal

    ' The amount the patient handed over.
    Public ReadOnly Property Cash As Decimal
        Get
            Return NumberBox.Value(txtCash)
        End Get
    End Property

    Private Sub PaymentForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        NumberBox.Allow(txtCash, 2)
        Look.AddStyle(btnConfirm)
        lblPatient.Text = PatientName
        lblDue.Text = Peso(AmountDue)
        ShowChange()
    End Sub

    Private Sub txtCash_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCash.TextChanged
        ShowChange()
    End Sub

    ' The change, or how much is still missing.
    Private Sub ShowChange()
        Dim problem As String = ""
        If Cash > NumberBox.Largest Then
            problem = "The amount paid is too large."
        ElseIf Cash < AmountDue Then
            problem = If(txtCash.Text = "", "Enter the amount the patient paid.", "Short by " & Peso(AmountDue - Cash) & ".")
        End If
        lblChange.Text = Peso(If(problem = "", Cash - AmountDue, 0D))
        lblProblem.Text = problem
        btnConfirm.Enabled = (problem = "")
    End Sub

    ' The patient paid the exact amount.
    Private Sub btnExact_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExact.Click
        NumberBox.SetValue(txtCash, AmountDue, "0.00")
        If AmountDue = 0 Then txtCash.Text = "0"
        txtCash.Focus()
        txtCash.SelectionStart = txtCash.Text.Length
    End Sub

    Private Sub btnConfirm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConfirm.Click
        DialogResult = DialogResult.OK
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        DialogResult = DialogResult.Cancel
    End Sub

End Class
