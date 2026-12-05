Public Class Form1

    Private firstMenuTop As Integer ' where the first menu button goes
    Private menuTop As Integer

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' The window cannot be resized, so make it fit on smaller screens.
        lblBrand.Text = ClinicName
        lblTagline.Text = ClinicTagline
        Dim area As Rectangle = Screen.FromControl(Me).WorkingArea
        Me.Size = New Size(Math.Min(Me.Width, area.Width), Math.Min(Me.Height, area.Height))
        Me.CenterToScreen()
        firstMenuTop = btnQueue.Top
        If Not ConnectToServer() OrElse Not Login() Then Me.Close()
    End Sub

    Private Function ConnectToServer() As Boolean
        LoadConnection()
        If Db.TestConnection() = "" Then Return True
        Using form As New ConnectionForm()
            Return form.ShowDialog() = DialogResult.OK
        End Using
    End Function

    Private Sub Form1_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        HistoryRepository.DeleteTempCopies()
    End Sub

    Private Function Login() As Boolean
        HistoryRepository.DeleteTempCopies()
        Using form As New LoginForm()
            If form.ShowDialog() <> DialogResult.OK Then Return False
        End Using
        DentistReady = False
        lblUserName.Text = CurrentUserName
        lblUserRole.Text = CurrentRole
        lblInitials.Text = Initials(CurrentUserName)
        btnQueue.Text = If(CurrentRole = "Patient", "My bookings", "Queue")
        btnPatients.Text = If(CurrentRole = "Patient", "My profile", "Patients")
        Dim admin As Boolean = (CurrentRole = "Admin")
        Dim desk As Boolean = admin OrElse CurrentRole = "Staff"
        menuTop = firstMenuTop
        ShowMenu(btnDashboard, admin)
        ShowMenu(btnQueue, True)
        ShowMenu(btnPatients, True)
        ShowMenu(btnBilling, desk)
        ShowMenu(btnTreatment, CurrentRole = "Dentist")
        ShowMenu(btnCounter, desk)
        ShowMenu(btnInventory, desk)
        ShowMenu(btnServices, admin)
        ShowMenu(btnDiscounts, admin)
        ShowMenu(btnUsers, admin)
        ' Patients start on their profile, dentists on their current patient, admins on the dashboard, staff on the queue.
        If CurrentRole = "Patient" Then
            btnPatients.Checked = True
            ShowPatients()
        ElseIf CurrentRole = "Dentist" Then
            btnTreatment.Checked = True
            ShowPage(New TreatmentPage())
        ElseIf admin Then
            btnDashboard.Checked = True
            ShowPage(New DashboardPage())
        Else
            btnQueue.Checked = True
            ShowQueue()
        End If
        Return True
    End Function

    ' The menu buttons a user can see are stacked from the top, so hidden ones leave no gap.
    Private Sub ShowMenu(ByVal button As Control, ByVal show As Boolean)
        button.Visible = show
        If Not show Then Return
        button.Top = menuTop
        menuTop += 52
    End Sub

    ' "Ana Santos" becomes "AS".
    Private Function Initials(ByVal name As String) As String
        Dim words() As String = name.Split(New Char() {" "c}, StringSplitOptions.RemoveEmptyEntries)
        Dim result As String = words(0).Substring(0, 1)
        If words.Length > 1 Then result &= words(words.Length - 1).Substring(0, 1)
        Return result.ToUpper()
    End Function

    Private Sub ShowQueue()
        If CurrentRole = "Patient" Then
            ShowPage(New BookingPage())
        Else
            ShowPage(New QueuePage())
        End If
    End Sub

    Private Sub ShowPatients()
        If CurrentRole = "Patient" Then
            ShowPage(New ProfilePage())
        Else
            ShowPage(New PatientsPage())
        End If
    End Sub

    Private Sub btnLogout_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLogout.Click
        Me.Hide()
        ClearPage()
        If Login() Then
            Me.Show()
        Else
            Me.Close()
        End If
    End Sub

    Private Sub btnQueue_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnQueue.Click
        ShowQueue()
    End Sub

    Private Sub btnPatients_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPatients.Click
        ShowPatients()
    End Sub

    Private Sub btnBilling_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBilling.Click
        ShowPage(New BillingPage())
    End Sub

    Private Sub btnTreatment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTreatment.Click
        ShowPage(New TreatmentPage())
    End Sub

    Private Sub btnDashboard_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDashboard.Click
        ShowPage(New DashboardPage())
    End Sub

    Private Sub btnCounter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCounter.Click
        ShowPage(New CounterPage())
    End Sub

    Private Sub btnInventory_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInventory.Click
        ShowPage(New InventoryPage())
    End Sub

    ' The menu shows how many items are low, expired or expiring soon.
    Public Sub ShowStockAlerts()
        If CurrentRole <> "Admin" AndAlso CurrentRole <> "Staff" Then Return
        Try
            Dim alerts As Integer = InventoryRepository.CountAlerts()
            btnInventory.Text = "Inventory" & If(alerts > 0, " (" & alerts & ")", "")
        Catch ex As System.Data.SqlClient.SqlException
            ' The page being opened shows the problem.
        End Try
    End Sub

    Private Sub btnServices_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnServices.Click
        ShowPage(New ServicesPage())
    End Sub

    Private Sub btnDiscounts_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDiscounts.Click
        ShowPage(New DiscountsPage())
    End Sub

    Private Sub btnUsers_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUsers.Click
        ShowPage(New UsersPage())
    End Sub

    ' Replaces the page on the right side of the window.
    Private Sub ShowPage(ByVal page As UserControl)
        ClearPage()
        page.Dock = DockStyle.Fill
        pnlContent.Controls.Add(page)
        ShowStockAlerts()
    End Sub

    Private Sub ClearPage()
        While pnlContent.Controls.Count > 0
            pnlContent.Controls(0).Dispose()
        End While
    End Sub

End Class
