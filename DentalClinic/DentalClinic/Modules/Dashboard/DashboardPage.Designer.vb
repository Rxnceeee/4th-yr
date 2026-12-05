<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DashboardPage
    Inherits System.Windows.Forms.UserControl

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblToday = New System.Windows.Forms.Label()
        Me.btnRefresh = New Guna.UI2.WinForms.Guna2Button()
        Me.cardPatients = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblPatients = New System.Windows.Forms.Label()
        Me.lblPatientsValue = New System.Windows.Forms.Label()
        Me.lblPatientsNote = New System.Windows.Forms.Label()
        Me.cardToday = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblTodayCaption = New System.Windows.Forms.Label()
        Me.lblTodayValue = New System.Windows.Forms.Label()
        Me.lblTodayNote = New System.Windows.Forms.Label()
        Me.cardMonth = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblMonthCaption = New System.Windows.Forms.Label()
        Me.lblMonthValue = New System.Windows.Forms.Label()
        Me.lblMonthNote = New System.Windows.Forms.Label()
        Me.cardUnpaid = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblUnpaid = New System.Windows.Forms.Label()
        Me.lblUnpaidValue = New System.Windows.Forms.Label()
        Me.lblUnpaidNote = New System.Windows.Forms.Label()
        Me.cardDaily = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblDaily = New System.Windows.Forms.Label()
        Me.lblDailyNote = New System.Windows.Forms.Label()
        Me.btnTable = New Guna.UI2.WinForms.Guna2Button()
        Me.chartDaily = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.dgvDaily = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.cardServices = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblServices = New System.Windows.Forms.Label()
        Me.lblServicesNote = New System.Windows.Forms.Label()
        Me.chartServices = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.cardItems = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblItems = New System.Windows.Forms.Label()
        Me.lblItemsNote = New System.Windows.Forms.Label()
        Me.chartItems = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.cardPatients.SuspendLayout()
        Me.cardToday.SuspendLayout()
        Me.cardMonth.SuspendLayout()
        Me.cardUnpaid.SuspendLayout()
        Me.cardDaily.SuspendLayout()
        Me.cardServices.SuspendLayout()
        Me.cardItems.SuspendLayout()
        CType(Me.dgvDaily, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 21!)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblTitle.Location = New System.Drawing.Point(20, 18)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Dashboard"
        '
        'lblToday
        '
        Me.lblToday.AutoSize = True
        Me.lblToday.BackColor = System.Drawing.Color.Transparent
        Me.lblToday.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblToday.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblToday.Location = New System.Drawing.Point(176, 29)
        Me.lblToday.Name = "lblToday"
        Me.lblToday.TabIndex = 1
        Me.lblToday.Text = "Today"
        '
        'btnRefresh
        '
        Me.btnRefresh.BorderRadius = 8
        Me.btnRefresh.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnRefresh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRefresh.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnRefresh.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnRefresh.Location = New System.Drawing.Point(896, 20)
        Me.btnRefresh.Image = Global.DentalClinic.My.Resources.Resources.icon_refresh_azure
        Me.btnRefresh.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_refresh_gray
        Me.btnRefresh.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(130, 36)
        Me.btnRefresh.TabIndex = 2
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'cardPatients
        '
        Me.cardPatients.Controls.Add(Me.lblPatients)
        Me.cardPatients.Controls.Add(Me.lblPatientsValue)
        Me.cardPatients.Controls.Add(Me.lblPatientsNote)
        Me.cardPatients.BackColor = System.Drawing.Color.Transparent
        Me.cardPatients.BorderRadius = 12
        Me.cardPatients.FillColor = System.Drawing.Color.White
        Me.cardPatients.Location = New System.Drawing.Point(24, 70)
        Me.cardPatients.Name = "cardPatients"
        Me.cardPatients.Size = New System.Drawing.Size(237, 104)
        Me.cardPatients.TabIndex = 3
        '
        'lblPatients
        '
        Me.lblPatients.AutoSize = True
        Me.lblPatients.BackColor = System.Drawing.Color.Transparent
        Me.lblPatients.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblPatients.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblPatients.Location = New System.Drawing.Point(18, 11)
        Me.lblPatients.Name = "lblPatients"
        Me.lblPatients.TabIndex = 4
        Me.lblPatients.Text = "Patients today"
        '
        'lblPatientsValue
        '
        Me.lblPatientsValue.AutoSize = True
        Me.lblPatientsValue.BackColor = System.Drawing.Color.Transparent
        Me.lblPatientsValue.Font = New System.Drawing.Font("Segoe UI Semibold", 21!)
        Me.lblPatientsValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.lblPatientsValue.Location = New System.Drawing.Point(14, 34)
        Me.lblPatientsValue.Name = "lblPatientsValue"
        Me.lblPatientsValue.TabIndex = 5
        Me.lblPatientsValue.Text = "0"
        '
        'lblPatientsNote
        '
        Me.lblPatientsNote.AutoSize = True
        Me.lblPatientsNote.BackColor = System.Drawing.Color.Transparent
        Me.lblPatientsNote.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblPatientsNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblPatientsNote.Location = New System.Drawing.Point(18, 73)
        Me.lblPatientsNote.Name = "lblPatientsNote"
        Me.lblPatientsNote.TabIndex = 6
        '
        'cardToday
        '
        Me.cardToday.Controls.Add(Me.lblTodayCaption)
        Me.cardToday.Controls.Add(Me.lblTodayValue)
        Me.cardToday.Controls.Add(Me.lblTodayNote)
        Me.cardToday.BackColor = System.Drawing.Color.Transparent
        Me.cardToday.BorderRadius = 12
        Me.cardToday.FillColor = System.Drawing.Color.White
        Me.cardToday.Location = New System.Drawing.Point(279, 70)
        Me.cardToday.Name = "cardToday"
        Me.cardToday.Size = New System.Drawing.Size(237, 104)
        Me.cardToday.TabIndex = 7
        '
        'lblTodayCaption
        '
        Me.lblTodayCaption.AutoSize = True
        Me.lblTodayCaption.BackColor = System.Drawing.Color.Transparent
        Me.lblTodayCaption.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblTodayCaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblTodayCaption.Location = New System.Drawing.Point(18, 11)
        Me.lblTodayCaption.Name = "lblTodayCaption"
        Me.lblTodayCaption.TabIndex = 8
        Me.lblTodayCaption.Text = "Collected today"
        '
        'lblTodayValue
        '
        Me.lblTodayValue.AutoSize = True
        Me.lblTodayValue.BackColor = System.Drawing.Color.Transparent
        Me.lblTodayValue.Font = New System.Drawing.Font("Segoe UI Semibold", 21!)
        Me.lblTodayValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.lblTodayValue.Location = New System.Drawing.Point(14, 36)
        Me.lblTodayValue.Name = "lblTodayValue"
        Me.lblTodayValue.TabIndex = 9
        Me.lblTodayValue.Text = "0"
        Me.lblTodayValue.Font = New System.Drawing.Font("Segoe UI Semibold", 19!)
        '
        'lblTodayNote
        '
        Me.lblTodayNote.AutoSize = True
        Me.lblTodayNote.BackColor = System.Drawing.Color.Transparent
        Me.lblTodayNote.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblTodayNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblTodayNote.Location = New System.Drawing.Point(18, 73)
        Me.lblTodayNote.Name = "lblTodayNote"
        Me.lblTodayNote.TabIndex = 10
        Me.lblTodayNote.Text = "Patient bills and counter sales"
        '
        'cardMonth
        '
        Me.cardMonth.Controls.Add(Me.lblMonthCaption)
        Me.cardMonth.Controls.Add(Me.lblMonthValue)
        Me.cardMonth.Controls.Add(Me.lblMonthNote)
        Me.cardMonth.BackColor = System.Drawing.Color.Transparent
        Me.cardMonth.BorderRadius = 12
        Me.cardMonth.FillColor = System.Drawing.Color.White
        Me.cardMonth.Location = New System.Drawing.Point(534, 70)
        Me.cardMonth.Name = "cardMonth"
        Me.cardMonth.Size = New System.Drawing.Size(237, 104)
        Me.cardMonth.TabIndex = 11
        '
        'lblMonthCaption
        '
        Me.lblMonthCaption.AutoSize = True
        Me.lblMonthCaption.BackColor = System.Drawing.Color.Transparent
        Me.lblMonthCaption.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblMonthCaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblMonthCaption.Location = New System.Drawing.Point(18, 11)
        Me.lblMonthCaption.Name = "lblMonthCaption"
        Me.lblMonthCaption.TabIndex = 12
        Me.lblMonthCaption.Text = "Collected this month"
        '
        'lblMonthValue
        '
        Me.lblMonthValue.AutoSize = True
        Me.lblMonthValue.BackColor = System.Drawing.Color.Transparent
        Me.lblMonthValue.Font = New System.Drawing.Font("Segoe UI Semibold", 21!)
        Me.lblMonthValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.lblMonthValue.Location = New System.Drawing.Point(14, 36)
        Me.lblMonthValue.Name = "lblMonthValue"
        Me.lblMonthValue.TabIndex = 13
        Me.lblMonthValue.Text = "0"
        Me.lblMonthValue.Font = New System.Drawing.Font("Segoe UI Semibold", 19!)
        '
        'lblMonthNote
        '
        Me.lblMonthNote.AutoSize = True
        Me.lblMonthNote.BackColor = System.Drawing.Color.Transparent
        Me.lblMonthNote.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblMonthNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblMonthNote.Location = New System.Drawing.Point(18, 73)
        Me.lblMonthNote.Name = "lblMonthNote"
        Me.lblMonthNote.TabIndex = 14
        '
        'cardUnpaid
        '
        Me.cardUnpaid.Controls.Add(Me.lblUnpaid)
        Me.cardUnpaid.Controls.Add(Me.lblUnpaidValue)
        Me.cardUnpaid.Controls.Add(Me.lblUnpaidNote)
        Me.cardUnpaid.BackColor = System.Drawing.Color.Transparent
        Me.cardUnpaid.BorderRadius = 12
        Me.cardUnpaid.FillColor = System.Drawing.Color.White
        Me.cardUnpaid.Location = New System.Drawing.Point(789, 70)
        Me.cardUnpaid.Name = "cardUnpaid"
        Me.cardUnpaid.Size = New System.Drawing.Size(237, 104)
        Me.cardUnpaid.TabIndex = 15
        '
        'lblUnpaid
        '
        Me.lblUnpaid.AutoSize = True
        Me.lblUnpaid.BackColor = System.Drawing.Color.Transparent
        Me.lblUnpaid.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblUnpaid.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblUnpaid.Location = New System.Drawing.Point(18, 11)
        Me.lblUnpaid.Name = "lblUnpaid"
        Me.lblUnpaid.TabIndex = 16
        Me.lblUnpaid.Text = "Waiting for payment"
        '
        'lblUnpaidValue
        '
        Me.lblUnpaidValue.AutoSize = True
        Me.lblUnpaidValue.BackColor = System.Drawing.Color.Transparent
        Me.lblUnpaidValue.Font = New System.Drawing.Font("Segoe UI Semibold", 21!)
        Me.lblUnpaidValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.lblUnpaidValue.Location = New System.Drawing.Point(14, 34)
        Me.lblUnpaidValue.Name = "lblUnpaidValue"
        Me.lblUnpaidValue.TabIndex = 17
        Me.lblUnpaidValue.Text = "0"
        '
        'lblUnpaidNote
        '
        Me.lblUnpaidNote.AutoSize = True
        Me.lblUnpaidNote.BackColor = System.Drawing.Color.Transparent
        Me.lblUnpaidNote.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblUnpaidNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblUnpaidNote.Location = New System.Drawing.Point(18, 73)
        Me.lblUnpaidNote.Name = "lblUnpaidNote"
        Me.lblUnpaidNote.TabIndex = 18
        '
        'cardDaily
        '
        Me.cardDaily.Controls.Add(Me.lblDaily)
        Me.cardDaily.Controls.Add(Me.lblDailyNote)
        Me.cardDaily.Controls.Add(Me.btnTable)
        Me.cardDaily.Controls.Add(Me.chartDaily)
        Me.cardDaily.Controls.Add(Me.dgvDaily)
        Me.cardDaily.BackColor = System.Drawing.Color.Transparent
        Me.cardDaily.BorderRadius = 12
        Me.cardDaily.FillColor = System.Drawing.Color.White
        Me.cardDaily.Location = New System.Drawing.Point(24, 192)
        Me.cardDaily.Name = "cardDaily"
        Me.cardDaily.Size = New System.Drawing.Size(1002, 292)
        Me.cardDaily.TabIndex = 19
        '
        'lblDaily
        '
        Me.lblDaily.AutoSize = True
        Me.lblDaily.BackColor = System.Drawing.Color.Transparent
        Me.lblDaily.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblDaily.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblDaily.Location = New System.Drawing.Point(17, 12)
        Me.lblDaily.Name = "lblDaily"
        Me.lblDaily.TabIndex = 20
        Me.lblDaily.Text = "Money collected, last 30 days"
        '
        'lblDailyNote
        '
        Me.lblDailyNote.AutoSize = True
        Me.lblDailyNote.BackColor = System.Drawing.Color.Transparent
        Me.lblDailyNote.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblDailyNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblDailyNote.Location = New System.Drawing.Point(18, 39)
        Me.lblDailyNote.Name = "lblDailyNote"
        Me.lblDailyNote.TabIndex = 21
        '
        'btnTable
        '
        Me.btnTable.BorderRadius = 8
        Me.btnTable.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnTable.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnTable.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTable.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnTable.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnTable.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnTable.Location = New System.Drawing.Point(862, 12)
        Me.btnTable.Image = Global.DentalClinic.My.Resources.Resources.icon_table_azure
        Me.btnTable.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_table_gray
        Me.btnTable.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnTable.Name = "btnTable"
        Me.btnTable.Size = New System.Drawing.Size(122, 34)
        Me.btnTable.TabIndex = 22
        Me.btnTable.Text = "Show table"
        '
        'chartDaily
        '
        Me.chartDaily.BackColor = System.Drawing.Color.White
        Me.chartDaily.Location = New System.Drawing.Point(8, 64)
        Me.chartDaily.Name = "chartDaily"
        Me.chartDaily.Size = New System.Drawing.Size(986, 220)
        Me.chartDaily.TabIndex = 23
        '
        'dgvDaily
        '
        Me.dgvDaily.AllowUserToAddRows = False
        Me.dgvDaily.AllowUserToDeleteRows = False
        Me.dgvDaily.AllowUserToResizeRows = False
        Me.dgvDaily.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvDaily.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDaily.BackgroundColor = System.Drawing.Color.White
        Me.dgvDaily.ColumnHeadersHeight = 40
        Me.dgvDaily.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvDaily.MultiSelect = False
        Me.dgvDaily.ReadOnly = True
        Me.dgvDaily.RowHeadersVisible = False
        Me.dgvDaily.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDaily.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvDaily.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvDaily.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvDaily.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.dgvDaily.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.dgvDaily.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.dgvDaily.ThemeStyle.HeaderStyle.Height = 40
        Me.dgvDaily.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvDaily.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgvDaily.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvDaily.ThemeStyle.RowsStyle.Height = 38
        Me.dgvDaily.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(186, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.dgvDaily.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvDaily.Location = New System.Drawing.Point(18, 66)
        Me.dgvDaily.Name = "dgvDaily"
        Me.dgvDaily.Size = New System.Drawing.Size(966, 212)
        Me.dgvDaily.TabIndex = 24
        Me.dgvDaily.Visible = False
        '
        'cardServices
        '
        Me.cardServices.Controls.Add(Me.lblServices)
        Me.cardServices.Controls.Add(Me.lblServicesNote)
        Me.cardServices.Controls.Add(Me.chartServices)
        Me.cardServices.BackColor = System.Drawing.Color.Transparent
        Me.cardServices.BorderRadius = 12
        Me.cardServices.FillColor = System.Drawing.Color.White
        Me.cardServices.Location = New System.Drawing.Point(24, 502)
        Me.cardServices.Name = "cardServices"
        Me.cardServices.Size = New System.Drawing.Size(491, 234)
        Me.cardServices.TabIndex = 25
        '
        'lblServices
        '
        Me.lblServices.AutoSize = True
        Me.lblServices.BackColor = System.Drawing.Color.Transparent
        Me.lblServices.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblServices.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblServices.Location = New System.Drawing.Point(17, 12)
        Me.lblServices.Name = "lblServices"
        Me.lblServices.TabIndex = 26
        Me.lblServices.Text = "Top services, last 30 days"
        '
        'lblServicesNote
        '
        Me.lblServicesNote.AutoSize = True
        Me.lblServicesNote.BackColor = System.Drawing.Color.Transparent
        Me.lblServicesNote.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblServicesNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblServicesNote.Location = New System.Drawing.Point(18, 37)
        Me.lblServicesNote.Name = "lblServicesNote"
        Me.lblServicesNote.TabIndex = 27
        Me.lblServicesNote.Text = "Times each service was paid for"
        '
        'chartServices
        '
        Me.chartServices.BackColor = System.Drawing.Color.White
        Me.chartServices.Location = New System.Drawing.Point(8, 62)
        Me.chartServices.Name = "chartServices"
        Me.chartServices.Size = New System.Drawing.Size(475, 166)
        Me.chartServices.TabIndex = 28
        '
        'cardItems
        '
        Me.cardItems.Controls.Add(Me.lblItems)
        Me.cardItems.Controls.Add(Me.lblItemsNote)
        Me.cardItems.Controls.Add(Me.chartItems)
        Me.cardItems.BackColor = System.Drawing.Color.Transparent
        Me.cardItems.BorderRadius = 12
        Me.cardItems.FillColor = System.Drawing.Color.White
        Me.cardItems.Location = New System.Drawing.Point(535, 502)
        Me.cardItems.Name = "cardItems"
        Me.cardItems.Size = New System.Drawing.Size(491, 234)
        Me.cardItems.TabIndex = 29
        '
        'lblItems
        '
        Me.lblItems.AutoSize = True
        Me.lblItems.BackColor = System.Drawing.Color.Transparent
        Me.lblItems.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblItems.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblItems.Location = New System.Drawing.Point(17, 12)
        Me.lblItems.Name = "lblItems"
        Me.lblItems.TabIndex = 30
        Me.lblItems.Text = "Best-selling counter items, last 30 days"
        '
        'lblItemsNote
        '
        Me.lblItemsNote.AutoSize = True
        Me.lblItemsNote.BackColor = System.Drawing.Color.Transparent
        Me.lblItemsNote.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblItemsNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblItemsNote.Location = New System.Drawing.Point(18, 37)
        Me.lblItemsNote.Name = "lblItemsNote"
        Me.lblItemsNote.TabIndex = 31
        Me.lblItemsNote.Text = "Quantity sold"
        '
        'chartItems
        '
        Me.chartItems.BackColor = System.Drawing.Color.White
        Me.chartItems.Location = New System.Drawing.Point(8, 62)
        Me.chartItems.Name = "chartItems"
        Me.chartItems.Size = New System.Drawing.Size(475, 166)
        Me.chartItems.TabIndex = 32
        '
        'DashboardPage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblToday)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.cardPatients)
        Me.Controls.Add(Me.cardToday)
        Me.Controls.Add(Me.cardMonth)
        Me.Controls.Add(Me.cardUnpaid)
        Me.Controls.Add(Me.cardDaily)
        Me.Controls.Add(Me.cardServices)
        Me.Controls.Add(Me.cardItems)
        Me.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Name = "DashboardPage"
        Me.Size = New System.Drawing.Size(1050, 760)
        Me.cardPatients.ResumeLayout(False)
        Me.cardPatients.PerformLayout()
        Me.cardToday.ResumeLayout(False)
        Me.cardToday.PerformLayout()
        Me.cardMonth.ResumeLayout(False)
        Me.cardMonth.PerformLayout()
        Me.cardUnpaid.ResumeLayout(False)
        Me.cardUnpaid.PerformLayout()
        Me.cardDaily.ResumeLayout(False)
        Me.cardDaily.PerformLayout()
        Me.cardServices.ResumeLayout(False)
        Me.cardServices.PerformLayout()
        Me.cardItems.ResumeLayout(False)
        Me.cardItems.PerformLayout()
        CType(Me.dgvDaily, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblToday As System.Windows.Forms.Label
    Friend WithEvents btnRefresh As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents cardPatients As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblPatients As System.Windows.Forms.Label
    Friend WithEvents lblPatientsValue As System.Windows.Forms.Label
    Friend WithEvents lblPatientsNote As System.Windows.Forms.Label
    Friend WithEvents cardToday As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblTodayCaption As System.Windows.Forms.Label
    Friend WithEvents lblTodayValue As System.Windows.Forms.Label
    Friend WithEvents lblTodayNote As System.Windows.Forms.Label
    Friend WithEvents cardMonth As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblMonthCaption As System.Windows.Forms.Label
    Friend WithEvents lblMonthValue As System.Windows.Forms.Label
    Friend WithEvents lblMonthNote As System.Windows.Forms.Label
    Friend WithEvents cardUnpaid As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblUnpaid As System.Windows.Forms.Label
    Friend WithEvents lblUnpaidValue As System.Windows.Forms.Label
    Friend WithEvents lblUnpaidNote As System.Windows.Forms.Label
    Friend WithEvents cardDaily As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblDaily As System.Windows.Forms.Label
    Friend WithEvents lblDailyNote As System.Windows.Forms.Label
    Friend WithEvents btnTable As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents chartDaily As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents dgvDaily As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents cardServices As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblServices As System.Windows.Forms.Label
    Friend WithEvents lblServicesNote As System.Windows.Forms.Label
    Friend WithEvents chartServices As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents cardItems As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblItems As System.Windows.Forms.Label
    Friend WithEvents lblItemsNote As System.Windows.Forms.Label
    Friend WithEvents chartItems As System.Windows.Forms.DataVisualization.Charting.Chart

End Class
