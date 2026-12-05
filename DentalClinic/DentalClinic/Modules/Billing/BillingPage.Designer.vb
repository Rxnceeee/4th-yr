<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BillingPage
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
        Me.lblPaid = New System.Windows.Forms.Label()
        Me.tglPaid = New Guna.UI2.WinForms.Guna2ToggleSwitch()
        Me.lblUnpaid = New System.Windows.Forms.Label()
        Me.txtSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblVat = New System.Windows.Forms.Label()
        Me.pnlEntry = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblMode = New System.Windows.Forms.Label()
        Me.dgvItems = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.cboService = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnAddItem = New Guna.UI2.WinForms.Guna2Button()
        Me.lblDiscount = New System.Windows.Forms.Label()
        Me.cboDiscount = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.lblReference = New System.Windows.Forms.Label()
        Me.txtReference = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblSubtotal = New System.Windows.Forms.Label()
        Me.lblLess = New System.Windows.Forms.Label()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.btnPay = New Guna.UI2.WinForms.Guna2Button()
        Me.btnReceipt = New Guna.UI2.WinForms.Guna2Button()
        Me.dgvBills = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.pnlEntry.SuspendLayout()
        CType(Me.dgvItems, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvBills, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.lblTitle.Text = "Billing"
        '
        'lblVat
        '
        Me.lblVat.AutoSize = True
        Me.lblVat.BackColor = System.Drawing.Color.Transparent
        Me.lblVat.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblVat.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblVat.Location = New System.Drawing.Point(150, 17)
        Me.lblVat.Name = "lblVat"
        Me.lblVat.TabIndex = 1
        '
        'pnlEntry
        '
        Me.pnlEntry.Controls.Add(Me.lblMode)
        Me.pnlEntry.Controls.Add(Me.dgvItems)
        Me.pnlEntry.Controls.Add(Me.cboService)
        Me.pnlEntry.Controls.Add(Me.btnAddItem)
        Me.pnlEntry.Controls.Add(Me.lblDiscount)
        Me.pnlEntry.Controls.Add(Me.cboDiscount)
        Me.pnlEntry.Controls.Add(Me.lblReference)
        Me.pnlEntry.Controls.Add(Me.txtReference)
        Me.pnlEntry.Controls.Add(Me.lblSubtotal)
        Me.pnlEntry.Controls.Add(Me.lblLess)
        Me.pnlEntry.Controls.Add(Me.lblTotal)
        Me.pnlEntry.Controls.Add(Me.btnPay)
        Me.pnlEntry.Controls.Add(Me.btnReceipt)
        Me.pnlEntry.BackColor = System.Drawing.Color.Transparent
        Me.pnlEntry.BorderRadius = 12
        Me.pnlEntry.FillColor = System.Drawing.Color.White
        Me.pnlEntry.Location = New System.Drawing.Point(24, 74)
        Me.pnlEntry.Name = "pnlEntry"
        Me.pnlEntry.Size = New System.Drawing.Size(380, 662)
        Me.pnlEntry.TabIndex = 3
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
        Me.lblMode.TabIndex = 4
        Me.lblMode.Text = "Click a patient to bill"
        Me.lblMode.UseMnemonic = False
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
        Me.dgvItems.Location = New System.Drawing.Point(20, 50)
        Me.dgvItems.Name = "dgvItems"
        Me.dgvItems.Size = New System.Drawing.Size(340, 214)
        Me.dgvItems.TabIndex = 5
        Me.dgvItems.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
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
        Me.cboService.Location = New System.Drawing.Point(20, 276)
        Me.cboService.Name = "cboService"
        Me.cboService.Size = New System.Drawing.Size(252, 36)
        Me.cboService.TabIndex = 6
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
        Me.btnAddItem.Location = New System.Drawing.Point(280, 276)
        Me.btnAddItem.Image = Global.DentalClinic.My.Resources.Resources.icon_add_azure
        Me.btnAddItem.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_add_gray
        Me.btnAddItem.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnAddItem.Name = "btnAddItem"
        Me.btnAddItem.Size = New System.Drawing.Size(80, 36)
        Me.btnAddItem.TabIndex = 7
        Me.btnAddItem.Text = "Add"
        '
        'lblDiscount
        '
        Me.lblDiscount.AutoSize = True
        Me.lblDiscount.BackColor = System.Drawing.Color.Transparent
        Me.lblDiscount.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblDiscount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblDiscount.Location = New System.Drawing.Point(18, 321)
        Me.lblDiscount.Name = "lblDiscount"
        Me.lblDiscount.TabIndex = 8
        Me.lblDiscount.Text = "Discount (one per bill)"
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
        Me.cboDiscount.Location = New System.Drawing.Point(20, 344)
        Me.cboDiscount.Name = "cboDiscount"
        Me.cboDiscount.Size = New System.Drawing.Size(340, 36)
        Me.cboDiscount.TabIndex = 9
        '
        'lblReference
        '
        Me.lblReference.AutoSize = True
        Me.lblReference.BackColor = System.Drawing.Color.Transparent
        Me.lblReference.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblReference.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblReference.Location = New System.Drawing.Point(18, 385)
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
        Me.txtReference.Location = New System.Drawing.Point(20, 408)
        Me.txtReference.Name = "txtReference"
        Me.txtReference.Size = New System.Drawing.Size(340, 36)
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
        Me.lblSubtotal.Location = New System.Drawing.Point(18, 453)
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
        Me.lblLess.Location = New System.Drawing.Point(18, 473)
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
        Me.lblTotal.Location = New System.Drawing.Point(14, 496)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.TabIndex = 14
        Me.lblTotal.Text = "Total"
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
        Me.btnReceipt.Location = New System.Drawing.Point(20, 542)
        Me.btnReceipt.Image = Global.DentalClinic.My.Resources.Resources.icon_print_white
        Me.btnReceipt.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_print_gray
        Me.btnReceipt.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnReceipt.Name = "btnReceipt"
        Me.btnReceipt.Size = New System.Drawing.Size(340, 42)
        Me.btnReceipt.Text = "Print receipt"
        Me.btnReceipt.Visible = False
        Me.btnReceipt.TabIndex = 16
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
        Me.btnPay.Location = New System.Drawing.Point(20, 542)
        Me.btnPay.Image = Global.DentalClinic.My.Resources.Resources.icon_check_white
        Me.btnPay.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_check_gray
        Me.btnPay.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnPay.Name = "btnPay"
        Me.btnPay.Size = New System.Drawing.Size(340, 42)
        Me.btnPay.TabIndex = 15
        Me.btnPay.Text = "Receive payment"
        '
        'dgvBills
        '
        Me.dgvBills.AllowUserToAddRows = False
        Me.dgvBills.AllowUserToDeleteRows = False
        Me.dgvBills.AllowUserToResizeRows = False
        Me.dgvBills.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvBills.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvBills.BackgroundColor = System.Drawing.Color.White
        Me.dgvBills.ColumnHeadersHeight = 40
        Me.dgvBills.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvBills.MultiSelect = False
        Me.dgvBills.ReadOnly = True
        Me.dgvBills.RowHeadersVisible = False
        Me.dgvBills.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvBills.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvBills.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvBills.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvBills.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.dgvBills.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.dgvBills.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.dgvBills.ThemeStyle.HeaderStyle.Height = 40
        Me.dgvBills.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvBills.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgvBills.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvBills.ThemeStyle.RowsStyle.Height = 38
        Me.dgvBills.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(186, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.dgvBills.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvBills.Location = New System.Drawing.Point(424, 74)
        Me.dgvBills.Name = "dgvBills"
        Me.dgvBills.Size = New System.Drawing.Size(602, 662)
        Me.dgvBills.TabIndex = 16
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
        Me.txtSearch.PlaceholderText = "Search bills"
        Me.txtSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'lblUnpaid
        '
        Me.lblUnpaid.BackColor = System.Drawing.Color.Transparent
        Me.lblUnpaid.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblUnpaid.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.lblUnpaid.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblUnpaid.Location = New System.Drawing.Point(824, 26)
        Me.lblUnpaid.Name = "lblUnpaid"
        Me.lblUnpaid.Size = New System.Drawing.Size(78, 24)
        Me.lblUnpaid.Text = "For billing"
        Me.lblUnpaid.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblUnpaid.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'tglPaid
        '
        Me.tglPaid.Animated = True
        Me.tglPaid.Cursor = System.Windows.Forms.Cursors.Hand
        Me.tglPaid.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.tglPaid.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.tglPaid.CheckedState.InnerBorderColor = System.Drawing.Color.White
        Me.tglPaid.CheckedState.InnerColor = System.Drawing.Color.White
        Me.tglPaid.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.tglPaid.UncheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.tglPaid.UncheckedState.InnerBorderColor = System.Drawing.Color.White
        Me.tglPaid.UncheckedState.InnerColor = System.Drawing.Color.White
        Me.tglPaid.Location = New System.Drawing.Point(910, 27)
        Me.tglPaid.Name = "tglPaid"
        Me.tglPaid.Size = New System.Drawing.Size(44, 22)
        Me.tglPaid.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'lblPaid
        '
        Me.lblPaid.BackColor = System.Drawing.Color.Transparent
        Me.lblPaid.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblPaid.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.lblPaid.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblPaid.Location = New System.Drawing.Point(960, 26)
        Me.lblPaid.Name = "lblPaid"
        Me.lblPaid.Size = New System.Drawing.Size(76, 24)
        Me.lblPaid.Text = "Paid bills"
        Me.lblPaid.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblPaid.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'BillingPage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Controls.Add(Me.lblPaid)
        Me.Controls.Add(Me.tglPaid)
        Me.Controls.Add(Me.lblUnpaid)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblVat)
        Me.Controls.Add(Me.pnlEntry)
        Me.Controls.Add(Me.dgvBills)
        Me.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Name = "BillingPage"
        Me.Size = New System.Drawing.Size(1050, 760)
        Me.pnlEntry.ResumeLayout(False)
        Me.pnlEntry.PerformLayout()
        CType(Me.dgvItems, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvBills, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblVat As System.Windows.Forms.Label
    Friend WithEvents pnlEntry As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblMode As System.Windows.Forms.Label
    Friend WithEvents dgvItems As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents cboService As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnAddItem As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblDiscount As System.Windows.Forms.Label
    Friend WithEvents cboDiscount As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblReference As System.Windows.Forms.Label
    Friend WithEvents txtReference As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblSubtotal As System.Windows.Forms.Label
    Friend WithEvents lblLess As System.Windows.Forms.Label
    Friend WithEvents lblTotal As System.Windows.Forms.Label
    Friend WithEvents btnPay As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnReceipt As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgvBills As Guna.UI2.WinForms.Guna2DataGridView

    Friend WithEvents txtSearch As Guna.UI2.WinForms.Guna2TextBox

    Friend WithEvents lblUnpaid As System.Windows.Forms.Label

    Friend WithEvents tglPaid As Guna.UI2.WinForms.Guna2ToggleSwitch

    Friend WithEvents lblPaid As System.Windows.Forms.Label

End Class
