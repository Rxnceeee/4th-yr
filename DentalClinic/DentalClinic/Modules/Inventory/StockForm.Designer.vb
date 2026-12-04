<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class StockForm
    Inherits System.Windows.Forms.Form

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
        Me.pnlIn = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblIn = New System.Windows.Forms.Label()
        Me.lblInQuantity = New System.Windows.Forms.Label()
        Me.numIn = New Guna.UI2.WinForms.Guna2NumericUpDown()
        Me.lblExpiry = New System.Windows.Forms.Label()
        Me.cboExpiry = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.dtpExpiry = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.btnIn = New Guna.UI2.WinForms.Guna2Button()
        Me.pnlOut = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblOut = New System.Windows.Forms.Label()
        Me.lblOutHint = New System.Windows.Forms.Label()
        Me.lblOutQuantity = New System.Windows.Forms.Label()
        Me.numOut = New Guna.UI2.WinForms.Guna2NumericUpDown()
        Me.lblReason = New System.Windows.Forms.Label()
        Me.cboReason = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnOut = New Guna.UI2.WinForms.Guna2Button()
        Me.lblBatches = New System.Windows.Forms.Label()
        Me.dgvBatches = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.lblMoves = New System.Windows.Forms.Label()
        Me.dgvMoves = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.pnlIn.SuspendLayout()
        Me.pnlOut.SuspendLayout()
        CType(Me.dgvBatches, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvMoves, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 21!)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblTitle.Location = New System.Drawing.Point(20, 14)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Item"
        Me.lblTitle.UseMnemonic = False
        '
        'pnlIn
        '
        Me.pnlIn.Controls.Add(Me.lblIn)
        Me.pnlIn.Controls.Add(Me.lblInQuantity)
        Me.pnlIn.Controls.Add(Me.numIn)
        Me.pnlIn.Controls.Add(Me.lblExpiry)
        Me.pnlIn.Controls.Add(Me.cboExpiry)
        Me.pnlIn.Controls.Add(Me.dtpExpiry)
        Me.pnlIn.Controls.Add(Me.btnIn)
        Me.pnlIn.BackColor = System.Drawing.Color.Transparent
        Me.pnlIn.BorderRadius = 12
        Me.pnlIn.FillColor = System.Drawing.Color.White
        Me.pnlIn.Location = New System.Drawing.Point(24, 66)
        Me.pnlIn.Name = "pnlIn"
        Me.pnlIn.Size = New System.Drawing.Size(294, 280)
        Me.pnlIn.TabIndex = 1
        '
        'lblIn
        '
        Me.lblIn.AutoSize = True
        Me.lblIn.BackColor = System.Drawing.Color.Transparent
        Me.lblIn.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblIn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblIn.Location = New System.Drawing.Point(17, 14)
        Me.lblIn.Name = "lblIn"
        Me.lblIn.TabIndex = 2
        Me.lblIn.Text = "Stock in"
        '
        'lblInQuantity
        '
        Me.lblInQuantity.AutoSize = True
        Me.lblInQuantity.BackColor = System.Drawing.Color.Transparent
        Me.lblInQuantity.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblInQuantity.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblInQuantity.Location = New System.Drawing.Point(18, 41)
        Me.lblInQuantity.Name = "lblInQuantity"
        Me.lblInQuantity.TabIndex = 3
        Me.lblInQuantity.Text = "Quantity"
        '
        'numIn
        '
        Me.numIn.BorderRadius = 8
        Me.numIn.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.numIn.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.numIn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.numIn.BackColor = System.Drawing.Color.Transparent
        Me.numIn.DecimalPlaces = 2
        Me.numIn.ThousandsSeparator = True
        Me.numIn.UpDownButtonFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.numIn.UpDownButtonForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.numIn.Location = New System.Drawing.Point(20, 64)
        Me.numIn.Name = "numIn"
        Me.numIn.Size = New System.Drawing.Size(254, 36)
        Me.numIn.TabIndex = 4
        Me.numIn.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        '
        'lblExpiry
        '
        Me.lblExpiry.AutoSize = True
        Me.lblExpiry.BackColor = System.Drawing.Color.Transparent
        Me.lblExpiry.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblExpiry.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblExpiry.Location = New System.Drawing.Point(18, 105)
        Me.lblExpiry.Name = "lblExpiry"
        Me.lblExpiry.TabIndex = 5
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
        Me.cboExpiry.Location = New System.Drawing.Point(20, 128)
        Me.cboExpiry.Name = "cboExpiry"
        Me.cboExpiry.Size = New System.Drawing.Size(254, 36)
        Me.cboExpiry.TabIndex = 6
        Me.cboExpiry.Items.AddRange(New Object() {"Expires on", "No expiry"})
        '
        'dtpExpiry
        '
        Me.dtpExpiry.BorderRadius = 8
        Me.dtpExpiry.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dtpExpiry.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dtpExpiry.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dtpExpiry.BorderThickness = 1
        Me.dtpExpiry.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dtpExpiry.CheckedState.FillColor = System.Drawing.Color.White
        Me.dtpExpiry.CustomFormat = "MMM d, yyyy"
        Me.dtpExpiry.FillColor = System.Drawing.Color.White
        Me.dtpExpiry.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpExpiry.Location = New System.Drawing.Point(20, 172)
        Me.dtpExpiry.Name = "dtpExpiry"
        Me.dtpExpiry.Size = New System.Drawing.Size(254, 36)
        Me.dtpExpiry.TabIndex = 7
        '
        'btnIn
        '
        Me.btnIn.BorderRadius = 8
        Me.btnIn.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnIn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnIn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnIn.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnIn.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnIn.ForeColor = System.Drawing.Color.White
        Me.btnIn.Location = New System.Drawing.Point(20, 222)
        Me.btnIn.Name = "btnIn"
        Me.btnIn.Size = New System.Drawing.Size(254, 40)
        Me.btnIn.TabIndex = 8
        Me.btnIn.Text = "Add stock"
        '
        'pnlOut
        '
        Me.pnlOut.Controls.Add(Me.lblOut)
        Me.pnlOut.Controls.Add(Me.lblOutHint)
        Me.pnlOut.Controls.Add(Me.lblOutQuantity)
        Me.pnlOut.Controls.Add(Me.numOut)
        Me.pnlOut.Controls.Add(Me.lblReason)
        Me.pnlOut.Controls.Add(Me.cboReason)
        Me.pnlOut.Controls.Add(Me.btnOut)
        Me.pnlOut.BackColor = System.Drawing.Color.Transparent
        Me.pnlOut.BorderRadius = 12
        Me.pnlOut.FillColor = System.Drawing.Color.White
        Me.pnlOut.Location = New System.Drawing.Point(24, 362)
        Me.pnlOut.Name = "pnlOut"
        Me.pnlOut.Size = New System.Drawing.Size(294, 274)
        Me.pnlOut.TabIndex = 9
        '
        'lblOut
        '
        Me.lblOut.AutoSize = True
        Me.lblOut.BackColor = System.Drawing.Color.Transparent
        Me.lblOut.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblOut.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblOut.Location = New System.Drawing.Point(17, 14)
        Me.lblOut.Name = "lblOut"
        Me.lblOut.TabIndex = 10
        Me.lblOut.Text = "Stock out"
        '
        'lblOutHint
        '
        Me.lblOutHint.AutoSize = True
        Me.lblOutHint.BackColor = System.Drawing.Color.Transparent
        Me.lblOutHint.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblOutHint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblOutHint.Location = New System.Drawing.Point(18, 40)
        Me.lblOutHint.Name = "lblOutHint"
        Me.lblOutHint.TabIndex = 11
        Me.lblOutHint.Text = "Taken from the stock selected at the right"
        '
        'lblOutQuantity
        '
        Me.lblOutQuantity.AutoSize = True
        Me.lblOutQuantity.BackColor = System.Drawing.Color.Transparent
        Me.lblOutQuantity.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblOutQuantity.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblOutQuantity.Location = New System.Drawing.Point(18, 63)
        Me.lblOutQuantity.Name = "lblOutQuantity"
        Me.lblOutQuantity.TabIndex = 12
        Me.lblOutQuantity.Text = "Quantity"
        '
        'numOut
        '
        Me.numOut.BorderRadius = 8
        Me.numOut.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.numOut.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.numOut.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.numOut.BackColor = System.Drawing.Color.Transparent
        Me.numOut.DecimalPlaces = 2
        Me.numOut.ThousandsSeparator = True
        Me.numOut.UpDownButtonFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.numOut.UpDownButtonForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.numOut.Location = New System.Drawing.Point(20, 86)
        Me.numOut.Name = "numOut"
        Me.numOut.Size = New System.Drawing.Size(254, 36)
        Me.numOut.TabIndex = 13
        Me.numOut.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        '
        'lblReason
        '
        Me.lblReason.AutoSize = True
        Me.lblReason.BackColor = System.Drawing.Color.Transparent
        Me.lblReason.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblReason.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblReason.Location = New System.Drawing.Point(18, 127)
        Me.lblReason.Name = "lblReason"
        Me.lblReason.TabIndex = 14
        Me.lblReason.Text = "Reason"
        '
        'cboReason
        '
        Me.cboReason.BorderRadius = 8
        Me.cboReason.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.cboReason.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cboReason.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.cboReason.BackColor = System.Drawing.Color.Transparent
        Me.cboReason.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboReason.ItemHeight = 30
        Me.cboReason.Location = New System.Drawing.Point(20, 150)
        Me.cboReason.Name = "cboReason"
        Me.cboReason.Size = New System.Drawing.Size(254, 36)
        Me.cboReason.TabIndex = 15
        Me.cboReason.Items.AddRange(New Object() {"Used", "Expired or damaged", "Correction"})
        '
        'btnOut
        '
        Me.btnOut.BorderRadius = 8
        Me.btnOut.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnOut.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnOut.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOut.FillColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnOut.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnOut.ForeColor = System.Drawing.Color.White
        Me.btnOut.Location = New System.Drawing.Point(20, 212)
        Me.btnOut.Name = "btnOut"
        Me.btnOut.Size = New System.Drawing.Size(254, 40)
        Me.btnOut.TabIndex = 16
        Me.btnOut.Text = "Take out"
        '
        'lblBatches
        '
        Me.lblBatches.AutoSize = True
        Me.lblBatches.BackColor = System.Drawing.Color.Transparent
        Me.lblBatches.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblBatches.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblBatches.Location = New System.Drawing.Point(336, 66)
        Me.lblBatches.Name = "lblBatches"
        Me.lblBatches.TabIndex = 17
        Me.lblBatches.Text = "In stock now"
        '
        'dgvBatches
        '
        Me.dgvBatches.AllowUserToAddRows = False
        Me.dgvBatches.AllowUserToDeleteRows = False
        Me.dgvBatches.AllowUserToResizeRows = False
        Me.dgvBatches.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvBatches.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvBatches.BackgroundColor = System.Drawing.Color.White
        Me.dgvBatches.ColumnHeadersHeight = 40
        Me.dgvBatches.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvBatches.MultiSelect = False
        Me.dgvBatches.ReadOnly = True
        Me.dgvBatches.RowHeadersVisible = False
        Me.dgvBatches.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvBatches.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvBatches.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvBatches.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvBatches.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.dgvBatches.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.dgvBatches.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.dgvBatches.ThemeStyle.HeaderStyle.Height = 40
        Me.dgvBatches.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvBatches.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgvBatches.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvBatches.ThemeStyle.RowsStyle.Height = 38
        Me.dgvBatches.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(186, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.dgvBatches.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvBatches.Location = New System.Drawing.Point(338, 94)
        Me.dgvBatches.Name = "dgvBatches"
        Me.dgvBatches.Size = New System.Drawing.Size(638, 200)
        Me.dgvBatches.TabIndex = 18
        '
        'lblMoves
        '
        Me.lblMoves.AutoSize = True
        Me.lblMoves.BackColor = System.Drawing.Color.Transparent
        Me.lblMoves.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblMoves.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblMoves.Location = New System.Drawing.Point(336, 314)
        Me.lblMoves.Name = "lblMoves"
        Me.lblMoves.TabIndex = 19
        Me.lblMoves.Text = "Stock in and out"
        '
        'dgvMoves
        '
        Me.dgvMoves.AllowUserToAddRows = False
        Me.dgvMoves.AllowUserToDeleteRows = False
        Me.dgvMoves.AllowUserToResizeRows = False
        Me.dgvMoves.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvMoves.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvMoves.BackgroundColor = System.Drawing.Color.White
        Me.dgvMoves.ColumnHeadersHeight = 40
        Me.dgvMoves.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvMoves.MultiSelect = False
        Me.dgvMoves.ReadOnly = True
        Me.dgvMoves.RowHeadersVisible = False
        Me.dgvMoves.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvMoves.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvMoves.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvMoves.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvMoves.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.dgvMoves.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.dgvMoves.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.dgvMoves.ThemeStyle.HeaderStyle.Height = 40
        Me.dgvMoves.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvMoves.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgvMoves.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvMoves.ThemeStyle.RowsStyle.Height = 38
        Me.dgvMoves.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(186, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.dgvMoves.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvMoves.Location = New System.Drawing.Point(338, 342)
        Me.dgvMoves.Name = "dgvMoves"
        Me.dgvMoves.Size = New System.Drawing.Size(638, 294)
        Me.dgvMoves.TabIndex = 20
        '
        'StockForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1000, 660)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.pnlIn)
        Me.Controls.Add(Me.pnlOut)
        Me.Controls.Add(Me.lblBatches)
        Me.Controls.Add(Me.dgvBatches)
        Me.Controls.Add(Me.lblMoves)
        Me.Controls.Add(Me.dgvMoves)
        Me.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Name = "StockForm"
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Stock"
        Me.pnlIn.ResumeLayout(False)
        Me.pnlIn.PerformLayout()
        Me.pnlOut.ResumeLayout(False)
        Me.pnlOut.PerformLayout()
        CType(Me.dgvBatches, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvMoves, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents pnlIn As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblIn As System.Windows.Forms.Label
    Friend WithEvents lblInQuantity As System.Windows.Forms.Label
    Friend WithEvents numIn As Guna.UI2.WinForms.Guna2NumericUpDown
    Friend WithEvents lblExpiry As System.Windows.Forms.Label
    Friend WithEvents cboExpiry As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents dtpExpiry As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents btnIn As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents pnlOut As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblOut As System.Windows.Forms.Label
    Friend WithEvents lblOutHint As System.Windows.Forms.Label
    Friend WithEvents lblOutQuantity As System.Windows.Forms.Label
    Friend WithEvents numOut As Guna.UI2.WinForms.Guna2NumericUpDown
    Friend WithEvents lblReason As System.Windows.Forms.Label
    Friend WithEvents cboReason As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnOut As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblBatches As System.Windows.Forms.Label
    Friend WithEvents dgvBatches As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents lblMoves As System.Windows.Forms.Label
    Friend WithEvents dgvMoves As Guna.UI2.WinForms.Guna2DataGridView

End Class
