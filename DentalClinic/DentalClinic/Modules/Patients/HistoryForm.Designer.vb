<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HistoryForm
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
        Me.lblInfo = New System.Windows.Forms.Label()
        Me.pnlEntry = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblMode = New System.Windows.Forms.Label()
        Me.lblService = New System.Windows.Forms.Label()
        Me.cboService = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.lblDate = New System.Windows.Forms.Label()
        Me.dtpDate = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.lblNotes = New System.Windows.Forms.Label()
        Me.txtNotes = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnSave = New Guna.UI2.WinForms.Guna2Button()
        Me.lblHistory = New System.Windows.Forms.Label()
        Me.btnDeleteRecord = New Guna.UI2.WinForms.Guna2Button()
        Me.dgvHistory = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.lblFiles = New System.Windows.Forms.Label()
        Me.btnAddFile = New Guna.UI2.WinForms.Guna2Button()
        Me.btnOpenFile = New Guna.UI2.WinForms.Guna2Button()
        Me.btnDeleteFile = New Guna.UI2.WinForms.Guna2Button()
        Me.dgvFiles = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.pnlEntry.SuspendLayout()
        CType(Me.dgvHistory, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvFiles, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.lblTitle.Text = "Patient"
        Me.lblTitle.UseMnemonic = False
        '
        'lblInfo
        '
        Me.lblInfo.AutoSize = True
        Me.lblInfo.BackColor = System.Drawing.Color.Transparent
        Me.lblInfo.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblInfo.Location = New System.Drawing.Point(24, 57)
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.TabIndex = 1
        Me.lblInfo.MaximumSize = New System.Drawing.Size(950, 0)
        Me.lblInfo.UseMnemonic = False
        '
        'pnlEntry
        '
        Me.pnlEntry.Controls.Add(Me.lblMode)
        Me.pnlEntry.Controls.Add(Me.lblService)
        Me.pnlEntry.Controls.Add(Me.cboService)
        Me.pnlEntry.Controls.Add(Me.lblDate)
        Me.pnlEntry.Controls.Add(Me.dtpDate)
        Me.pnlEntry.Controls.Add(Me.lblNotes)
        Me.pnlEntry.Controls.Add(Me.txtNotes)
        Me.pnlEntry.Controls.Add(Me.btnSave)
        Me.pnlEntry.BackColor = System.Drawing.Color.Transparent
        Me.pnlEntry.BorderRadius = 12
        Me.pnlEntry.FillColor = System.Drawing.Color.White
        Me.pnlEntry.Location = New System.Drawing.Point(24, 118)
        Me.pnlEntry.Name = "pnlEntry"
        Me.pnlEntry.Size = New System.Drawing.Size(294, 560)
        Me.pnlEntry.TabIndex = 2
        '
        'lblMode
        '
        Me.lblMode.AutoSize = True
        Me.lblMode.BackColor = System.Drawing.Color.Transparent
        Me.lblMode.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblMode.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblMode.Location = New System.Drawing.Point(17, 16)
        Me.lblMode.Name = "lblMode"
        Me.lblMode.TabIndex = 3
        Me.lblMode.Text = "Add to history"
        '
        'lblService
        '
        Me.lblService.AutoSize = True
        Me.lblService.BackColor = System.Drawing.Color.Transparent
        Me.lblService.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblService.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblService.Location = New System.Drawing.Point(18, 49)
        Me.lblService.Name = "lblService"
        Me.lblService.TabIndex = 4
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
        Me.cboService.Location = New System.Drawing.Point(20, 72)
        Me.cboService.Name = "cboService"
        Me.cboService.Size = New System.Drawing.Size(254, 36)
        Me.cboService.TabIndex = 5
        '
        'lblDate
        '
        Me.lblDate.AutoSize = True
        Me.lblDate.BackColor = System.Drawing.Color.Transparent
        Me.lblDate.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblDate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblDate.Location = New System.Drawing.Point(18, 113)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.TabIndex = 6
        Me.lblDate.Text = "Date"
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
        Me.dtpDate.Location = New System.Drawing.Point(20, 136)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(254, 36)
        Me.dtpDate.TabIndex = 7
        '
        'lblNotes
        '
        Me.lblNotes.AutoSize = True
        Me.lblNotes.BackColor = System.Drawing.Color.Transparent
        Me.lblNotes.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblNotes.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblNotes.Location = New System.Drawing.Point(18, 177)
        Me.lblNotes.Name = "lblNotes"
        Me.lblNotes.TabIndex = 8
        Me.lblNotes.Text = "What was done or found"
        '
        'txtNotes
        '
        Me.txtNotes.BorderRadius = 8
        Me.txtNotes.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtNotes.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtNotes.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtNotes.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtNotes.Location = New System.Drawing.Point(20, 200)
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.Size = New System.Drawing.Size(254, 270)
        Me.txtNotes.TabIndex = 9
        Me.txtNotes.AcceptsReturn = True
        Me.txtNotes.MaxLength = 2000
        Me.txtNotes.Multiline = True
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
        Me.btnSave.Location = New System.Drawing.Point(20, 494)
        Me.btnSave.Image = Global.DentalClinic.My.Resources.Resources.icon_save_white
        Me.btnSave.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_save_gray
        Me.btnSave.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(254, 40)
        Me.btnSave.TabIndex = 10
        Me.btnSave.Text = "Save to history"
        '
        'lblHistory
        '
        Me.lblHistory.AutoSize = True
        Me.lblHistory.BackColor = System.Drawing.Color.Transparent
        Me.lblHistory.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblHistory.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblHistory.Location = New System.Drawing.Point(336, 124)
        Me.lblHistory.Name = "lblHistory"
        Me.lblHistory.TabIndex = 11
        Me.lblHistory.Text = "Consultations and treatments"
        '
        'btnDeleteRecord
        '
        Me.btnDeleteRecord.BorderRadius = 8
        Me.btnDeleteRecord.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnDeleteRecord.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnDeleteRecord.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDeleteRecord.FillColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnDeleteRecord.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnDeleteRecord.ForeColor = System.Drawing.Color.White
        Me.btnDeleteRecord.Location = New System.Drawing.Point(836, 118)
        Me.btnDeleteRecord.Image = Global.DentalClinic.My.Resources.Resources.icon_delete_white
        Me.btnDeleteRecord.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_delete_gray
        Me.btnDeleteRecord.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnDeleteRecord.Name = "btnDeleteRecord"
        Me.btnDeleteRecord.Size = New System.Drawing.Size(140, 34)
        Me.btnDeleteRecord.TabIndex = 12
        Me.btnDeleteRecord.Text = "Delete record"
        '
        'dgvHistory
        '
        Me.dgvHistory.AllowUserToAddRows = False
        Me.dgvHistory.AllowUserToDeleteRows = False
        Me.dgvHistory.AllowUserToResizeRows = False
        Me.dgvHistory.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvHistory.BackgroundColor = System.Drawing.Color.White
        Me.dgvHistory.ColumnHeadersHeight = 40
        Me.dgvHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvHistory.MultiSelect = False
        Me.dgvHistory.ReadOnly = True
        Me.dgvHistory.RowHeadersVisible = False
        Me.dgvHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvHistory.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvHistory.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvHistory.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvHistory.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.dgvHistory.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.dgvHistory.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.dgvHistory.ThemeStyle.HeaderStyle.Height = 40
        Me.dgvHistory.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvHistory.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgvHistory.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvHistory.ThemeStyle.RowsStyle.Height = 38
        Me.dgvHistory.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(186, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.dgvHistory.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvHistory.Location = New System.Drawing.Point(338, 160)
        Me.dgvHistory.Name = "dgvHistory"
        Me.dgvHistory.Size = New System.Drawing.Size(638, 270)
        Me.dgvHistory.TabIndex = 13
        Me.dgvHistory.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        '
        'lblFiles
        '
        Me.lblFiles.AutoSize = True
        Me.lblFiles.BackColor = System.Drawing.Color.Transparent
        Me.lblFiles.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblFiles.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblFiles.Location = New System.Drawing.Point(336, 450)
        Me.lblFiles.Name = "lblFiles"
        Me.lblFiles.TabIndex = 14
        Me.lblFiles.Text = "PDF files"
        '
        'btnAddFile
        '
        Me.btnAddFile.BorderRadius = 8
        Me.btnAddFile.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnAddFile.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnAddFile.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAddFile.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnAddFile.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnAddFile.ForeColor = System.Drawing.Color.White
        Me.btnAddFile.Location = New System.Drawing.Point(536, 444)
        Me.btnAddFile.Image = Global.DentalClinic.My.Resources.Resources.icon_attach_white
        Me.btnAddFile.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_attach_gray
        Me.btnAddFile.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnAddFile.Name = "btnAddFile"
        Me.btnAddFile.Size = New System.Drawing.Size(140, 34)
        Me.btnAddFile.TabIndex = 15
        Me.btnAddFile.Text = "Add PDF"
        '
        'btnOpenFile
        '
        Me.btnOpenFile.BorderRadius = 8
        Me.btnOpenFile.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnOpenFile.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnOpenFile.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOpenFile.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnOpenFile.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnOpenFile.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnOpenFile.Location = New System.Drawing.Point(686, 444)
        Me.btnOpenFile.Image = Global.DentalClinic.My.Resources.Resources.icon_open_azure
        Me.btnOpenFile.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_open_gray
        Me.btnOpenFile.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnOpenFile.Name = "btnOpenFile"
        Me.btnOpenFile.Size = New System.Drawing.Size(140, 34)
        Me.btnOpenFile.TabIndex = 16
        Me.btnOpenFile.Text = "Open"
        '
        'btnDeleteFile
        '
        Me.btnDeleteFile.BorderRadius = 8
        Me.btnDeleteFile.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnDeleteFile.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnDeleteFile.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDeleteFile.FillColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnDeleteFile.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnDeleteFile.ForeColor = System.Drawing.Color.White
        Me.btnDeleteFile.Location = New System.Drawing.Point(836, 444)
        Me.btnDeleteFile.Image = Global.DentalClinic.My.Resources.Resources.icon_delete_white
        Me.btnDeleteFile.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_delete_gray
        Me.btnDeleteFile.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnDeleteFile.Name = "btnDeleteFile"
        Me.btnDeleteFile.Size = New System.Drawing.Size(140, 34)
        Me.btnDeleteFile.TabIndex = 17
        Me.btnDeleteFile.Text = "Delete file"
        '
        'dgvFiles
        '
        Me.dgvFiles.AllowUserToAddRows = False
        Me.dgvFiles.AllowUserToDeleteRows = False
        Me.dgvFiles.AllowUserToResizeRows = False
        Me.dgvFiles.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvFiles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvFiles.BackgroundColor = System.Drawing.Color.White
        Me.dgvFiles.ColumnHeadersHeight = 40
        Me.dgvFiles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvFiles.MultiSelect = False
        Me.dgvFiles.ReadOnly = True
        Me.dgvFiles.RowHeadersVisible = False
        Me.dgvFiles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvFiles.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvFiles.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvFiles.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvFiles.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.dgvFiles.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.dgvFiles.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.dgvFiles.ThemeStyle.HeaderStyle.Height = 40
        Me.dgvFiles.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvFiles.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgvFiles.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvFiles.ThemeStyle.RowsStyle.Height = 38
        Me.dgvFiles.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(186, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.dgvFiles.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvFiles.Location = New System.Drawing.Point(338, 486)
        Me.dgvFiles.Name = "dgvFiles"
        Me.dgvFiles.Size = New System.Drawing.Size(638, 192)
        Me.dgvFiles.TabIndex = 18
        '
        'HistoryForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1000, 700)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblInfo)
        Me.Controls.Add(Me.pnlEntry)
        Me.Controls.Add(Me.lblHistory)
        Me.Controls.Add(Me.btnDeleteRecord)
        Me.Controls.Add(Me.dgvHistory)
        Me.Controls.Add(Me.lblFiles)
        Me.Controls.Add(Me.btnAddFile)
        Me.Controls.Add(Me.btnOpenFile)
        Me.Controls.Add(Me.btnDeleteFile)
        Me.Controls.Add(Me.dgvFiles)
        Me.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Name = "HistoryForm"
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Patient history"
        Me.pnlEntry.ResumeLayout(False)
        Me.pnlEntry.PerformLayout()
        CType(Me.dgvHistory, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvFiles, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblInfo As System.Windows.Forms.Label
    Friend WithEvents pnlEntry As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblMode As System.Windows.Forms.Label
    Friend WithEvents lblService As System.Windows.Forms.Label
    Friend WithEvents cboService As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblDate As System.Windows.Forms.Label
    Friend WithEvents dtpDate As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents lblNotes As System.Windows.Forms.Label
    Friend WithEvents txtNotes As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnSave As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblHistory As System.Windows.Forms.Label
    Friend WithEvents btnDeleteRecord As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgvHistory As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents lblFiles As System.Windows.Forms.Label
    Friend WithEvents btnAddFile As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnOpenFile As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnDeleteFile As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgvFiles As Guna.UI2.WinForms.Guna2DataGridView

End Class
