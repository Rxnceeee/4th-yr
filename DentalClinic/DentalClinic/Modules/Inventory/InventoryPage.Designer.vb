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
        Me.btnExpired = New Guna.UI2.WinForms.Guna2Button()
        Me.btnAdd = New Guna.UI2.WinForms.Guna2Button()
        Me.cardLow = New Guna.UI2.WinForms.Guna2Panel()
        Me.picLow = New System.Windows.Forms.PictureBox()
        Me.lblLow = New System.Windows.Forms.Label()
        Me.lblLowValue = New System.Windows.Forms.Label()
        Me.cardSoon = New Guna.UI2.WinForms.Guna2Panel()
        Me.picSoon = New System.Windows.Forms.PictureBox()
        Me.lblSoon = New System.Windows.Forms.Label()
        Me.lblSoonValue = New System.Windows.Forms.Label()
        Me.cardExpired = New Guna.UI2.WinForms.Guna2Panel()
        Me.picExpired = New System.Windows.Forms.PictureBox()
        Me.lblExpired = New System.Windows.Forms.Label()
        Me.lblExpiredValue = New System.Windows.Forms.Label()
        Me.lblFilter = New System.Windows.Forms.Label()
        Me.btnEdit = New Guna.UI2.WinForms.Guna2Button()
        Me.btnStock = New Guna.UI2.WinForms.Guna2Button()
        Me.btnDelete = New Guna.UI2.WinForms.Guna2Button()
        Me.dgvItems = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.cardLow.SuspendLayout()
        Me.cardSoon.SuspendLayout()
        Me.cardExpired.SuspendLayout()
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
        Me.txtSearch.Location = New System.Drawing.Point(466, 20)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(280, 36)
        Me.txtSearch.TabIndex = 1
        Me.txtSearch.PlaceholderText = "Search item, type or location"
        Me.txtSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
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
        Me.btnExpired.Location = New System.Drawing.Point(756, 20)
        Me.btnExpired.Image = Global.DentalClinic.My.Resources.Resources.icon_warning_azure
        Me.btnExpired.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_warning_gray
        Me.btnExpired.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnExpired.Name = "btnExpired"
        Me.btnExpired.Size = New System.Drawing.Size(130, 36)
        Me.btnExpired.TabIndex = 2
        Me.btnExpired.Text = "Expired items"
        Me.btnExpired.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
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
        Me.btnAdd.Location = New System.Drawing.Point(896, 20)
        Me.btnAdd.Image = Global.DentalClinic.My.Resources.Resources.icon_add_white
        Me.btnAdd.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_add_gray
        Me.btnAdd.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(130, 36)
        Me.btnAdd.TabIndex = 3
        Me.btnAdd.Text = "Add item"
        Me.btnAdd.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'cardLow
        '
        Me.cardLow.Controls.Add(Me.picLow)
        Me.cardLow.Controls.Add(Me.lblLow)
        Me.cardLow.Controls.Add(Me.lblLowValue)
        Me.cardLow.BackColor = System.Drawing.Color.Transparent
        Me.cardLow.BorderRadius = 12
        Me.cardLow.FillColor = System.Drawing.Color.White
        Me.cardLow.Location = New System.Drawing.Point(24, 70)
        Me.cardLow.Name = "cardLow"
        Me.cardLow.Size = New System.Drawing.Size(320, 84)
        Me.cardLow.TabIndex = 4
        Me.cardLow.Cursor = System.Windows.Forms.Cursors.Hand
        '
        'picLow
        '
        Me.picLow.BackColor = System.Drawing.Color.Transparent
        Me.picLow.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picLow.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picLow.TabStop = False
        Me.picLow.Location = New System.Drawing.Point(18, 20)
        Me.picLow.Name = "picLow"
        Me.picLow.Size = New System.Drawing.Size(44, 44)
        Me.picLow.TabIndex = 5
        Me.picLow.Image = Global.DentalClinic.My.Resources.Resources.icon_card_low
        '
        'lblLow
        '
        Me.lblLow.AutoSize = True
        Me.lblLow.BackColor = System.Drawing.Color.Transparent
        Me.lblLow.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblLow.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblLow.Location = New System.Drawing.Point(74, 11)
        Me.lblLow.Name = "lblLow"
        Me.lblLow.TabIndex = 6
        Me.lblLow.Text = "Low or out of stock"
        Me.lblLow.Cursor = System.Windows.Forms.Cursors.Hand
        '
        'lblLowValue
        '
        Me.lblLowValue.AutoSize = True
        Me.lblLowValue.BackColor = System.Drawing.Color.Transparent
        Me.lblLowValue.Font = New System.Drawing.Font("Segoe UI Semibold", 21!)
        Me.lblLowValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.lblLowValue.Location = New System.Drawing.Point(71, 34)
        Me.lblLowValue.Name = "lblLowValue"
        Me.lblLowValue.TabIndex = 7
        Me.lblLowValue.Text = "0"
        Me.lblLowValue.Cursor = System.Windows.Forms.Cursors.Hand
        '
        'cardSoon
        '
        Me.cardSoon.Controls.Add(Me.picSoon)
        Me.cardSoon.Controls.Add(Me.lblSoon)
        Me.cardSoon.Controls.Add(Me.lblSoonValue)
        Me.cardSoon.BackColor = System.Drawing.Color.Transparent
        Me.cardSoon.BorderRadius = 12
        Me.cardSoon.FillColor = System.Drawing.Color.White
        Me.cardSoon.Location = New System.Drawing.Point(365, 70)
        Me.cardSoon.Name = "cardSoon"
        Me.cardSoon.Size = New System.Drawing.Size(320, 84)
        Me.cardSoon.TabIndex = 8
        Me.cardSoon.Cursor = System.Windows.Forms.Cursors.Hand
        '
        'picSoon
        '
        Me.picSoon.BackColor = System.Drawing.Color.Transparent
        Me.picSoon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picSoon.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picSoon.TabStop = False
        Me.picSoon.Location = New System.Drawing.Point(18, 20)
        Me.picSoon.Name = "picSoon"
        Me.picSoon.Size = New System.Drawing.Size(44, 44)
        Me.picSoon.TabIndex = 9
        Me.picSoon.Image = Global.DentalClinic.My.Resources.Resources.icon_card_soon
        '
        'lblSoon
        '
        Me.lblSoon.AutoSize = True
        Me.lblSoon.BackColor = System.Drawing.Color.Transparent
        Me.lblSoon.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblSoon.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblSoon.Location = New System.Drawing.Point(74, 11)
        Me.lblSoon.Name = "lblSoon"
        Me.lblSoon.TabIndex = 10
        Me.lblSoon.Text = "Expires in 30 days"
        Me.lblSoon.Cursor = System.Windows.Forms.Cursors.Hand
        '
        'lblSoonValue
        '
        Me.lblSoonValue.AutoSize = True
        Me.lblSoonValue.BackColor = System.Drawing.Color.Transparent
        Me.lblSoonValue.Font = New System.Drawing.Font("Segoe UI Semibold", 21!)
        Me.lblSoonValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.lblSoonValue.Location = New System.Drawing.Point(71, 34)
        Me.lblSoonValue.Name = "lblSoonValue"
        Me.lblSoonValue.TabIndex = 11
        Me.lblSoonValue.Text = "0"
        Me.lblSoonValue.Cursor = System.Windows.Forms.Cursors.Hand
        '
        'cardExpired
        '
        Me.cardExpired.Controls.Add(Me.picExpired)
        Me.cardExpired.Controls.Add(Me.lblExpired)
        Me.cardExpired.Controls.Add(Me.lblExpiredValue)
        Me.cardExpired.BackColor = System.Drawing.Color.Transparent
        Me.cardExpired.BorderRadius = 12
        Me.cardExpired.FillColor = System.Drawing.Color.White
        Me.cardExpired.Location = New System.Drawing.Point(706, 70)
        Me.cardExpired.Name = "cardExpired"
        Me.cardExpired.Size = New System.Drawing.Size(320, 84)
        Me.cardExpired.TabIndex = 12
        Me.cardExpired.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cardExpired.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'picExpired
        '
        Me.picExpired.BackColor = System.Drawing.Color.Transparent
        Me.picExpired.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picExpired.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picExpired.TabStop = False
        Me.picExpired.Location = New System.Drawing.Point(18, 20)
        Me.picExpired.Name = "picExpired"
        Me.picExpired.Size = New System.Drawing.Size(44, 44)
        Me.picExpired.TabIndex = 13
        Me.picExpired.Image = Global.DentalClinic.My.Resources.Resources.icon_card_expired
        '
        'lblExpired
        '
        Me.lblExpired.AutoSize = True
        Me.lblExpired.BackColor = System.Drawing.Color.Transparent
        Me.lblExpired.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblExpired.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblExpired.Location = New System.Drawing.Point(74, 11)
        Me.lblExpired.Name = "lblExpired"
        Me.lblExpired.TabIndex = 14
        Me.lblExpired.Text = "Has expired stock"
        Me.lblExpired.Cursor = System.Windows.Forms.Cursors.Hand
        '
        'lblExpiredValue
        '
        Me.lblExpiredValue.AutoSize = True
        Me.lblExpiredValue.BackColor = System.Drawing.Color.Transparent
        Me.lblExpiredValue.Font = New System.Drawing.Font("Segoe UI Semibold", 21!)
        Me.lblExpiredValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.lblExpiredValue.Location = New System.Drawing.Point(71, 34)
        Me.lblExpiredValue.Name = "lblExpiredValue"
        Me.lblExpiredValue.TabIndex = 15
        Me.lblExpiredValue.Text = "0"
        Me.lblExpiredValue.Cursor = System.Windows.Forms.Cursors.Hand
        '
        'lblFilter
        '
        Me.lblFilter.AutoSize = True
        Me.lblFilter.BackColor = System.Drawing.Color.Transparent
        Me.lblFilter.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblFilter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblFilter.Location = New System.Drawing.Point(22, 177)
        Me.lblFilter.Name = "lblFilter"
        Me.lblFilter.TabIndex = 16
        Me.lblFilter.Text = "All items"
        '
        'btnEdit
        '
        Me.btnEdit.BorderRadius = 8
        Me.btnEdit.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnEdit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnEdit.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnEdit.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnEdit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnEdit.Location = New System.Drawing.Point(556, 168)
        Me.btnEdit.Image = Global.DentalClinic.My.Resources.Resources.icon_edit_azure
        Me.btnEdit.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_edit_gray
        Me.btnEdit.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(140, 36)
        Me.btnEdit.TabIndex = 17
        Me.btnEdit.Text = "Edit item"
        Me.btnEdit.Enabled = False
        Me.btnEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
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
        Me.btnStock.Location = New System.Drawing.Point(704, 168)
        Me.btnStock.Image = Global.DentalClinic.My.Resources.Resources.icon_swap_white
        Me.btnStock.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_swap_gray
        Me.btnStock.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnStock.Name = "btnStock"
        Me.btnStock.Size = New System.Drawing.Size(186, 36)
        Me.btnStock.TabIndex = 18
        Me.btnStock.Text = "Stock in / stock out"
        Me.btnStock.Enabled = False
        Me.btnStock.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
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
        Me.btnDelete.Location = New System.Drawing.Point(898, 168)
        Me.btnDelete.Image = Global.DentalClinic.My.Resources.Resources.icon_delete_white
        Me.btnDelete.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_delete_gray
        Me.btnDelete.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(128, 36)
        Me.btnDelete.TabIndex = 19
        Me.btnDelete.Text = "Delete item"
        Me.btnDelete.Enabled = False
        Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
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
        Me.dgvItems.Location = New System.Drawing.Point(24, 216)
        Me.dgvItems.Name = "dgvItems"
        Me.dgvItems.Size = New System.Drawing.Size(1002, 520)
        Me.dgvItems.TabIndex = 20
        Me.dgvItems.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        '
        'InventoryPage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.btnExpired)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.cardLow)
        Me.Controls.Add(Me.cardSoon)
        Me.Controls.Add(Me.cardExpired)
        Me.Controls.Add(Me.lblFilter)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.btnStock)
        Me.Controls.Add(Me.btnDelete)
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
        CType(Me.dgvItems, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents txtSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnExpired As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnAdd As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents cardLow As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents picLow As System.Windows.Forms.PictureBox
    Friend WithEvents lblLow As System.Windows.Forms.Label
    Friend WithEvents lblLowValue As System.Windows.Forms.Label
    Friend WithEvents cardSoon As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents picSoon As System.Windows.Forms.PictureBox
    Friend WithEvents lblSoon As System.Windows.Forms.Label
    Friend WithEvents lblSoonValue As System.Windows.Forms.Label
    Friend WithEvents cardExpired As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents picExpired As System.Windows.Forms.PictureBox
    Friend WithEvents lblExpired As System.Windows.Forms.Label
    Friend WithEvents lblExpiredValue As System.Windows.Forms.Label
    Friend WithEvents lblFilter As System.Windows.Forms.Label
    Friend WithEvents btnEdit As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnStock As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnDelete As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgvItems As Guna.UI2.WinForms.Guna2DataGridView

End Class
