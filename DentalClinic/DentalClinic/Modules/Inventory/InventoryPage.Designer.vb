<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InventoryPage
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
        Me.txtSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.cardLow = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblLow = New System.Windows.Forms.Label()
        Me.lblLowValue = New System.Windows.Forms.Label()
        Me.cardSoon = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblSoon = New System.Windows.Forms.Label()
        Me.lblSoonValue = New System.Windows.Forms.Label()
        Me.cardExpired = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblExpired = New System.Windows.Forms.Label()
        Me.lblExpiredValue = New System.Windows.Forms.Label()
        Me.btnExpired = New Guna.UI2.WinForms.Guna2Button()
        Me.pnlEntry = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblMode = New System.Windows.Forms.Label()
        Me.lblName = New System.Windows.Forms.Label()
        Me.txtName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblType = New System.Windows.Forms.Label()
        Me.cboType = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.lblLocation = New System.Windows.Forms.Label()
        Me.txtLocation = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblUnit = New System.Windows.Forms.Label()
        Me.cboUnit = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnNewUnit = New Guna.UI2.WinForms.Guna2Button()
        Me.lblPrice = New System.Windows.Forms.Label()
        Me.numPrice = New Guna.UI2.WinForms.Guna2NumericUpDown()
        Me.lblLowLevel = New System.Windows.Forms.Label()
        Me.numLow = New Guna.UI2.WinForms.Guna2NumericUpDown()
        Me.btnSave = New Guna.UI2.WinForms.Guna2Button()
        Me.btnClear = New Guna.UI2.WinForms.Guna2Button()
        Me.btnStock = New Guna.UI2.WinForms.Guna2Button()
        Me.btnDelete = New Guna.UI2.WinForms.Guna2Button()
        Me.dgvItems = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.cardLow.SuspendLayout()
        Me.cardSoon.SuspendLayout()
        Me.cardExpired.SuspendLayout()
        Me.pnlEntry.SuspendLayout()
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
        Me.lblTitle.Text = "Inventory"
        '
        'txtSearch
        '
        Me.txtSearch.BorderRadius = 8
        Me.txtSearch.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtSearch.Location = New System.Drawing.Point(706, 20)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(320, 36)
        Me.txtSearch.TabIndex = 1
        Me.txtSearch.PlaceholderText = "Search item, type or location"
        Me.txtSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'cardLow
        '
        Me.cardLow.Controls.Add(Me.lblLow)
        Me.cardLow.Controls.Add(Me.lblLowValue)
        Me.cardLow.BackColor = System.Drawing.Color.Transparent
        Me.cardLow.BorderRadius = 12
        Me.cardLow.FillColor = System.Drawing.Color.White
        Me.cardLow.Location = New System.Drawing.Point(24, 70)
        Me.cardLow.Name = "cardLow"
        Me.cardLow.Size = New System.Drawing.Size(294, 84)
        Me.cardLow.TabIndex = 2
        '
        'lblLow
        '
        Me.lblLow.AutoSize = True
        Me.lblLow.BackColor = System.Drawing.Color.Transparent
        Me.lblLow.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblLow.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblLow.Location = New System.Drawing.Point(18, 6)
        Me.lblLow.Name = "lblLow"
        Me.lblLow.TabIndex = 3
        Me.lblLow.Text = "Low or out of stock"
        '
        'lblLowValue
        '
        Me.lblLowValue.AutoSize = True
        Me.lblLowValue.BackColor = System.Drawing.Color.Transparent
        Me.lblLowValue.Font = New System.Drawing.Font("Segoe UI Semibold", 21!)
        Me.lblLowValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.lblLowValue.Location = New System.Drawing.Point(14, 34)
        Me.lblLowValue.Name = "lblLowValue"
        Me.lblLowValue.TabIndex = 4
        Me.lblLowValue.Text = "0"
        '
        'cardSoon
        '
        Me.cardSoon.Controls.Add(Me.lblSoon)
        Me.cardSoon.Controls.Add(Me.lblSoonValue)
        Me.cardSoon.BackColor = System.Drawing.Color.Transparent
        Me.cardSoon.BorderRadius = 12
        Me.cardSoon.FillColor = System.Drawing.Color.White
        Me.cardSoon.Location = New System.Drawing.Point(338, 70)
        Me.cardSoon.Name = "cardSoon"
        Me.cardSoon.Size = New System.Drawing.Size(334, 84)
        Me.cardSoon.TabIndex = 5
        '
        'lblSoon
        '
        Me.lblSoon.AutoSize = True
        Me.lblSoon.BackColor = System.Drawing.Color.Transparent
        Me.lblSoon.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblSoon.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblSoon.Location = New System.Drawing.Point(18, 6)
        Me.lblSoon.Name = "lblSoon"
        Me.lblSoon.TabIndex = 6
        Me.lblSoon.Text = "Expires in 30 days"
        '
        'lblSoonValue
        '
        Me.lblSoonValue.AutoSize = True
        Me.lblSoonValue.BackColor = System.Drawing.Color.Transparent
        Me.lblSoonValue.Font = New System.Drawing.Font("Segoe UI Semibold", 21!)
        Me.lblSoonValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.lblSoonValue.Location = New System.Drawing.Point(14, 34)
        Me.lblSoonValue.Name = "lblSoonValue"
        Me.lblSoonValue.TabIndex = 7
        Me.lblSoonValue.Text = "0"
        '
        'cardExpired
        '
        Me.cardExpired.Controls.Add(Me.lblExpired)
        Me.cardExpired.Controls.Add(Me.lblExpiredValue)
        Me.cardExpired.Controls.Add(Me.btnExpired)
        Me.cardExpired.BackColor = System.Drawing.Color.Transparent
        Me.cardExpired.BorderRadius = 12
        Me.cardExpired.FillColor = System.Drawing.Color.White
        Me.cardExpired.Location = New System.Drawing.Point(692, 70)
        Me.cardExpired.Name = "cardExpired"
        Me.cardExpired.Size = New System.Drawing.Size(334, 84)
        Me.cardExpired.TabIndex = 8
        '
        'lblExpired
        '
        Me.lblExpired.AutoSize = True
        Me.lblExpired.BackColor = System.Drawing.Color.Transparent
        Me.lblExpired.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblExpired.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblExpired.Location = New System.Drawing.Point(18, 6)
        Me.lblExpired.Name = "lblExpired"
        Me.lblExpired.TabIndex = 9
        Me.lblExpired.Text = "Has expired stock"
        '
        'lblExpiredValue
        '
        Me.lblExpiredValue.AutoSize = True
        Me.lblExpiredValue.BackColor = System.Drawing.Color.Transparent
        Me.lblExpiredValue.Font = New System.Drawing.Font("Segoe UI Semibold", 21!)
        Me.lblExpiredValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.lblExpiredValue.Location = New System.Drawing.Point(14, 34)
        Me.lblExpiredValue.Name = "lblExpiredValue"
        Me.lblExpiredValue.TabIndex = 10
        Me.lblExpiredValue.Text = "0"
        '
        'btnExpired
        '
        Me.btnExpired.BorderRadius = 8
        Me.btnExpired.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnExpired.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnExpired.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExpired.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnExpired.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnExpired.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnExpired.Location = New System.Drawing.Point(184, 24)
        Me.btnExpired.Name = "btnExpired"
        Me.btnExpired.Size = New System.Drawing.Size(132, 36)
        Me.btnExpired.TabIndex = 11
        Me.btnExpired.Text = "Expired items"
        '
        'pnlEntry
        '
        Me.pnlEntry.Controls.Add(Me.lblMode)
        Me.pnlEntry.Controls.Add(Me.lblName)
        Me.pnlEntry.Controls.Add(Me.txtName)
        Me.pnlEntry.Controls.Add(Me.lblType)
        Me.pnlEntry.Controls.Add(Me.cboType)
        Me.pnlEntry.Controls.Add(Me.lblLocation)
        Me.pnlEntry.Controls.Add(Me.txtLocation)
        Me.pnlEntry.Controls.Add(Me.lblUnit)
        Me.pnlEntry.Controls.Add(Me.cboUnit)
        Me.pnlEntry.Controls.Add(Me.btnNewUnit)
        Me.pnlEntry.Controls.Add(Me.lblPrice)
        Me.pnlEntry.Controls.Add(Me.numPrice)
        Me.pnlEntry.Controls.Add(Me.lblLowLevel)
        Me.pnlEntry.Controls.Add(Me.numLow)
        Me.pnlEntry.Controls.Add(Me.btnSave)
        Me.pnlEntry.Controls.Add(Me.btnClear)
        Me.pnlEntry.Controls.Add(Me.btnStock)
        Me.pnlEntry.Controls.Add(Me.btnDelete)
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
        Me.lblMode.Location = New System.Drawing.Point(17, 14)
        Me.lblMode.Name = "lblMode"
        Me.lblMode.TabIndex = 13
        Me.lblMode.Text = "Add an item"
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.BackColor = System.Drawing.Color.Transparent
        Me.lblName.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblName.Location = New System.Drawing.Point(18, 41)
        Me.lblName.Name = "lblName"
        Me.lblName.TabIndex = 14
        Me.lblName.Text = "Item"
        '
        'txtName
        '
        Me.txtName.BorderRadius = 8
        Me.txtName.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtName.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtName.Location = New System.Drawing.Point(20, 66)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(254, 36)
        Me.txtName.TabIndex = 15
        Me.txtName.MaxLength = 100
        '
        'lblType
        '
        Me.lblType.AutoSize = True
        Me.lblType.BackColor = System.Drawing.Color.Transparent
        Me.lblType.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblType.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblType.Location = New System.Drawing.Point(18, 103)
        Me.lblType.Name = "lblType"
        Me.lblType.TabIndex = 16
        Me.lblType.Text = "Type"
        '
        'cboType
        '
        Me.cboType.BorderRadius = 8
        Me.cboType.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.cboType.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cboType.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.cboType.BackColor = System.Drawing.Color.Transparent
        Me.cboType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboType.ItemHeight = 30
        Me.cboType.Location = New System.Drawing.Point(20, 128)
        Me.cboType.Name = "cboType"
        Me.cboType.Size = New System.Drawing.Size(132, 36)
        Me.cboType.TabIndex = 17
        Me.cboType.Items.AddRange(New Object() {"Consumable", "Equipment", "Retail"})
        '
        'lblLocation
        '
        Me.lblLocation.AutoSize = True
        Me.lblLocation.BackColor = System.Drawing.Color.Transparent
        Me.lblLocation.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblLocation.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblLocation.Location = New System.Drawing.Point(158, 103)
        Me.lblLocation.Name = "lblLocation"
        Me.lblLocation.TabIndex = 18
        Me.lblLocation.Text = "Location code"
        '
        'txtLocation
        '
        Me.txtLocation.BorderRadius = 8
        Me.txtLocation.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtLocation.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtLocation.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtLocation.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtLocation.Location = New System.Drawing.Point(160, 128)
        Me.txtLocation.Name = "txtLocation"
        Me.txtLocation.Size = New System.Drawing.Size(114, 36)
        Me.txtLocation.TabIndex = 19
        Me.txtLocation.MaxLength = 20
        '
        'lblUnit
        '
        Me.lblUnit.AutoSize = True
        Me.lblUnit.BackColor = System.Drawing.Color.Transparent
        Me.lblUnit.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblUnit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblUnit.Location = New System.Drawing.Point(18, 165)
        Me.lblUnit.Name = "lblUnit"
        Me.lblUnit.TabIndex = 20
        Me.lblUnit.Text = "Unit"
        '
        'cboUnit
        '
        Me.cboUnit.BorderRadius = 8
        Me.cboUnit.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.cboUnit.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cboUnit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.cboUnit.BackColor = System.Drawing.Color.Transparent
        Me.cboUnit.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboUnit.ItemHeight = 30
        Me.cboUnit.Location = New System.Drawing.Point(20, 190)
        Me.cboUnit.Name = "cboUnit"
        Me.cboUnit.Size = New System.Drawing.Size(154, 36)
        Me.cboUnit.TabIndex = 21
        '
        'btnNewUnit
        '
        Me.btnNewUnit.BorderRadius = 8
        Me.btnNewUnit.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnNewUnit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnNewUnit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNewUnit.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnNewUnit.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnNewUnit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnNewUnit.Location = New System.Drawing.Point(182, 190)
        Me.btnNewUnit.Name = "btnNewUnit"
        Me.btnNewUnit.Size = New System.Drawing.Size(92, 36)
        Me.btnNewUnit.TabIndex = 22
        Me.btnNewUnit.Text = "New unit"
        '
        'lblPrice
        '
        Me.lblPrice.AutoSize = True
        Me.lblPrice.BackColor = System.Drawing.Color.Transparent
        Me.lblPrice.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblPrice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblPrice.Location = New System.Drawing.Point(18, 227)
        Me.lblPrice.Name = "lblPrice"
        Me.lblPrice.TabIndex = 23
        Me.lblPrice.Text = "Price (retail)"
        '
        'numPrice
        '
        Me.numPrice.BorderRadius = 8
        Me.numPrice.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.numPrice.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.numPrice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.numPrice.BackColor = System.Drawing.Color.Transparent
        Me.numPrice.DecimalPlaces = 2
        Me.numPrice.ThousandsSeparator = True
        Me.numPrice.UpDownButtonFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.numPrice.UpDownButtonForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.numPrice.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.numPrice.Location = New System.Drawing.Point(20, 252)
        Me.numPrice.Name = "numPrice"
        Me.numPrice.Size = New System.Drawing.Size(123, 36)
        Me.numPrice.TabIndex = 24
        '
        'lblLowLevel
        '
        Me.lblLowLevel.AutoSize = True
        Me.lblLowLevel.BackColor = System.Drawing.Color.Transparent
        Me.lblLowLevel.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblLowLevel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblLowLevel.Location = New System.Drawing.Point(149, 227)
        Me.lblLowLevel.Name = "lblLowLevel"
        Me.lblLowLevel.TabIndex = 25
        Me.lblLowLevel.Text = "Alert at (0 = off)"
        '
        'numLow
        '
        Me.numLow.BorderRadius = 8
        Me.numLow.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.numLow.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.numLow.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.numLow.BackColor = System.Drawing.Color.Transparent
        Me.numLow.DecimalPlaces = 2
        Me.numLow.ThousandsSeparator = True
        Me.numLow.UpDownButtonFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.numLow.UpDownButtonForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.numLow.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.numLow.Location = New System.Drawing.Point(151, 252)
        Me.numLow.Name = "numLow"
        Me.numLow.Size = New System.Drawing.Size(123, 36)
        Me.numLow.TabIndex = 26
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
        Me.btnSave.Location = New System.Drawing.Point(20, 304)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(166, 40)
        Me.btnSave.TabIndex = 27
        Me.btnSave.Text = "Add item"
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
        Me.btnClear.Location = New System.Drawing.Point(194, 304)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(80, 40)
        Me.btnClear.TabIndex = 28
        Me.btnClear.Text = "Clear"
        '
        'btnStock
        '
        Me.btnStock.BorderRadius = 8
        Me.btnStock.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnStock.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnStock.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStock.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnStock.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnStock.ForeColor = System.Drawing.Color.White
        Me.btnStock.Location = New System.Drawing.Point(20, 388)
        Me.btnStock.Name = "btnStock"
        Me.btnStock.Size = New System.Drawing.Size(254, 44)
        Me.btnStock.TabIndex = 29
        Me.btnStock.Text = "Stock in / stock out"
        Me.btnStock.Enabled = False
        '
        'btnDelete
        '
        Me.btnDelete.BorderRadius = 8
        Me.btnDelete.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnDelete.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.FillColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(20, 442)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(254, 38)
        Me.btnDelete.TabIndex = 30
        Me.btnDelete.Text = "Delete item"
        Me.btnDelete.Enabled = False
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
        Me.dgvItems.Location = New System.Drawing.Point(338, 174)
        Me.dgvItems.Name = "dgvItems"
        Me.dgvItems.Size = New System.Drawing.Size(688, 562)
        Me.dgvItems.TabIndex = 31
        Me.dgvItems.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        '
        'InventoryPage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.cardLow)
        Me.Controls.Add(Me.cardSoon)
        Me.Controls.Add(Me.cardExpired)
        Me.Controls.Add(Me.pnlEntry)
        Me.Controls.Add(Me.dgvItems)
        Me.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Name = "InventoryPage"
        Me.Size = New System.Drawing.Size(1050, 760)
        Me.cardLow.ResumeLayout(False)
        Me.cardLow.PerformLayout()
        Me.cardSoon.ResumeLayout(False)
        Me.cardSoon.PerformLayout()
        Me.cardExpired.ResumeLayout(False)
        Me.cardExpired.PerformLayout()
        Me.pnlEntry.ResumeLayout(False)
        Me.pnlEntry.PerformLayout()
        CType(Me.dgvItems, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents txtSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents cardLow As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblLow As System.Windows.Forms.Label
    Friend WithEvents lblLowValue As System.Windows.Forms.Label
    Friend WithEvents cardSoon As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblSoon As System.Windows.Forms.Label
    Friend WithEvents lblSoonValue As System.Windows.Forms.Label
    Friend WithEvents cardExpired As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblExpired As System.Windows.Forms.Label
    Friend WithEvents lblExpiredValue As System.Windows.Forms.Label
    Friend WithEvents btnExpired As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents pnlEntry As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblMode As System.Windows.Forms.Label
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents txtName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblType As System.Windows.Forms.Label
    Friend WithEvents cboType As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblLocation As System.Windows.Forms.Label
    Friend WithEvents txtLocation As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblUnit As System.Windows.Forms.Label
    Friend WithEvents cboUnit As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnNewUnit As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblPrice As System.Windows.Forms.Label
    Friend WithEvents numPrice As Guna.UI2.WinForms.Guna2NumericUpDown
    Friend WithEvents lblLowLevel As System.Windows.Forms.Label
    Friend WithEvents numLow As Guna.UI2.WinForms.Guna2NumericUpDown
    Friend WithEvents btnSave As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnClear As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnStock As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnDelete As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgvItems As Guna.UI2.WinForms.Guna2DataGridView

End Class
