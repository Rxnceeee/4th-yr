<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DiscountsPage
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
        Me.txtSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.pnlEntry = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblMode = New System.Windows.Forms.Label()
        Me.lblName = New System.Windows.Forms.Label()
        Me.txtName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblCode = New System.Windows.Forms.Label()
        Me.txtCode = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtStubs = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblPercent = New System.Windows.Forms.Label()
        Me.numPercent = New Guna.UI2.WinForms.Guna2NumericUpDown()
        Me.lblMinimum = New System.Windows.Forms.Label()
        Me.numMinimum = New Guna.UI2.WinForms.Guna2NumericUpDown()
        Me.lblStart = New System.Windows.Forms.Label()
        Me.dtpStart = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.cboStartTime = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.lblExpiry = New System.Windows.Forms.Label()
        Me.cboExpiry = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.cboStatus = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.lblEnd = New System.Windows.Forms.Label()
        Me.lblStubsNote = New System.Windows.Forms.Label()
        Me.lblStubs = New System.Windows.Forms.Label()
        Me.dtpEnd = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.cboEndTime = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnSave = New Guna.UI2.WinForms.Guna2Button()
        Me.btnClear = New Guna.UI2.WinForms.Guna2Button()
        Me.btnStubs = New Guna.UI2.WinForms.Guna2Button()
        Me.dgvDiscounts = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.pnlEntry.SuspendLayout()
        CType(Me.dgvDiscounts, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.lblTitle.Text = "Discounts"
        '
        'pnlEntry
        '
        Me.pnlEntry.Controls.Add(Me.lblMode)
        Me.pnlEntry.Controls.Add(Me.lblName)
        Me.pnlEntry.Controls.Add(Me.txtName)
        Me.pnlEntry.Controls.Add(Me.lblCode)
        Me.pnlEntry.Controls.Add(Me.txtCode)
        Me.pnlEntry.Controls.Add(Me.txtStubs)
        Me.pnlEntry.Controls.Add(Me.lblPercent)
        Me.pnlEntry.Controls.Add(Me.numPercent)
        Me.pnlEntry.Controls.Add(Me.lblMinimum)
        Me.pnlEntry.Controls.Add(Me.numMinimum)
        Me.pnlEntry.Controls.Add(Me.lblStart)
        Me.pnlEntry.Controls.Add(Me.dtpStart)
        Me.pnlEntry.Controls.Add(Me.cboStartTime)
        Me.pnlEntry.Controls.Add(Me.lblExpiry)
        Me.pnlEntry.Controls.Add(Me.cboExpiry)
        Me.pnlEntry.Controls.Add(Me.lblStatus)
        Me.pnlEntry.Controls.Add(Me.cboStatus)
        Me.pnlEntry.Controls.Add(Me.lblEnd)
        Me.pnlEntry.Controls.Add(Me.lblStubsNote)
        Me.pnlEntry.Controls.Add(Me.lblStubs)
        Me.pnlEntry.Controls.Add(Me.dtpEnd)
        Me.pnlEntry.Controls.Add(Me.cboEndTime)
        Me.pnlEntry.Controls.Add(Me.btnSave)
        Me.pnlEntry.Controls.Add(Me.btnClear)
        Me.pnlEntry.Controls.Add(Me.btnStubs)
        Me.pnlEntry.BackColor = System.Drawing.Color.Transparent
        Me.pnlEntry.BorderRadius = 12
        Me.pnlEntry.FillColor = System.Drawing.Color.White
        Me.pnlEntry.Location = New System.Drawing.Point(24, 74)
        Me.pnlEntry.Name = "pnlEntry"
        Me.pnlEntry.Size = New System.Drawing.Size(330, 662)
        Me.pnlEntry.TabIndex = 1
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
        Me.lblMode.TabIndex = 2
        Me.lblMode.Text = "Add a coupon or sale"
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.BackColor = System.Drawing.Color.Transparent
        Me.lblName.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblName.Location = New System.Drawing.Point(18, 49)
        Me.lblName.Name = "lblName"
        Me.lblName.TabIndex = 3
        Me.lblName.Text = "Name"
        '
        'txtName
        '
        Me.txtName.BorderRadius = 8
        Me.txtName.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtName.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtName.Location = New System.Drawing.Point(20, 72)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(290, 36)
        Me.txtName.TabIndex = 4
        Me.txtName.MaxLength = 50
        '
        'lblCode
        '
        Me.lblCode.AutoSize = True
        Me.lblCode.BackColor = System.Drawing.Color.Transparent
        Me.lblCode.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblCode.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblCode.Location = New System.Drawing.Point(18, 113)
        Me.lblCode.Name = "lblCode"
        Me.lblCode.TabIndex = 5
        Me.lblCode.Text = "Coupon code (empty for a sale or stubs)"
        '
        'txtStubs
        '
        Me.txtStubs.BorderRadius = 8
        Me.txtStubs.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtStubs.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtStubs.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtStubs.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtStubs.Location = New System.Drawing.Point(20, 456)
        Me.txtStubs.Name = "txtStubs"
        Me.txtStubs.Size = New System.Drawing.Size(141, 36)
        Me.txtStubs.TabIndex = 31
        Me.txtStubs.MaxLength = 4
        Me.txtStubs.PlaceholderText = "0"
        '
        'txtCode
        '
        Me.txtCode.BorderRadius = 8
        Me.txtCode.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtCode.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtCode.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtCode.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtCode.Location = New System.Drawing.Point(20, 136)
        Me.txtCode.Name = "txtCode"
        Me.txtCode.Size = New System.Drawing.Size(290, 36)
        Me.txtCode.TabIndex = 6
        Me.txtCode.MaxLength = 30
        '
        'lblPercent
        '
        Me.lblPercent.AutoSize = True
        Me.lblPercent.BackColor = System.Drawing.Color.Transparent
        Me.lblPercent.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblPercent.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblPercent.Location = New System.Drawing.Point(18, 177)
        Me.lblPercent.Name = "lblPercent"
        Me.lblPercent.TabIndex = 7
        Me.lblPercent.Text = "Discount %"
        '
        'numPercent
        '
        Me.numPercent.BorderRadius = 8
        Me.numPercent.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.numPercent.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.numPercent.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.numPercent.BackColor = System.Drawing.Color.Transparent
        Me.numPercent.DecimalPlaces = 2
        Me.numPercent.ThousandsSeparator = True
        Me.numPercent.UpDownButtonFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.numPercent.UpDownButtonForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.numPercent.Location = New System.Drawing.Point(20, 200)
        Me.numPercent.Name = "numPercent"
        Me.numPercent.Size = New System.Drawing.Size(126, 36)
        Me.numPercent.TabIndex = 8
        Me.numPercent.Maximum = New Decimal(New Integer() {100, 0, 0, 0})
        '
        'lblMinimum
        '
        Me.lblMinimum.AutoSize = True
        Me.lblMinimum.BackColor = System.Drawing.Color.Transparent
        Me.lblMinimum.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblMinimum.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblMinimum.Location = New System.Drawing.Point(152, 177)
        Me.lblMinimum.Name = "lblMinimum"
        Me.lblMinimum.TabIndex = 9
        Me.lblMinimum.Text = "Minimum spend"
        '
        'numMinimum
        '
        Me.numMinimum.BorderRadius = 8
        Me.numMinimum.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.numMinimum.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.numMinimum.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.numMinimum.BackColor = System.Drawing.Color.Transparent
        Me.numMinimum.DecimalPlaces = 2
        Me.numMinimum.ThousandsSeparator = True
        Me.numMinimum.UpDownButtonFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.numMinimum.UpDownButtonForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.numMinimum.Location = New System.Drawing.Point(154, 200)
        Me.numMinimum.Name = "numMinimum"
        Me.numMinimum.Size = New System.Drawing.Size(156, 36)
        Me.numMinimum.TabIndex = 10
        Me.numMinimum.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        '
        'lblStart
        '
        Me.lblStart.AutoSize = True
        Me.lblStart.BackColor = System.Drawing.Color.Transparent
        Me.lblStart.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblStart.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblStart.Location = New System.Drawing.Point(18, 241)
        Me.lblStart.Name = "lblStart"
        Me.lblStart.TabIndex = 11
        Me.lblStart.Text = "Starts"
        '
        'dtpStart
        '
        Me.dtpStart.BorderRadius = 8
        Me.dtpStart.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dtpStart.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dtpStart.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dtpStart.BorderThickness = 1
        Me.dtpStart.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dtpStart.CheckedState.FillColor = System.Drawing.Color.White
        Me.dtpStart.CustomFormat = "MMM d, yyyy"
        Me.dtpStart.FillColor = System.Drawing.Color.White
        Me.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpStart.Location = New System.Drawing.Point(20, 264)
        Me.dtpStart.Name = "dtpStart"
        Me.dtpStart.Size = New System.Drawing.Size(154, 36)
        Me.dtpStart.TabIndex = 12
        '
        'cboStartTime
        '
        Me.cboStartTime.BorderRadius = 8
        Me.cboStartTime.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.cboStartTime.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cboStartTime.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.cboStartTime.BackColor = System.Drawing.Color.Transparent
        Me.cboStartTime.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboStartTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStartTime.ItemHeight = 30
        Me.cboStartTime.Location = New System.Drawing.Point(180, 264)
        Me.cboStartTime.Name = "cboStartTime"
        Me.cboStartTime.Size = New System.Drawing.Size(130, 36)
        Me.cboStartTime.TabIndex = 13
        '
        'lblExpiry
        '
        Me.lblExpiry.AutoSize = True
        Me.lblExpiry.BackColor = System.Drawing.Color.Transparent
        Me.lblExpiry.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblExpiry.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblExpiry.Location = New System.Drawing.Point(18, 305)
        Me.lblExpiry.Name = "lblExpiry"
        Me.lblExpiry.TabIndex = 14
        Me.lblExpiry.Text = "Expiry"
        '
        'cboExpiry
        '
        Me.cboExpiry.BorderRadius = 8
        Me.cboExpiry.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.cboExpiry.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cboExpiry.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.cboExpiry.BackColor = System.Drawing.Color.Transparent
        Me.cboExpiry.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboExpiry.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboExpiry.ItemHeight = 30
        Me.cboExpiry.Location = New System.Drawing.Point(20, 328)
        Me.cboExpiry.Name = "cboExpiry"
        Me.cboExpiry.Size = New System.Drawing.Size(141, 36)
        Me.cboExpiry.TabIndex = 15
        Me.cboExpiry.Items.AddRange(New Object() {"No expiry", "Ends on"})
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.BackColor = System.Drawing.Color.Transparent
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblStatus.Location = New System.Drawing.Point(167, 305)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.TabIndex = 16
        Me.lblStatus.Text = "Status"
        '
        'cboStatus
        '
        Me.cboStatus.BorderRadius = 8
        Me.cboStatus.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.cboStatus.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cboStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.cboStatus.BackColor = System.Drawing.Color.Transparent
        Me.cboStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStatus.ItemHeight = 30
        Me.cboStatus.Location = New System.Drawing.Point(169, 328)
        Me.cboStatus.Name = "cboStatus"
        Me.cboStatus.Size = New System.Drawing.Size(141, 36)
        Me.cboStatus.TabIndex = 17
        Me.cboStatus.Items.AddRange(New Object() {"Active", "Disabled"})
        '
        'lblStubs
        '
        Me.lblStubs.AutoSize = True
        Me.lblStubs.BackColor = System.Drawing.Color.Transparent
        Me.lblStubs.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblStubs.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblStubs.Location = New System.Drawing.Point(18, 433)
        Me.lblStubs.Name = "lblStubs"
        Me.lblStubs.TabIndex = 30
        Me.lblStubs.Text = "Stubs to print (pcs)"
        '
        'lblStubsNote
        '
        Me.lblStubsNote.AutoSize = True
        Me.lblStubsNote.BackColor = System.Drawing.Color.Transparent
        Me.lblStubsNote.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.lblStubsNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblStubsNote.Location = New System.Drawing.Point(166, 458)
        Me.lblStubsNote.Name = "lblStubsNote"
        Me.lblStubsNote.TabIndex = 32
        Me.lblStubsNote.Text = ""
        Me.lblStubsNote.MaximumSize = New System.Drawing.Size(150, 0)
        '
        'lblEnd
        '
        Me.lblEnd.AutoSize = True
        Me.lblEnd.BackColor = System.Drawing.Color.Transparent
        Me.lblEnd.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblEnd.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblEnd.Location = New System.Drawing.Point(18, 369)
        Me.lblEnd.Name = "lblEnd"
        Me.lblEnd.TabIndex = 18
        Me.lblEnd.Text = "Ends"
        '
        'dtpEnd
        '
        Me.dtpEnd.BorderRadius = 8
        Me.dtpEnd.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dtpEnd.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dtpEnd.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dtpEnd.BorderThickness = 1
        Me.dtpEnd.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dtpEnd.CheckedState.FillColor = System.Drawing.Color.White
        Me.dtpEnd.CustomFormat = "MMM d, yyyy"
        Me.dtpEnd.FillColor = System.Drawing.Color.White
        Me.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpEnd.Location = New System.Drawing.Point(20, 392)
        Me.dtpEnd.Name = "dtpEnd"
        Me.dtpEnd.Size = New System.Drawing.Size(154, 36)
        Me.dtpEnd.TabIndex = 19
        '
        'cboEndTime
        '
        Me.cboEndTime.BorderRadius = 8
        Me.cboEndTime.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.cboEndTime.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cboEndTime.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.cboEndTime.BackColor = System.Drawing.Color.Transparent
        Me.cboEndTime.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboEndTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboEndTime.ItemHeight = 30
        Me.cboEndTime.Location = New System.Drawing.Point(180, 392)
        Me.cboEndTime.Name = "cboEndTime"
        Me.cboEndTime.Size = New System.Drawing.Size(130, 36)
        Me.cboEndTime.TabIndex = 20
        '
        'btnSave
        '
        Me.btnSave.BorderRadius = 8
        Me.btnSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(20, 512)
        Me.btnSave.Image = Global.DentalClinic.My.Resources.Resources.icon_save_white
        Me.btnSave.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_save_gray
        Me.btnSave.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(290, 40)
        Me.btnSave.TabIndex = 21
        Me.btnSave.Text = "Add discount"
        '
        'btnStubs
        '
        Me.btnStubs.BorderRadius = 8
        Me.btnStubs.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnStubs.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnStubs.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStubs.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnStubs.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnStubs.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnStubs.Location = New System.Drawing.Point(20, 610)
        Me.btnStubs.Image = Global.DentalClinic.My.Resources.Resources.icon_print_azure
        Me.btnStubs.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_print_gray
        Me.btnStubs.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnStubs.Name = "btnStubs"
        Me.btnStubs.Size = New System.Drawing.Size(290, 38)
        Me.btnStubs.TabIndex = 33
        Me.btnStubs.Text = "Stubs and printing"
        Me.btnStubs.Visible = False
        '
        'btnClear
        '
        Me.btnClear.BorderRadius = 8
        Me.btnClear.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnClear.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnClear.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClear.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnClear.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnClear.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnClear.Location = New System.Drawing.Point(20, 562)
        Me.btnClear.Image = Global.DentalClinic.My.Resources.Resources.icon_clear_azure
        Me.btnClear.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_clear_gray
        Me.btnClear.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(290, 38)
        Me.btnClear.TabIndex = 22
        Me.btnClear.Text = "Clear"
        '
        'dgvDiscounts
        '
        Me.dgvDiscounts.AllowUserToAddRows = False
        Me.dgvDiscounts.AllowUserToDeleteRows = False
        Me.dgvDiscounts.AllowUserToResizeRows = False
        Me.dgvDiscounts.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvDiscounts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDiscounts.BackgroundColor = System.Drawing.Color.White
        Me.dgvDiscounts.ColumnHeadersHeight = 40
        Me.dgvDiscounts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvDiscounts.MultiSelect = False
        Me.dgvDiscounts.ReadOnly = True
        Me.dgvDiscounts.RowHeadersVisible = False
        Me.dgvDiscounts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDiscounts.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvDiscounts.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvDiscounts.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvDiscounts.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.dgvDiscounts.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.dgvDiscounts.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.dgvDiscounts.ThemeStyle.HeaderStyle.Height = 40
        Me.dgvDiscounts.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvDiscounts.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgvDiscounts.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvDiscounts.ThemeStyle.RowsStyle.Height = 38
        Me.dgvDiscounts.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(186, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.dgvDiscounts.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvDiscounts.Location = New System.Drawing.Point(374, 74)
        Me.dgvDiscounts.Name = "dgvDiscounts"
        Me.dgvDiscounts.Size = New System.Drawing.Size(652, 662)
        Me.dgvDiscounts.TabIndex = 23
        Me.dgvDiscounts.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        '
        'txtSearch
        '
        Me.txtSearch.BorderRadius = 8
        Me.txtSearch.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtSearch.Location = New System.Drawing.Point(746, 20)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(280, 36)
        Me.txtSearch.PlaceholderText = "Search coupons and sales"
        Me.txtSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'DiscountsPage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.pnlEntry)
        Me.Controls.Add(Me.dgvDiscounts)
        Me.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Name = "DiscountsPage"
        Me.Size = New System.Drawing.Size(1050, 760)
        Me.pnlEntry.ResumeLayout(False)
        Me.pnlEntry.PerformLayout()
        CType(Me.dgvDiscounts, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents pnlEntry As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblMode As System.Windows.Forms.Label
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents txtName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblCode As System.Windows.Forms.Label
    Friend WithEvents txtCode As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtStubs As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblPercent As System.Windows.Forms.Label
    Friend WithEvents numPercent As Guna.UI2.WinForms.Guna2NumericUpDown
    Friend WithEvents lblMinimum As System.Windows.Forms.Label
    Friend WithEvents numMinimum As Guna.UI2.WinForms.Guna2NumericUpDown
    Friend WithEvents lblStart As System.Windows.Forms.Label
    Friend WithEvents dtpStart As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents cboStartTime As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblExpiry As System.Windows.Forms.Label
    Friend WithEvents cboExpiry As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents cboStatus As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblEnd As System.Windows.Forms.Label
    Friend WithEvents lblStubsNote As System.Windows.Forms.Label
    Friend WithEvents lblStubs As System.Windows.Forms.Label
    Friend WithEvents dtpEnd As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents cboEndTime As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnSave As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnClear As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnStubs As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgvDiscounts As Guna.UI2.WinForms.Guna2DataGridView

    Friend WithEvents txtSearch As Guna.UI2.WinForms.Guna2TextBox

End Class
