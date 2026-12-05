<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CounterPage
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
        Me.btnReceipt = New Guna.UI2.WinForms.Guna2Button()
        Me.lblPast = New System.Windows.Forms.Label()
        Me.tglPast = New Guna.UI2.WinForms.Guna2ToggleSwitch()
        Me.lblNew = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.txtSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.pnlEntry = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblMode = New System.Windows.Forms.Label()
        Me.dgvCart = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnRemove = New Guna.UI2.WinForms.Guna2Button()
        Me.btnClear = New Guna.UI2.WinForms.Guna2Button()
        Me.lblDiscount = New System.Windows.Forms.Label()
        Me.cboDiscount = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.lblReference = New System.Windows.Forms.Label()
        Me.txtReference = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblSubtotal = New System.Windows.Forms.Label()
        Me.lblLess = New System.Windows.Forms.Label()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.lblCash = New System.Windows.Forms.Label()
        Me.numCash = New Guna.UI2.WinForms.Guna2NumericUpDown()
        Me.lblChange = New System.Windows.Forms.Label()
        Me.btnPay = New Guna.UI2.WinForms.Guna2Button()
        Me.lblHint = New System.Windows.Forms.Label()
        Me.lblQuantity = New System.Windows.Forms.Label()
        Me.numQuantity = New Guna.UI2.WinForms.Guna2NumericUpDown()
        Me.dgvItems = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.pnlEntry.SuspendLayout()
        CType(Me.dgvCart, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.lblTitle.Text = "Counter sales"
        '
        'txtSearch
        '
        Me.txtSearch.BorderRadius = 8
        Me.txtSearch.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtSearch.Location = New System.Drawing.Point(576, 20)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(240, 36)
        Me.txtSearch.TabIndex = 1
        Me.txtSearch.PlaceholderText = "Search"
        Me.txtSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'pnlEntry
        '
        Me.pnlEntry.Controls.Add(Me.lblMode)
        Me.pnlEntry.Controls.Add(Me.dgvCart)
        Me.pnlEntry.Controls.Add(Me.btnRemove)
        Me.pnlEntry.Controls.Add(Me.btnClear)
        Me.pnlEntry.Controls.Add(Me.lblDiscount)
        Me.pnlEntry.Controls.Add(Me.cboDiscount)
        Me.pnlEntry.Controls.Add(Me.lblReference)
        Me.pnlEntry.Controls.Add(Me.txtReference)
        Me.pnlEntry.Controls.Add(Me.lblSubtotal)
        Me.pnlEntry.Controls.Add(Me.lblLess)
        Me.pnlEntry.Controls.Add(Me.lblTotal)
        Me.pnlEntry.Controls.Add(Me.lblCash)
        Me.pnlEntry.Controls.Add(Me.numCash)
        Me.pnlEntry.Controls.Add(Me.lblChange)
        Me.pnlEntry.Controls.Add(Me.btnPay)
        Me.pnlEntry.BackColor = System.Drawing.Color.Transparent
        Me.pnlEntry.BorderRadius = 12
        Me.pnlEntry.FillColor = System.Drawing.Color.White
        Me.pnlEntry.Location = New System.Drawing.Point(24, 74)
        Me.pnlEntry.Name = "pnlEntry"
        Me.pnlEntry.Size = New System.Drawing.Size(400, 662)
        Me.pnlEntry.TabIndex = 3
        Me.pnlEntry.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        '
        'lblMode
        '
        Me.lblMode.AutoSize = True
        Me.lblMode.BackColor = System.Drawing.Color.Transparent
        Me.lblMode.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblMode.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblMode.Location = New System.Drawing.Point(17, 12)
        Me.lblMode.Name = "lblMode"
        Me.lblMode.TabIndex = 4
        Me.lblMode.Text = "This sale"
        '
        'dgvCart
        '
        Me.dgvCart.AllowUserToAddRows = False
        Me.dgvCart.AllowUserToDeleteRows = False
        Me.dgvCart.AllowUserToResizeRows = False
        Me.dgvCart.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvCart.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvCart.BackgroundColor = System.Drawing.Color.White
        Me.dgvCart.ColumnHeadersHeight = 40
        Me.dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvCart.MultiSelect = False
        Me.dgvCart.ReadOnly = True
        Me.dgvCart.RowHeadersVisible = False
        Me.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvCart.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvCart.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvCart.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvCart.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.dgvCart.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.dgvCart.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.dgvCart.ThemeStyle.HeaderStyle.Height = 40
        Me.dgvCart.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvCart.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgvCart.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvCart.ThemeStyle.RowsStyle.Height = 38
        Me.dgvCart.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(186, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.dgvCart.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvCart.Location = New System.Drawing.Point(20, 42)
        Me.dgvCart.Name = "dgvCart"
        Me.dgvCart.Size = New System.Drawing.Size(360, 168)
        Me.dgvCart.TabIndex = 5
        Me.dgvCart.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        '
        'btnRemove
        '
        Me.btnRemove.BorderRadius = 8
        Me.btnRemove.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnRemove.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnRemove.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRemove.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnRemove.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnRemove.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnRemove.Location = New System.Drawing.Point(20, 218)
        Me.btnRemove.Image = Global.DentalClinic.My.Resources.Resources.icon_remove_azure
        Me.btnRemove.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_remove_gray
        Me.btnRemove.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnRemove.Name = "btnRemove"
        Me.btnRemove.Size = New System.Drawing.Size(175, 34)
        Me.btnRemove.TabIndex = 6
        Me.btnRemove.Text = "Remove item"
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
        Me.btnClear.Location = New System.Drawing.Point(205, 218)
        Me.btnClear.Image = Global.DentalClinic.My.Resources.Resources.icon_clear_azure
        Me.btnClear.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_clear_gray
        Me.btnClear.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(175, 34)
        Me.btnClear.TabIndex = 7
        Me.btnClear.Text = "Clear sale"
        '
        'lblDiscount
        '
        Me.lblDiscount.AutoSize = True
        Me.lblDiscount.BackColor = System.Drawing.Color.Transparent
        Me.lblDiscount.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblDiscount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblDiscount.Location = New System.Drawing.Point(18, 257)
        Me.lblDiscount.Name = "lblDiscount"
        Me.lblDiscount.TabIndex = 8
        Me.lblDiscount.Text = "Discount (one per sale)"
        '
        'cboDiscount
        '
        Me.cboDiscount.BorderRadius = 8
        Me.cboDiscount.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.cboDiscount.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cboDiscount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.cboDiscount.BackColor = System.Drawing.Color.Transparent
        Me.cboDiscount.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboDiscount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDiscount.ItemHeight = 30
        Me.cboDiscount.Location = New System.Drawing.Point(20, 282)
        Me.cboDiscount.Name = "cboDiscount"
        Me.cboDiscount.Size = New System.Drawing.Size(360, 36)
        Me.cboDiscount.TabIndex = 9
        '
        'lblReference
        '
        Me.lblReference.AutoSize = True
        Me.lblReference.BackColor = System.Drawing.Color.Transparent
        Me.lblReference.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblReference.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblReference.Location = New System.Drawing.Point(18, 319)
        Me.lblReference.Name = "lblReference"
        Me.lblReference.TabIndex = 10
        Me.lblReference.Text = "ID number"
        Me.lblReference.Visible = False
        '
        'txtReference
        '
        Me.txtReference.BorderRadius = 8
        Me.txtReference.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtReference.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtReference.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtReference.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtReference.Location = New System.Drawing.Point(20, 344)
        Me.txtReference.Name = "txtReference"
        Me.txtReference.Size = New System.Drawing.Size(360, 36)
        Me.txtReference.TabIndex = 11
        Me.txtReference.MaxLength = 50
        Me.txtReference.Visible = False
        '
        'lblSubtotal
        '
        Me.lblSubtotal.AutoSize = True
        Me.lblSubtotal.BackColor = System.Drawing.Color.Transparent
        Me.lblSubtotal.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblSubtotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblSubtotal.Location = New System.Drawing.Point(18, 385)
        Me.lblSubtotal.Name = "lblSubtotal"
        Me.lblSubtotal.TabIndex = 12
        Me.lblSubtotal.Text = "Subtotal"
        '
        'lblLess
        '
        Me.lblLess.AutoSize = True
        Me.lblLess.BackColor = System.Drawing.Color.Transparent
        Me.lblLess.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblLess.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblLess.Location = New System.Drawing.Point(18, 405)
        Me.lblLess.Name = "lblLess"
        Me.lblLess.TabIndex = 13
        Me.lblLess.Text = "Discount"
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.BackColor = System.Drawing.Color.Transparent
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI Semibold", 21!)
        Me.lblTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.lblTotal.Location = New System.Drawing.Point(14, 426)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.TabIndex = 14
        Me.lblTotal.Text = "Total"
        '
        'lblCash
        '
        Me.lblCash.AutoSize = True
        Me.lblCash.BackColor = System.Drawing.Color.Transparent
        Me.lblCash.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblCash.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblCash.Location = New System.Drawing.Point(18, 467)
        Me.lblCash.Name = "lblCash"
        Me.lblCash.TabIndex = 15
        Me.lblCash.Text = "Cash received"
        '
        'numCash
        '
        Me.numCash.BorderRadius = 8
        Me.numCash.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.numCash.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.numCash.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.numCash.BackColor = System.Drawing.Color.Transparent
        Me.numCash.DecimalPlaces = 2
        Me.numCash.ThousandsSeparator = True
        Me.numCash.UpDownButtonFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.numCash.UpDownButtonForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.numCash.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.numCash.Location = New System.Drawing.Point(20, 492)
        Me.numCash.Name = "numCash"
        Me.numCash.Size = New System.Drawing.Size(175, 36)
        Me.numCash.TabIndex = 16
        '
        'lblChange
        '
        Me.lblChange.AutoSize = True
        Me.lblChange.BackColor = System.Drawing.Color.Transparent
        Me.lblChange.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblChange.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblChange.Location = New System.Drawing.Point(204, 498)
        Me.lblChange.Name = "lblChange"
        Me.lblChange.TabIndex = 17
        Me.lblChange.Text = "Change"
        '
        'btnPay
        '
        Me.btnPay.BorderRadius = 8
        Me.btnPay.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnPay.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnPay.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPay.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnPay.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnPay.ForeColor = System.Drawing.Color.White
        Me.btnPay.Location = New System.Drawing.Point(20, 544)
        Me.btnPay.Image = Global.DentalClinic.My.Resources.Resources.icon_billing_white
        Me.btnPay.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_billing_gray
        Me.btnPay.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnPay.Name = "btnPay"
        Me.btnPay.Size = New System.Drawing.Size(360, 44)
        Me.btnPay.TabIndex = 18
        Me.btnPay.Text = "Pay and show receipt"
        '
        'lblHint
        '
        Me.lblHint.AutoSize = True
        Me.lblHint.BackColor = System.Drawing.Color.Transparent
        Me.lblHint.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblHint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblHint.Location = New System.Drawing.Point(442, 82)
        Me.lblHint.Name = "lblHint"
        Me.lblHint.TabIndex = 19
        Me.lblHint.Text = "Click an item to add it"
        '
        'lblQuantity
        '
        Me.lblQuantity.AutoSize = True
        Me.lblQuantity.BackColor = System.Drawing.Color.Transparent
        Me.lblQuantity.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblQuantity.Location = New System.Drawing.Point(838, 81)
        Me.lblQuantity.Name = "lblQuantity"
        Me.lblQuantity.TabIndex = 20
        Me.lblQuantity.Text = "Quantity"
        Me.lblQuantity.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'numQuantity
        '
        Me.numQuantity.BorderRadius = 8
        Me.numQuantity.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.numQuantity.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.numQuantity.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.numQuantity.BackColor = System.Drawing.Color.Transparent
        Me.numQuantity.DecimalPlaces = 2
        Me.numQuantity.ThousandsSeparator = True
        Me.numQuantity.UpDownButtonFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.numQuantity.UpDownButtonForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.numQuantity.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.numQuantity.Location = New System.Drawing.Point(906, 76)
        Me.numQuantity.Name = "numQuantity"
        Me.numQuantity.Size = New System.Drawing.Size(120, 36)
        Me.numQuantity.TabIndex = 21
        Me.numQuantity.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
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
        Me.dgvItems.Location = New System.Drawing.Point(444, 122)
        Me.dgvItems.Name = "dgvItems"
        Me.dgvItems.Size = New System.Drawing.Size(582, 614)
        Me.dgvItems.TabIndex = 22
        '
        'lblNew
        '
        Me.lblNew.BackColor = System.Drawing.Color.Transparent
        Me.lblNew.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblNew.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.lblNew.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblNew.Location = New System.Drawing.Point(824, 26)
        Me.lblNew.Name = "lblNew"
        Me.lblNew.Size = New System.Drawing.Size(78, 24)
        Me.lblNew.Text = "New sale"
        Me.lblNew.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblNew.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'tglPast
        '
        Me.tglPast.Animated = True
        Me.tglPast.Cursor = System.Windows.Forms.Cursors.Hand
        Me.tglPast.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.tglPast.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.tglPast.CheckedState.InnerBorderColor = System.Drawing.Color.White
        Me.tglPast.CheckedState.InnerColor = System.Drawing.Color.White
        Me.tglPast.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.tglPast.UncheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.tglPast.UncheckedState.InnerBorderColor = System.Drawing.Color.White
        Me.tglPast.UncheckedState.InnerColor = System.Drawing.Color.White
        Me.tglPast.Location = New System.Drawing.Point(910, 27)
        Me.tglPast.Name = "tglPast"
        Me.tglPast.Size = New System.Drawing.Size(44, 22)
        Me.tglPast.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'lblPast
        '
        Me.lblPast.BackColor = System.Drawing.Color.Transparent
        Me.lblPast.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblPast.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.lblPast.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblPast.Location = New System.Drawing.Point(960, 26)
        Me.lblPast.Name = "lblPast"
        Me.lblPast.Size = New System.Drawing.Size(76, 24)
        Me.lblPast.Text = "Past sales"
        Me.lblPast.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblPast.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'btnReceipt
        '
        Me.btnReceipt.BorderRadius = 8
        Me.btnReceipt.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnReceipt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnReceipt.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReceipt.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnReceipt.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnReceipt.ForeColor = System.Drawing.Color.White
        Me.btnReceipt.Location = New System.Drawing.Point(20, 544)
        Me.btnReceipt.Image = Global.DentalClinic.My.Resources.Resources.icon_print_white
        Me.btnReceipt.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_print_gray
        Me.btnReceipt.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnReceipt.Name = "btnReceipt"
        Me.btnReceipt.Size = New System.Drawing.Size(360, 44)
        Me.btnReceipt.Text = "Print receipt"
        Me.btnReceipt.Visible = False
        Me.pnlEntry.Controls.Add(Me.btnReceipt)
        '
        'CounterPage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Controls.Add(Me.lblPast)
        Me.Controls.Add(Me.tglPast)
        Me.Controls.Add(Me.lblNew)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.pnlEntry)
        Me.Controls.Add(Me.lblHint)
        Me.Controls.Add(Me.lblQuantity)
        Me.Controls.Add(Me.numQuantity)
        Me.Controls.Add(Me.dgvItems)
        Me.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Name = "CounterPage"
        Me.Size = New System.Drawing.Size(1050, 760)
        Me.pnlEntry.ResumeLayout(False)
        Me.pnlEntry.PerformLayout()
        CType(Me.dgvCart, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvItems, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents txtSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents pnlEntry As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblMode As System.Windows.Forms.Label
    Friend WithEvents dgvCart As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents btnRemove As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnClear As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblDiscount As System.Windows.Forms.Label
    Friend WithEvents cboDiscount As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblReference As System.Windows.Forms.Label
    Friend WithEvents txtReference As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblSubtotal As System.Windows.Forms.Label
    Friend WithEvents lblLess As System.Windows.Forms.Label
    Friend WithEvents lblTotal As System.Windows.Forms.Label
    Friend WithEvents lblCash As System.Windows.Forms.Label
    Friend WithEvents numCash As Guna.UI2.WinForms.Guna2NumericUpDown
    Friend WithEvents lblChange As System.Windows.Forms.Label
    Friend WithEvents btnPay As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblHint As System.Windows.Forms.Label
    Friend WithEvents lblQuantity As System.Windows.Forms.Label
    Friend WithEvents numQuantity As Guna.UI2.WinForms.Guna2NumericUpDown
    Friend WithEvents dgvItems As Guna.UI2.WinForms.Guna2DataGridView

    Friend WithEvents lblNew As System.Windows.Forms.Label

    Friend WithEvents tglPast As Guna.UI2.WinForms.Guna2ToggleSwitch

    Friend WithEvents lblPast As System.Windows.Forms.Label

    Friend WithEvents btnReceipt As Guna.UI2.WinForms.Guna2Button

End Class
