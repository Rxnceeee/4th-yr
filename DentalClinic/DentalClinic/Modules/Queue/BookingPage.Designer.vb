<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BookingPage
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
        Me.pnlEntry = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblMode = New System.Windows.Forms.Label()
        Me.lblService = New System.Windows.Forms.Label()
        Me.cboService = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.lblDate = New System.Windows.Forms.Label()
        Me.dtpDate = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.btnBook = New Guna.UI2.WinForms.Guna2Button()
        Me.lblResult = New System.Windows.Forms.Label()
        Me.lblNumber = New System.Windows.Forms.Label()
        Me.dgvBookings = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnCancel = New Guna.UI2.WinForms.Guna2Button()
        Me.pnlEntry.SuspendLayout()
        CType(Me.dgvBookings, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.lblTitle.Text = "My bookings"
        '
        'pnlEntry
        '
        Me.pnlEntry.Controls.Add(Me.lblMode)
        Me.pnlEntry.Controls.Add(Me.lblService)
        Me.pnlEntry.Controls.Add(Me.cboService)
        Me.pnlEntry.Controls.Add(Me.lblDate)
        Me.pnlEntry.Controls.Add(Me.dtpDate)
        Me.pnlEntry.Controls.Add(Me.btnBook)
        Me.pnlEntry.Controls.Add(Me.lblResult)
        Me.pnlEntry.Controls.Add(Me.lblNumber)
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
        Me.lblMode.Text = "Book a visit"
        '
        'lblService
        '
        Me.lblService.AutoSize = True
        Me.lblService.BackColor = System.Drawing.Color.Transparent
        Me.lblService.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblService.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblService.Location = New System.Drawing.Point(18, 49)
        Me.lblService.Name = "lblService"
        Me.lblService.TabIndex = 3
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
        Me.cboService.TabIndex = 4
        '
        'lblDate
        '
        Me.lblDate.AutoSize = True
        Me.lblDate.BackColor = System.Drawing.Color.Transparent
        Me.lblDate.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblDate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblDate.Location = New System.Drawing.Point(18, 113)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.TabIndex = 5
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
        Me.dtpDate.TabIndex = 6
        '
        'btnBook
        '
        Me.btnBook.BorderRadius = 8
        Me.btnBook.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnBook.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnBook.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBook.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnBook.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnBook.ForeColor = System.Drawing.Color.White
        Me.btnBook.Location = New System.Drawing.Point(20, 190)
        Me.btnBook.Image = Global.DentalClinic.My.Resources.Resources.icon_calendar_white
        Me.btnBook.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_calendar_gray
        Me.btnBook.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnBook.Name = "btnBook"
        Me.btnBook.Size = New System.Drawing.Size(254, 40)
        Me.btnBook.TabIndex = 7
        Me.btnBook.Text = "Book"
        '
        'lblResult
        '
        Me.lblResult.AutoSize = True
        Me.lblResult.BackColor = System.Drawing.Color.Transparent
        Me.lblResult.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblResult.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblResult.Location = New System.Drawing.Point(18, 253)
        Me.lblResult.Name = "lblResult"
        Me.lblResult.TabIndex = 8
        '
        'lblNumber
        '
        Me.lblNumber.AutoSize = True
        Me.lblNumber.BackColor = System.Drawing.Color.Transparent
        Me.lblNumber.Font = New System.Drawing.Font("Segoe UI Semibold", 21!)
        Me.lblNumber.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblNumber.Location = New System.Drawing.Point(14, 276)
        Me.lblNumber.Name = "lblNumber"
        Me.lblNumber.TabIndex = 9
        Me.lblNumber.Font = New System.Drawing.Font("Segoe UI Semibold", 40!)
        Me.lblNumber.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        '
        'dgvBookings
        '
        Me.dgvBookings.AllowUserToAddRows = False
        Me.dgvBookings.AllowUserToDeleteRows = False
        Me.dgvBookings.AllowUserToResizeRows = False
        Me.dgvBookings.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvBookings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvBookings.BackgroundColor = System.Drawing.Color.White
        Me.dgvBookings.ColumnHeadersHeight = 40
        Me.dgvBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvBookings.MultiSelect = False
        Me.dgvBookings.ReadOnly = True
        Me.dgvBookings.RowHeadersVisible = False
        Me.dgvBookings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvBookings.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvBookings.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvBookings.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvBookings.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.dgvBookings.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.dgvBookings.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.dgvBookings.ThemeStyle.HeaderStyle.Height = 40
        Me.dgvBookings.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvBookings.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgvBookings.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvBookings.ThemeStyle.RowsStyle.Height = 38
        Me.dgvBookings.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(186, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.dgvBookings.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvBookings.Location = New System.Drawing.Point(338, 74)
        Me.dgvBookings.Name = "dgvBookings"
        Me.dgvBookings.Size = New System.Drawing.Size(688, 610)
        Me.dgvBookings.TabIndex = 10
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
        Me.btnCancel.Location = New System.Drawing.Point(338, 698)
        Me.btnCancel.Image = Global.DentalClinic.My.Resources.Resources.icon_cancel_white
        Me.btnCancel.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_cancel_gray
        Me.btnCancel.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(200, 38)
        Me.btnCancel.TabIndex = 11
        Me.btnCancel.Text = "Cancel selected booking"
        Me.btnCancel.Enabled = False
        Me.btnCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        '
        'BookingPage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.pnlEntry)
        Me.Controls.Add(Me.dgvBookings)
        Me.Controls.Add(Me.btnCancel)
        Me.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Name = "BookingPage"
        Me.Size = New System.Drawing.Size(1050, 760)
        Me.pnlEntry.ResumeLayout(False)
        Me.pnlEntry.PerformLayout()
        CType(Me.dgvBookings, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents pnlEntry As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblMode As System.Windows.Forms.Label
    Friend WithEvents lblService As System.Windows.Forms.Label
    Friend WithEvents cboService As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblDate As System.Windows.Forms.Label
    Friend WithEvents dtpDate As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents btnBook As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblResult As System.Windows.Forms.Label
    Friend WithEvents lblNumber As System.Windows.Forms.Label
    Friend WithEvents dgvBookings As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents btnCancel As Guna.UI2.WinForms.Guna2Button

End Class
