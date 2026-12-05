<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class StubsForm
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
        Me.lblCounts = New System.Windows.Forms.Label()
        Me.picStub = New System.Windows.Forms.PictureBox()
        Me.lblPreview = New System.Windows.Forms.Label()
        Me.lblCount = New System.Windows.Forms.Label()
        Me.txtCount = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnPrint = New Guna.UI2.WinForms.Guna2Button()
        Me.lblOnce = New System.Windows.Forms.Label()
        Me.btnClose = New Guna.UI2.WinForms.Guna2Button()
        Me.txtSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.dgvStubs = New Guna.UI2.WinForms.Guna2DataGridView()
        CType(Me.dgvStubs, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 21!)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblTitle.Location = New System.Drawing.Point(20, 16)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Stubs"
        '
        'lblCounts
        '
        Me.lblCounts.AutoSize = True
        Me.lblCounts.BackColor = System.Drawing.Color.Transparent
        Me.lblCounts.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblCounts.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblCounts.Location = New System.Drawing.Point(22, 64)
        Me.lblCounts.Name = "lblCounts"
        Me.lblCounts.TabIndex = 1
        '
        'picStub
        '
        Me.picStub.BackColor = System.Drawing.Color.White
        Me.picStub.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Normal
        Me.picStub.TabStop = False
        Me.picStub.Location = New System.Drawing.Point(24, 100)
        Me.picStub.Name = "picStub"
        Me.picStub.Size = New System.Drawing.Size(380, 200)
        Me.picStub.TabIndex = 2
        '
        'lblPreview
        '
        Me.lblPreview.AutoSize = True
        Me.lblPreview.BackColor = System.Drawing.Color.Transparent
        Me.lblPreview.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblPreview.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblPreview.Location = New System.Drawing.Point(22, 306)
        Me.lblPreview.Name = "lblPreview"
        Me.lblPreview.TabIndex = 3
        '
        'lblCount
        '
        Me.lblCount.AutoSize = True
        Me.lblCount.BackColor = System.Drawing.Color.Transparent
        Me.lblCount.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblCount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblCount.Location = New System.Drawing.Point(22, 341)
        Me.lblCount.Name = "lblCount"
        Me.lblCount.TabIndex = 4
        Me.lblCount.Text = "How many to print now"
        '
        'txtCount
        '
        Me.txtCount.BorderRadius = 8
        Me.txtCount.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtCount.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtCount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtCount.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtCount.Location = New System.Drawing.Point(24, 366)
        Me.txtCount.Name = "txtCount"
        Me.txtCount.Size = New System.Drawing.Size(120, 38)
        Me.txtCount.TabIndex = 5
        Me.txtCount.MaxLength = 4
        '
        'btnPrint
        '
        Me.btnPrint.BorderRadius = 8
        Me.btnPrint.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnPrint.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnPrint.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPrint.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnPrint.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnPrint.ForeColor = System.Drawing.Color.White
        Me.btnPrint.Location = New System.Drawing.Point(152, 366)
        Me.btnPrint.Image = Global.DentalClinic.My.Resources.Resources.icon_print_white
        Me.btnPrint.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_print_gray
        Me.btnPrint.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(252, 38)
        Me.btnPrint.TabIndex = 6
        Me.btnPrint.Text = "Print stubs"
        '
        'lblOnce
        '
        Me.lblOnce.AutoSize = True
        Me.lblOnce.BackColor = System.Drawing.Color.Transparent
        Me.lblOnce.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblOnce.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblOnce.Location = New System.Drawing.Point(22, 418)
        Me.lblOnce.Name = "lblOnce"
        Me.lblOnce.TabIndex = 7
        Me.lblOnce.Text = "Ten stubs fit on an A4 or Letter page. Each stub prints only once, so a lost stub cannot be printed again."
        Me.lblOnce.MaximumSize = New System.Drawing.Size(384, 0)
        '
        'btnClose
        '
        Me.btnClose.BorderRadius = 8
        Me.btnClose.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnClose.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnClose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClose.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnClose.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnClose.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnClose.Location = New System.Drawing.Point(24, 560)
        Me.btnClose.Image = Global.DentalClinic.My.Resources.Resources.icon_cancel_azure
        Me.btnClose.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_cancel_gray
        Me.btnClose.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(380, 40)
        Me.btnClose.TabIndex = 8
        Me.btnClose.Text = "Close"
        '
        'txtSearch
        '
        Me.txtSearch.BorderRadius = 8
        Me.txtSearch.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtSearch.Location = New System.Drawing.Point(430, 56)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(626, 36)
        Me.txtSearch.TabIndex = 9
        Me.txtSearch.PlaceholderText = "Scan or type a stub code to check it"
        '
        'dgvStubs
        '
        Me.dgvStubs.AllowUserToAddRows = False
        Me.dgvStubs.AllowUserToDeleteRows = False
        Me.dgvStubs.AllowUserToResizeRows = False
        Me.dgvStubs.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvStubs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvStubs.BackgroundColor = System.Drawing.Color.White
        Me.dgvStubs.ColumnHeadersHeight = 40
        Me.dgvStubs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvStubs.MultiSelect = False
        Me.dgvStubs.ReadOnly = True
        Me.dgvStubs.RowHeadersVisible = False
        Me.dgvStubs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvStubs.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvStubs.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvStubs.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvStubs.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.dgvStubs.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.dgvStubs.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.dgvStubs.ThemeStyle.HeaderStyle.Height = 40
        Me.dgvStubs.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvStubs.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgvStubs.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvStubs.ThemeStyle.RowsStyle.Height = 38
        Me.dgvStubs.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(186, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.dgvStubs.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvStubs.Location = New System.Drawing.Point(430, 100)
        Me.dgvStubs.Name = "dgvStubs"
        Me.dgvStubs.Size = New System.Drawing.Size(626, 500)
        Me.dgvStubs.TabIndex = 10
        Me.dgvStubs.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        '
        'StubsForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1080, 620)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblCounts)
        Me.Controls.Add(Me.picStub)
        Me.Controls.Add(Me.lblPreview)
        Me.Controls.Add(Me.lblCount)
        Me.Controls.Add(Me.txtCount)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.lblOnce)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.dgvStubs)
        Me.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Name = "StubsForm"
        Me.CancelButton = Me.btnClose
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Discount stubs"
        CType(Me.dgvStubs, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblCounts As System.Windows.Forms.Label
    Friend WithEvents picStub As System.Windows.Forms.PictureBox
    Friend WithEvents lblPreview As System.Windows.Forms.Label
    Friend WithEvents lblCount As System.Windows.Forms.Label
    Friend WithEvents txtCount As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnPrint As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblOnce As System.Windows.Forms.Label
    Friend WithEvents btnClose As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents dgvStubs As Guna.UI2.WinForms.Guna2DataGridView

End Class
