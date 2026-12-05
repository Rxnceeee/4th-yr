<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class QueuePage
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
        Me.txtFindPatient = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.btnRefresh = New Guna.UI2.WinForms.Guna2Button()
        Me.dtpDate = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.cardWaiting = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblWaiting = New System.Windows.Forms.Label()
        Me.lblWaitingValue = New System.Windows.Forms.Label()
        Me.cardTreatment = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblTreatment = New System.Windows.Forms.Label()
        Me.lblTreatmentValue = New System.Windows.Forms.Label()
        Me.cardBilling = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblBilling = New System.Windows.Forms.Label()
        Me.lblBillingValue = New System.Windows.Forms.Label()
        Me.pnlEntry = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblMode = New System.Windows.Forms.Label()
        Me.lblPatient = New System.Windows.Forms.Label()
        Me.cboPatient = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.lblService = New System.Windows.Forms.Label()
        Me.cboService = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnAdd = New Guna.UI2.WinForms.Guna2Button()
        Me.lblSelectedTitle = New System.Windows.Forms.Label()
        Me.lblSelected = New System.Windows.Forms.Label()
        Me.btnNext = New Guna.UI2.WinForms.Guna2Button()
        Me.btnCancel = New Guna.UI2.WinForms.Guna2Button()
        Me.btnHistory = New Guna.UI2.WinForms.Guna2Button()
        Me.dgvQueue = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.lblItems = New System.Windows.Forms.Label()
        Me.cboAddService = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnAddItem = New Guna.UI2.WinForms.Guna2Button()
        Me.btnRemoveItem = New Guna.UI2.WinForms.Guna2Button()
        Me.dgvItems = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.cardWaiting.SuspendLayout()
        Me.cardTreatment.SuspendLayout()
        Me.cardBilling.SuspendLayout()
        Me.pnlEntry.SuspendLayout()
        CType(Me.dgvQueue, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvItems, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.lblTitle.Text = "Queue"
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
        Me.btnRefresh.Location = New System.Drawing.Point(732, 20)
        Me.btnRefresh.Image = Global.DentalClinic.My.Resources.Resources.icon_refresh_azure
        Me.btnRefresh.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_refresh_gray
        Me.btnRefresh.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(104, 36)
        Me.btnRefresh.TabIndex = 1
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'dtpDate
        '
        Me.dtpDate.BorderRadius = 8
        Me.dtpDate.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dtpDate.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dtpDate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dtpDate.BorderThickness = 1
        Me.dtpDate.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dtpDate.CheckedState.FillColor = System.Drawing.Color.White
        Me.dtpDate.CustomFormat = "MMM d, yyyy"
        Me.dtpDate.FillColor = System.Drawing.Color.White
        Me.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDate.Location = New System.Drawing.Point(846, 20)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(180, 36)
        Me.dtpDate.TabIndex = 2
        Me.dtpDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'cardWaiting
        '
        Me.cardWaiting.Controls.Add(Me.lblWaiting)
        Me.cardWaiting.Controls.Add(Me.lblWaitingValue)
        Me.cardWaiting.BackColor = System.Drawing.Color.Transparent
        Me.cardWaiting.BorderRadius = 12
        Me.cardWaiting.FillColor = System.Drawing.Color.White
        Me.cardWaiting.Location = New System.Drawing.Point(24, 70)
        Me.cardWaiting.Name = "cardWaiting"
        Me.cardWaiting.Size = New System.Drawing.Size(294, 84)
        Me.cardWaiting.TabIndex = 3
        '
        'lblWaiting
        '
        Me.lblWaiting.AutoSize = True
        Me.lblWaiting.BackColor = System.Drawing.Color.Transparent
        Me.lblWaiting.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblWaiting.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblWaiting.Location = New System.Drawing.Point(18, 9)
        Me.lblWaiting.Name = "lblWaiting"
        Me.lblWaiting.TabIndex = 4
        Me.lblWaiting.Text = "Waiting"
        '
        'lblWaitingValue
        '
        Me.lblWaitingValue.AutoSize = True
        Me.lblWaitingValue.BackColor = System.Drawing.Color.Transparent
        Me.lblWaitingValue.Font = New System.Drawing.Font("Segoe UI Semibold", 21!)
        Me.lblWaitingValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.lblWaitingValue.Location = New System.Drawing.Point(14, 34)
        Me.lblWaitingValue.Name = "lblWaitingValue"
        Me.lblWaitingValue.TabIndex = 5
        Me.lblWaitingValue.Text = "0"
        '
        'cardTreatment
        '
        Me.cardTreatment.Controls.Add(Me.lblTreatment)
        Me.cardTreatment.Controls.Add(Me.lblTreatmentValue)
        Me.cardTreatment.BackColor = System.Drawing.Color.Transparent
        Me.cardTreatment.BorderRadius = 12
        Me.cardTreatment.FillColor = System.Drawing.Color.White
        Me.cardTreatment.Location = New System.Drawing.Point(338, 70)
        Me.cardTreatment.Name = "cardTreatment"
        Me.cardTreatment.Size = New System.Drawing.Size(334, 84)
        Me.cardTreatment.TabIndex = 6
        '
        'lblTreatment
        '
        Me.lblTreatment.AutoSize = True
        Me.lblTreatment.BackColor = System.Drawing.Color.Transparent
        Me.lblTreatment.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblTreatment.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblTreatment.Location = New System.Drawing.Point(18, 9)
        Me.lblTreatment.Name = "lblTreatment"
        Me.lblTreatment.TabIndex = 7
        Me.lblTreatment.Text = "In treatment"
        '
        'lblTreatmentValue
        '
        Me.lblTreatmentValue.AutoSize = True
        Me.lblTreatmentValue.BackColor = System.Drawing.Color.Transparent
        Me.lblTreatmentValue.Font = New System.Drawing.Font("Segoe UI Semibold", 21!)
        Me.lblTreatmentValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.lblTreatmentValue.Location = New System.Drawing.Point(14, 34)
        Me.lblTreatmentValue.Name = "lblTreatmentValue"
        Me.lblTreatmentValue.TabIndex = 8
        Me.lblTreatmentValue.Text = "0"
        '
        'cardBilling
        '
        Me.cardBilling.Controls.Add(Me.lblBilling)
        Me.cardBilling.Controls.Add(Me.lblBillingValue)
        Me.cardBilling.BackColor = System.Drawing.Color.Transparent
        Me.cardBilling.BorderRadius = 12
        Me.cardBilling.FillColor = System.Drawing.Color.White
        Me.cardBilling.Location = New System.Drawing.Point(692, 70)
        Me.cardBilling.Name = "cardBilling"
        Me.cardBilling.Size = New System.Drawing.Size(334, 84)
        Me.cardBilling.TabIndex = 9
        '
        'lblBilling
        '
        Me.lblBilling.AutoSize = True
        Me.lblBilling.BackColor = System.Drawing.Color.Transparent
        Me.lblBilling.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblBilling.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblBilling.Location = New System.Drawing.Point(18, 9)
        Me.lblBilling.Name = "lblBilling"
        Me.lblBilling.TabIndex = 10
        Me.lblBilling.Text = "For billing"
        '
        'lblBillingValue
        '
        Me.lblBillingValue.AutoSize = True
        Me.lblBillingValue.BackColor = System.Drawing.Color.Transparent
        Me.lblBillingValue.Font = New System.Drawing.Font("Segoe UI Semibold", 21!)
        Me.lblBillingValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.lblBillingValue.Location = New System.Drawing.Point(14, 34)
        Me.lblBillingValue.Name = "lblBillingValue"
        Me.lblBillingValue.TabIndex = 11
        Me.lblBillingValue.Text = "0"
        '
        'pnlEntry
        '
        Me.pnlEntry.Controls.Add(Me.lblMode)
        Me.pnlEntry.Controls.Add(Me.lblPatient)
        Me.pnlEntry.Controls.Add(Me.cboPatient)
        Me.pnlEntry.Controls.Add(Me.lblService)
        Me.pnlEntry.Controls.Add(Me.cboService)
        Me.pnlEntry.Controls.Add(Me.btnAdd)
        Me.pnlEntry.Controls.Add(Me.lblSelectedTitle)
        Me.pnlEntry.Controls.Add(Me.lblSelected)
        Me.pnlEntry.Controls.Add(Me.btnNext)
        Me.pnlEntry.Controls.Add(Me.btnCancel)
        Me.pnlEntry.Controls.Add(Me.btnHistory)
        Me.pnlEntry.BackColor = System.Drawing.Color.Transparent
        Me.pnlEntry.BorderRadius = 12
        Me.pnlEntry.FillColor = System.Drawing.Color.White
        Me.pnlEntry.Location = New System.Drawing.Point(24, 174)
        Me.pnlEntry.Name = "pnlEntry"
        Me.pnlEntry.Size = New System.Drawing.Size(294, 562)
        Me.pnlEntry.TabIndex = 12
        Me.pnlEntry.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        '
        'lblMode
        '
        Me.lblMode.AutoSize = True
        Me.lblMode.BackColor = System.Drawing.Color.Transparent
        Me.lblMode.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblMode.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblMode.Location = New System.Drawing.Point(17, 16)
        Me.lblMode.Name = "lblMode"
        Me.lblMode.TabIndex = 13
        Me.lblMode.Text = "Add to the queue"
        '
        'lblPatient
        '
        Me.lblPatient.AutoSize = True
        Me.lblPatient.BackColor = System.Drawing.Color.Transparent
        Me.lblPatient.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblPatient.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblPatient.Location = New System.Drawing.Point(18, 49)
        Me.lblPatient.Name = "lblPatient"
        Me.lblPatient.TabIndex = 14
        Me.lblPatient.Text = "Patient"
        '
        'cboPatient
        '
        Me.cboPatient.BorderRadius = 8
        Me.cboPatient.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.cboPatient.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cboPatient.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.cboPatient.BackColor = System.Drawing.Color.Transparent
        Me.cboPatient.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboPatient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPatient.ItemHeight = 30
        Me.cboPatient.Location = New System.Drawing.Point(20, 114)
        Me.cboPatient.Name = "cboPatient"
        Me.cboPatient.Size = New System.Drawing.Size(254, 36)
        Me.cboPatient.TabIndex = 15
        '
        'lblService
        '
        Me.lblService.AutoSize = True
        Me.lblService.BackColor = System.Drawing.Color.Transparent
        Me.lblService.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblService.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblService.Location = New System.Drawing.Point(18, 153)
        Me.lblService.Name = "lblService"
        Me.lblService.TabIndex = 16
        Me.lblService.Text = "Consultation or treatment"
        '
        'cboService
        '
        Me.cboService.BorderRadius = 8
        Me.cboService.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.cboService.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cboService.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.cboService.BackColor = System.Drawing.Color.Transparent
        Me.cboService.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboService.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboService.ItemHeight = 30
        Me.cboService.Location = New System.Drawing.Point(20, 176)
        Me.cboService.Name = "cboService"
        Me.cboService.Size = New System.Drawing.Size(254, 36)
        Me.cboService.TabIndex = 17
        '
        'btnAdd
        '
        Me.btnAdd.BorderRadius = 8
        Me.btnAdd.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnAdd.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAdd.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnAdd.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnAdd.ForeColor = System.Drawing.Color.White
        Me.btnAdd.Location = New System.Drawing.Point(20, 226)
        Me.btnAdd.Image = Global.DentalClinic.My.Resources.Resources.icon_addperson_white
        Me.btnAdd.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_addperson_gray
        Me.btnAdd.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(254, 40)
        Me.btnAdd.TabIndex = 18
        Me.btnAdd.Text = "Add to queue"
        '
        'lblSelectedTitle
        '
        Me.lblSelectedTitle.AutoSize = True
        Me.lblSelectedTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblSelectedTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblSelectedTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblSelectedTitle.Location = New System.Drawing.Point(17, 280)
        Me.lblSelectedTitle.Name = "lblSelectedTitle"
        Me.lblSelectedTitle.TabIndex = 19
        Me.lblSelectedTitle.Text = "Selected patient"
        '
        'lblSelected
        '
        Me.lblSelected.AutoSize = True
        Me.lblSelected.BackColor = System.Drawing.Color.Transparent
        Me.lblSelected.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblSelected.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblSelected.Location = New System.Drawing.Point(18, 309)
        Me.lblSelected.Name = "lblSelected"
        Me.lblSelected.TabIndex = 20
        Me.lblSelected.Text = "Click a patient in the queue"
        Me.lblSelected.MaximumSize = New System.Drawing.Size(254, 0)
        Me.lblSelected.UseMnemonic = False
        '
        'btnNext
        '
        Me.btnNext.BorderRadius = 8
        Me.btnNext.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnNext.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnNext.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNext.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnNext.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnNext.ForeColor = System.Drawing.Color.White
        Me.btnNext.Location = New System.Drawing.Point(20, 346)
        Me.btnNext.Image = Global.DentalClinic.My.Resources.Resources.icon_next_white
        Me.btnNext.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_next_gray
        Me.btnNext.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnNext.Name = "btnNext"
        Me.btnNext.Size = New System.Drawing.Size(254, 40)
        Me.btnNext.TabIndex = 21
        Me.btnNext.Text = "Next step"
        Me.btnNext.Enabled = False
        '
        'btnCancel
        '
        Me.btnCancel.BorderRadius = 8
        Me.btnCancel.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnCancel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCancel.FillColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnCancel.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnCancel.ForeColor = System.Drawing.Color.White
        Me.btnCancel.Location = New System.Drawing.Point(20, 394)
        Me.btnCancel.Image = Global.DentalClinic.My.Resources.Resources.icon_cancel_white
        Me.btnCancel.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_cancel_gray
        Me.btnCancel.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(254, 38)
        Me.btnCancel.TabIndex = 22
        Me.btnCancel.Text = "Cancel visit"
        Me.btnCancel.Enabled = False
        '
        'btnHistory
        '
        Me.btnHistory.BorderRadius = 8
        Me.btnHistory.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnHistory.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnHistory.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHistory.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnHistory.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnHistory.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnHistory.Location = New System.Drawing.Point(20, 440)
        Me.btnHistory.Image = Global.DentalClinic.My.Resources.Resources.icon_history_azure
        Me.btnHistory.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_history_gray
        Me.btnHistory.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnHistory.Name = "btnHistory"
        Me.btnHistory.Size = New System.Drawing.Size(254, 38)
        Me.btnHistory.TabIndex = 23
        Me.btnHistory.Text = "History and files"
        Me.btnHistory.Enabled = False
        '
        'dgvQueue
        '
        Me.dgvQueue.AllowUserToAddRows = False
        Me.dgvQueue.AllowUserToDeleteRows = False
        Me.dgvQueue.AllowUserToResizeRows = False
        Me.dgvQueue.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvQueue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvQueue.BackgroundColor = System.Drawing.Color.White
        Me.dgvQueue.ColumnHeadersHeight = 40
        Me.dgvQueue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvQueue.MultiSelect = False
        Me.dgvQueue.ReadOnly = True
        Me.dgvQueue.RowHeadersVisible = False
        Me.dgvQueue.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvQueue.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvQueue.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvQueue.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvQueue.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.dgvQueue.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.dgvQueue.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.dgvQueue.ThemeStyle.HeaderStyle.Height = 40
        Me.dgvQueue.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvQueue.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgvQueue.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvQueue.ThemeStyle.RowsStyle.Height = 38
        Me.dgvQueue.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(186, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.dgvQueue.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvQueue.Location = New System.Drawing.Point(338, 174)
        Me.dgvQueue.Name = "dgvQueue"
        Me.dgvQueue.Size = New System.Drawing.Size(688, 350)
        Me.dgvQueue.TabIndex = 24
        '
        'lblItems
        '
        Me.lblItems.AutoSize = True
        Me.lblItems.BackColor = System.Drawing.Color.Transparent
        Me.lblItems.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblItems.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblItems.Location = New System.Drawing.Point(336, 546)
        Me.lblItems.Name = "lblItems"
        Me.lblItems.TabIndex = 25
        Me.lblItems.Text = "Services"
        Me.lblItems.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        '
        'cboAddService
        '
        Me.cboAddService.BorderRadius = 8
        Me.cboAddService.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.cboAddService.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cboAddService.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.cboAddService.BackColor = System.Drawing.Color.Transparent
        Me.cboAddService.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboAddService.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboAddService.ItemHeight = 30
        Me.cboAddService.Location = New System.Drawing.Point(436, 538)
        Me.cboAddService.Name = "cboAddService"
        Me.cboAddService.Size = New System.Drawing.Size(376, 36)
        Me.cboAddService.TabIndex = 26
        Me.cboAddService.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'btnAddItem
        '
        Me.btnAddItem.BorderRadius = 8
        Me.btnAddItem.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnAddItem.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnAddItem.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAddItem.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnAddItem.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnAddItem.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnAddItem.Location = New System.Drawing.Point(820, 538)
        Me.btnAddItem.Image = Global.DentalClinic.My.Resources.Resources.icon_add_azure
        Me.btnAddItem.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_add_gray
        Me.btnAddItem.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnAddItem.Name = "btnAddItem"
        Me.btnAddItem.Size = New System.Drawing.Size(80, 36)
        Me.btnAddItem.TabIndex = 27
        Me.btnAddItem.Text = "Add"
        Me.btnAddItem.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'btnRemoveItem
        '
        Me.btnRemoveItem.BorderRadius = 8
        Me.btnRemoveItem.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnRemoveItem.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnRemoveItem.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRemoveItem.FillColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnRemoveItem.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnRemoveItem.ForeColor = System.Drawing.Color.White
        Me.btnRemoveItem.Location = New System.Drawing.Point(908, 538)
        Me.btnRemoveItem.Image = Global.DentalClinic.My.Resources.Resources.icon_remove_white
        Me.btnRemoveItem.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_remove_gray
        Me.btnRemoveItem.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnRemoveItem.Name = "btnRemoveItem"
        Me.btnRemoveItem.Size = New System.Drawing.Size(118, 36)
        Me.btnRemoveItem.TabIndex = 28
        Me.btnRemoveItem.Text = "Remove"
        Me.btnRemoveItem.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'dgvItems
        '
        Me.dgvItems.AllowUserToAddRows = False
        Me.dgvItems.AllowUserToDeleteRows = False
        Me.dgvItems.AllowUserToResizeRows = False
        Me.dgvItems.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvItems.BackgroundColor = System.Drawing.Color.White
        Me.dgvItems.ColumnHeadersHeight = 40
        Me.dgvItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvItems.MultiSelect = False
        Me.dgvItems.ReadOnly = True
        Me.dgvItems.RowHeadersVisible = False
        Me.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvItems.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvItems.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvItems.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvItems.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.dgvItems.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.dgvItems.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.dgvItems.ThemeStyle.HeaderStyle.Height = 40
        Me.dgvItems.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvItems.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgvItems.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvItems.ThemeStyle.RowsStyle.Height = 38
        Me.dgvItems.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(186, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.dgvItems.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvItems.Location = New System.Drawing.Point(338, 584)
        Me.dgvItems.Name = "dgvItems"
        Me.dgvItems.Size = New System.Drawing.Size(688, 152)
        Me.dgvItems.TabIndex = 29
        Me.dgvItems.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'txtSearch
        '
        Me.txtSearch.BorderRadius = 8
        Me.txtSearch.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtSearch.Location = New System.Drawing.Point(462, 20)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(260, 36)
        Me.txtSearch.PlaceholderText = "Search the queue"
        Me.txtSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'txtFindPatient
        '
        Me.txtFindPatient.BorderRadius = 8
        Me.txtFindPatient.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtFindPatient.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtFindPatient.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtFindPatient.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtFindPatient.Location = New System.Drawing.Point(20, 72)
        Me.txtFindPatient.Name = "txtFindPatient"
        Me.txtFindPatient.Size = New System.Drawing.Size(254, 36)
        Me.txtFindPatient.PlaceholderText = "Type a name to find"
        Me.pnlEntry.Controls.Add(Me.txtFindPatient)
        '
        'QueuePage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.dtpDate)
        Me.Controls.Add(Me.cardWaiting)
        Me.Controls.Add(Me.cardTreatment)
        Me.Controls.Add(Me.cardBilling)
        Me.Controls.Add(Me.pnlEntry)
        Me.Controls.Add(Me.dgvQueue)
        Me.Controls.Add(Me.lblItems)
        Me.Controls.Add(Me.cboAddService)
        Me.Controls.Add(Me.btnAddItem)
        Me.Controls.Add(Me.btnRemoveItem)
        Me.Controls.Add(Me.dgvItems)
        Me.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Name = "QueuePage"
        Me.Size = New System.Drawing.Size(1050, 760)
        Me.cardWaiting.ResumeLayout(False)
        Me.cardWaiting.PerformLayout()
        Me.cardTreatment.ResumeLayout(False)
        Me.cardTreatment.PerformLayout()
        Me.cardBilling.ResumeLayout(False)
        Me.cardBilling.PerformLayout()
        Me.pnlEntry.ResumeLayout(False)
        Me.pnlEntry.PerformLayout()
        CType(Me.dgvQueue, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvItems, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents btnRefresh As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dtpDate As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents cardWaiting As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblWaiting As System.Windows.Forms.Label
    Friend WithEvents lblWaitingValue As System.Windows.Forms.Label
    Friend WithEvents cardTreatment As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblTreatment As System.Windows.Forms.Label
    Friend WithEvents lblTreatmentValue As System.Windows.Forms.Label
    Friend WithEvents cardBilling As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblBilling As System.Windows.Forms.Label
    Friend WithEvents lblBillingValue As System.Windows.Forms.Label
    Friend WithEvents pnlEntry As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblMode As System.Windows.Forms.Label
    Friend WithEvents lblPatient As System.Windows.Forms.Label
    Friend WithEvents cboPatient As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblService As System.Windows.Forms.Label
    Friend WithEvents cboService As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnAdd As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblSelectedTitle As System.Windows.Forms.Label
    Friend WithEvents lblSelected As System.Windows.Forms.Label
    Friend WithEvents btnNext As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnCancel As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnHistory As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgvQueue As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents lblItems As System.Windows.Forms.Label
    Friend WithEvents cboAddService As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnAddItem As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnRemoveItem As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgvItems As Guna.UI2.WinForms.Guna2DataGridView

    Friend WithEvents txtSearch As Guna.UI2.WinForms.Guna2TextBox

    Friend WithEvents txtFindPatient As Guna.UI2.WinForms.Guna2TextBox

End Class
