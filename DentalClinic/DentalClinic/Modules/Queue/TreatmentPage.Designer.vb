<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TreatmentPage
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
        Me.btnReady = New Guna.UI2.WinForms.Guna2Button()
        Me.pnlEntry = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblName = New System.Windows.Forms.Label()
        Me.lblInfo = New System.Windows.Forms.Label()
        Me.lblService = New System.Windows.Forms.Label()
        Me.cboService = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnAddItem = New Guna.UI2.WinForms.Guna2Button()
        Me.btnHistory = New Guna.UI2.WinForms.Guna2Button()
        Me.btnNotHere = New Guna.UI2.WinForms.Guna2Button()
        Me.btnDone = New Guna.UI2.WinForms.Guna2Button()
        Me.lblItems = New System.Windows.Forms.Label()
        Me.dgvItems = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.lblPatients = New System.Windows.Forms.Label()
        Me.dgvPatients = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.pnlEntry.SuspendLayout()
        CType(Me.dgvItems, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvPatients, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.lblTitle.Text = "My patient"
        '
        'btnReady
        '
        Me.btnReady.BorderRadius = 8
        Me.btnReady.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnReady.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnReady.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReady.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnReady.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnReady.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnReady.Location = New System.Drawing.Point(826, 20)
        Me.btnReady.Image = Global.DentalClinic.My.Resources.Resources.icon_contact_azure
        Me.btnReady.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_contact_gray
        Me.btnReady.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnReady.Name = "btnReady"
        Me.btnReady.Size = New System.Drawing.Size(200, 38)
        Me.btnReady.TabIndex = 1
        Me.btnReady.Text = "Start taking patients"
        Me.btnReady.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'pnlEntry
        '
        Me.pnlEntry.Controls.Add(Me.lblName)
        Me.pnlEntry.Controls.Add(Me.lblInfo)
        Me.pnlEntry.Controls.Add(Me.lblService)
        Me.pnlEntry.Controls.Add(Me.cboService)
        Me.pnlEntry.Controls.Add(Me.btnAddItem)
        Me.pnlEntry.Controls.Add(Me.btnHistory)
        Me.pnlEntry.Controls.Add(Me.btnNotHere)
        Me.pnlEntry.Controls.Add(Me.btnDone)
        Me.pnlEntry.BackColor = System.Drawing.Color.Transparent
        Me.pnlEntry.BorderRadius = 12
        Me.pnlEntry.FillColor = System.Drawing.Color.White
        Me.pnlEntry.Location = New System.Drawing.Point(24, 74)
        Me.pnlEntry.Name = "pnlEntry"
        Me.pnlEntry.Size = New System.Drawing.Size(380, 662)
        Me.pnlEntry.TabIndex = 2
        Me.pnlEntry.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.BackColor = System.Drawing.Color.Transparent
        Me.lblName.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblName.Location = New System.Drawing.Point(17, 16)
        Me.lblName.Name = "lblName"
        Me.lblName.TabIndex = 3
        Me.lblName.Text = "No patient right now"
        Me.lblName.Font = New System.Drawing.Font("Segoe UI Semibold", 17!)
        Me.lblName.MaximumSize = New System.Drawing.Size(344, 0)
        Me.lblName.UseMnemonic = False
        '
        'lblInfo
        '
        Me.lblInfo.AutoSize = True
        Me.lblInfo.BackColor = System.Drawing.Color.Transparent
        Me.lblInfo.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblInfo.Location = New System.Drawing.Point(18, 49)
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.TabIndex = 4
        Me.lblInfo.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblInfo.MaximumSize = New System.Drawing.Size(344, 0)
        Me.lblInfo.UseMnemonic = False
        '
        'lblService
        '
        Me.lblService.AutoSize = True
        Me.lblService.BackColor = System.Drawing.Color.Transparent
        Me.lblService.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblService.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblService.Location = New System.Drawing.Point(18, 437)
        Me.lblService.Name = "lblService"
        Me.lblService.TabIndex = 5
        Me.lblService.Text = "Add a service"
        Me.lblService.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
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
        Me.cboService.Location = New System.Drawing.Point(20, 460)
        Me.cboService.Name = "cboService"
        Me.cboService.Size = New System.Drawing.Size(252, 36)
        Me.cboService.TabIndex = 6
        Me.cboService.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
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
        Me.btnAddItem.Location = New System.Drawing.Point(280, 460)
        Me.btnAddItem.Image = Global.DentalClinic.My.Resources.Resources.icon_add_azure
        Me.btnAddItem.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_add_gray
        Me.btnAddItem.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnAddItem.Name = "btnAddItem"
        Me.btnAddItem.Size = New System.Drawing.Size(80, 36)
        Me.btnAddItem.TabIndex = 7
        Me.btnAddItem.Text = "Add"
        Me.btnAddItem.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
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
        Me.btnHistory.Location = New System.Drawing.Point(20, 542)
        Me.btnHistory.Image = Global.DentalClinic.My.Resources.Resources.icon_history_azure
        Me.btnHistory.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_history_gray
        Me.btnHistory.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnHistory.Name = "btnHistory"
        Me.btnHistory.Size = New System.Drawing.Size(165, 40)
        Me.btnHistory.TabIndex = 8
        Me.btnHistory.Text = "History and files"
        Me.btnHistory.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        '
        'btnNotHere
        '
        Me.btnNotHere.BorderRadius = 8
        Me.btnNotHere.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnNotHere.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnNotHere.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNotHere.FillColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnNotHere.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnNotHere.ForeColor = System.Drawing.Color.White
        Me.btnNotHere.Location = New System.Drawing.Point(195, 542)
        Me.btnNotHere.Image = Global.DentalClinic.My.Resources.Resources.icon_cancel_white
        Me.btnNotHere.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_cancel_gray
        Me.btnNotHere.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnNotHere.Name = "btnNotHere"
        Me.btnNotHere.Size = New System.Drawing.Size(165, 40)
        Me.btnNotHere.TabIndex = 9
        Me.btnNotHere.Text = "Patient not here"
        Me.btnNotHere.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        '
        'btnDone
        '
        Me.btnDone.BorderRadius = 8
        Me.btnDone.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnDone.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnDone.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDone.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnDone.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnDone.ForeColor = System.Drawing.Color.White
        Me.btnDone.Location = New System.Drawing.Point(20, 596)
        Me.btnDone.Image = Global.DentalClinic.My.Resources.Resources.icon_check_white
        Me.btnDone.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_check_gray
        Me.btnDone.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnDone.Name = "btnDone"
        Me.btnDone.Size = New System.Drawing.Size(340, 46)
        Me.btnDone.TabIndex = 10
        Me.btnDone.Text = "Treatment done"
        Me.btnDone.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        '
        'lblItems
        '
        Me.lblItems.AutoSize = True
        Me.lblItems.BackColor = System.Drawing.Color.Transparent
        Me.lblItems.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblItems.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblItems.Location = New System.Drawing.Point(422, 74)
        Me.lblItems.Name = "lblItems"
        Me.lblItems.TabIndex = 11
        Me.lblItems.Text = "Included in this treatment"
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
        Me.dgvItems.Location = New System.Drawing.Point(424, 104)
        Me.dgvItems.Name = "dgvItems"
        Me.dgvItems.Size = New System.Drawing.Size(602, 350)
        Me.dgvItems.TabIndex = 12
        '
        'lblPatients
        '
        Me.lblPatients.AutoSize = True
        Me.lblPatients.BackColor = System.Drawing.Color.Transparent
        Me.lblPatients.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblPatients.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblPatients.Location = New System.Drawing.Point(422, 478)
        Me.lblPatients.Name = "lblPatients"
        Me.lblPatients.TabIndex = 13
        Me.lblPatients.Text = "In treatment now"
        Me.lblPatients.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        '
        'dgvPatients
        '
        Me.dgvPatients.AllowUserToAddRows = False
        Me.dgvPatients.AllowUserToDeleteRows = False
        Me.dgvPatients.AllowUserToResizeRows = False
        Me.dgvPatients.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvPatients.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPatients.BackgroundColor = System.Drawing.Color.White
        Me.dgvPatients.ColumnHeadersHeight = 40
        Me.dgvPatients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvPatients.MultiSelect = False
        Me.dgvPatients.ReadOnly = True
        Me.dgvPatients.RowHeadersVisible = False
        Me.dgvPatients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPatients.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvPatients.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvPatients.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvPatients.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.dgvPatients.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.dgvPatients.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.dgvPatients.ThemeStyle.HeaderStyle.Height = 40
        Me.dgvPatients.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvPatients.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgvPatients.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvPatients.ThemeStyle.RowsStyle.Height = 38
        Me.dgvPatients.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(186, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.dgvPatients.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvPatients.Location = New System.Drawing.Point(424, 508)
        Me.dgvPatients.Name = "dgvPatients"
        Me.dgvPatients.Size = New System.Drawing.Size(602, 228)
        Me.dgvPatients.TabIndex = 14
        Me.dgvPatients.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'TreatmentPage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.btnReady)
        Me.Controls.Add(Me.pnlEntry)
        Me.Controls.Add(Me.lblItems)
        Me.Controls.Add(Me.dgvItems)
        Me.Controls.Add(Me.lblPatients)
        Me.Controls.Add(Me.dgvPatients)
        Me.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Name = "TreatmentPage"
        Me.Size = New System.Drawing.Size(1050, 760)
        Me.pnlEntry.ResumeLayout(False)
        Me.pnlEntry.PerformLayout()
        CType(Me.dgvItems, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvPatients, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents btnReady As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents pnlEntry As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents lblInfo As System.Windows.Forms.Label
    Friend WithEvents lblService As System.Windows.Forms.Label
    Friend WithEvents cboService As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnAddItem As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnHistory As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnNotHere As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnDone As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblItems As System.Windows.Forms.Label
    Friend WithEvents dgvItems As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents lblPatients As System.Windows.Forms.Label
    Friend WithEvents dgvPatients As Guna.UI2.WinForms.Guna2DataGridView

End Class
