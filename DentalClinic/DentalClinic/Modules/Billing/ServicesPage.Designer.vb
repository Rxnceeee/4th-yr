<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ServicesPage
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
        Me.lblKind = New System.Windows.Forms.Label()
        Me.cboKind = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.lblPrice = New System.Windows.Forms.Label()
        Me.numPrice = New Guna.UI2.WinForms.Guna2NumericUpDown()
        Me.btnSave = New Guna.UI2.WinForms.Guna2Button()
        Me.btnClear = New Guna.UI2.WinForms.Guna2Button()
        Me.dgvServices = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.pnlEntry.SuspendLayout()
        CType(Me.dgvServices, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.lblTitle.Text = "Services and prices"
        '
        'pnlEntry
        '
        Me.pnlEntry.Controls.Add(Me.lblMode)
        Me.pnlEntry.Controls.Add(Me.lblName)
        Me.pnlEntry.Controls.Add(Me.txtName)
        Me.pnlEntry.Controls.Add(Me.lblKind)
        Me.pnlEntry.Controls.Add(Me.cboKind)
        Me.pnlEntry.Controls.Add(Me.lblPrice)
        Me.pnlEntry.Controls.Add(Me.numPrice)
        Me.pnlEntry.Controls.Add(Me.btnSave)
        Me.pnlEntry.Controls.Add(Me.btnClear)
        Me.pnlEntry.BackColor = System.Drawing.Color.Transparent
        Me.pnlEntry.BorderRadius = 12
        Me.pnlEntry.FillColor = System.Drawing.Color.White
        Me.pnlEntry.Location = New System.Drawing.Point(24, 74)
        Me.pnlEntry.Name = "pnlEntry"
        Me.pnlEntry.Size = New System.Drawing.Size(294, 662)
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
        Me.lblMode.Text = "Add a service"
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
        Me.lblName.Text = "Service"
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
        Me.txtName.Size = New System.Drawing.Size(254, 36)
        Me.txtName.TabIndex = 4
        Me.txtName.MaxLength = 50
        '
        'lblKind
        '
        Me.lblKind.AutoSize = True
        Me.lblKind.BackColor = System.Drawing.Color.Transparent
        Me.lblKind.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblKind.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblKind.Location = New System.Drawing.Point(18, 113)
        Me.lblKind.Name = "lblKind"
        Me.lblKind.TabIndex = 5
        Me.lblKind.Text = "Type"
        '
        'cboKind
        '
        Me.cboKind.BorderRadius = 8
        Me.cboKind.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.cboKind.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cboKind.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.cboKind.BackColor = System.Drawing.Color.Transparent
        Me.cboKind.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboKind.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboKind.ItemHeight = 30
        Me.cboKind.Location = New System.Drawing.Point(20, 136)
        Me.cboKind.Name = "cboKind"
        Me.cboKind.Size = New System.Drawing.Size(254, 36)
        Me.cboKind.TabIndex = 6
        Me.cboKind.Items.AddRange(New Object() {"Consultation", "Treatment"})
        '
        'lblPrice
        '
        Me.lblPrice.AutoSize = True
        Me.lblPrice.BackColor = System.Drawing.Color.Transparent
        Me.lblPrice.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblPrice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblPrice.Location = New System.Drawing.Point(18, 177)
        Me.lblPrice.Name = "lblPrice"
        Me.lblPrice.TabIndex = 7
        Me.lblPrice.Text = "Price in pesos"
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
        Me.numPrice.Location = New System.Drawing.Point(20, 200)
        Me.numPrice.Name = "numPrice"
        Me.numPrice.Size = New System.Drawing.Size(254, 36)
        Me.numPrice.TabIndex = 8
        Me.numPrice.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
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
        Me.btnSave.Location = New System.Drawing.Point(20, 260)
        Me.btnSave.Image = Global.DentalClinic.My.Resources.Resources.icon_save_white
        Me.btnSave.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_save_gray
        Me.btnSave.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(254, 40)
        Me.btnSave.TabIndex = 9
        Me.btnSave.Text = "Add service"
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
        Me.btnClear.Location = New System.Drawing.Point(20, 310)
        Me.btnClear.Image = Global.DentalClinic.My.Resources.Resources.icon_clear_azure
        Me.btnClear.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_clear_gray
        Me.btnClear.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(254, 38)
        Me.btnClear.TabIndex = 10
        Me.btnClear.Text = "Clear"
        '
        'dgvServices
        '
        Me.dgvServices.AllowUserToAddRows = False
        Me.dgvServices.AllowUserToDeleteRows = False
        Me.dgvServices.AllowUserToResizeRows = False
        Me.dgvServices.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvServices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvServices.BackgroundColor = System.Drawing.Color.White
        Me.dgvServices.ColumnHeadersHeight = 40
        Me.dgvServices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvServices.MultiSelect = False
        Me.dgvServices.ReadOnly = True
        Me.dgvServices.RowHeadersVisible = False
        Me.dgvServices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvServices.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvServices.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvServices.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvServices.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.dgvServices.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.dgvServices.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.dgvServices.ThemeStyle.HeaderStyle.Height = 40
        Me.dgvServices.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvServices.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgvServices.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvServices.ThemeStyle.RowsStyle.Height = 38
        Me.dgvServices.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(186, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.dgvServices.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvServices.Location = New System.Drawing.Point(338, 74)
        Me.dgvServices.Name = "dgvServices"
        Me.dgvServices.Size = New System.Drawing.Size(688, 662)
        Me.dgvServices.TabIndex = 11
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
        Me.txtSearch.PlaceholderText = "Search services"
        Me.txtSearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'ServicesPage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.pnlEntry)
        Me.Controls.Add(Me.dgvServices)
        Me.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Name = "ServicesPage"
        Me.Size = New System.Drawing.Size(1050, 760)
        Me.pnlEntry.ResumeLayout(False)
        Me.pnlEntry.PerformLayout()
        CType(Me.dgvServices, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents pnlEntry As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblMode As System.Windows.Forms.Label
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents txtName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblKind As System.Windows.Forms.Label
    Friend WithEvents cboKind As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblPrice As System.Windows.Forms.Label
    Friend WithEvents numPrice As Guna.UI2.WinForms.Guna2NumericUpDown
    Friend WithEvents btnSave As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnClear As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgvServices As Guna.UI2.WinForms.Guna2DataGridView

    Friend WithEvents txtSearch As Guna.UI2.WinForms.Guna2TextBox

End Class
