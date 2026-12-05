<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ItemForm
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
        Me.txtPrice = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblLowLevel = New System.Windows.Forms.Label()
        Me.txtLow = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnSave = New Guna.UI2.WinForms.Guna2Button()
        Me.btnCancel = New Guna.UI2.WinForms.Guna2Button()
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
        Me.lblTitle.Text = "Add an item"
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.BackColor = System.Drawing.Color.Transparent
        Me.lblName.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblName.Location = New System.Drawing.Point(22, 71)
        Me.lblName.Name = "lblName"
        Me.lblName.TabIndex = 1
        Me.lblName.Text = "Item"
        '
        'txtName
        '
        Me.txtName.BorderRadius = 8
        Me.txtName.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtName.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtName.Location = New System.Drawing.Point(24, 96)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(312, 36)
        Me.txtName.TabIndex = 2
        Me.txtName.MaxLength = 100
        '
        'lblType
        '
        Me.lblType.AutoSize = True
        Me.lblType.BackColor = System.Drawing.Color.Transparent
        Me.lblType.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblType.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblType.Location = New System.Drawing.Point(22, 137)
        Me.lblType.Name = "lblType"
        Me.lblType.TabIndex = 3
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
        Me.cboType.Location = New System.Drawing.Point(24, 162)
        Me.cboType.Name = "cboType"
        Me.cboType.Size = New System.Drawing.Size(150, 36)
        Me.cboType.TabIndex = 4
        Me.cboType.Items.AddRange(New Object() {"Consumable", "Equipment", "Retail"})
        '
        'lblLocation
        '
        Me.lblLocation.AutoSize = True
        Me.lblLocation.BackColor = System.Drawing.Color.Transparent
        Me.lblLocation.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblLocation.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblLocation.Location = New System.Drawing.Point(184, 137)
        Me.lblLocation.Name = "lblLocation"
        Me.lblLocation.TabIndex = 5
        Me.lblLocation.Text = "Location code"
        '
        'txtLocation
        '
        Me.txtLocation.BorderRadius = 8
        Me.txtLocation.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtLocation.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtLocation.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtLocation.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtLocation.Location = New System.Drawing.Point(186, 162)
        Me.txtLocation.Name = "txtLocation"
        Me.txtLocation.Size = New System.Drawing.Size(150, 36)
        Me.txtLocation.TabIndex = 6
        Me.txtLocation.MaxLength = 20
        Me.txtLocation.PlaceholderText = "e.g. A1-03"
        '
        'lblUnit
        '
        Me.lblUnit.AutoSize = True
        Me.lblUnit.BackColor = System.Drawing.Color.Transparent
        Me.lblUnit.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblUnit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblUnit.Location = New System.Drawing.Point(22, 203)
        Me.lblUnit.Name = "lblUnit"
        Me.lblUnit.TabIndex = 7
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
        Me.cboUnit.Location = New System.Drawing.Point(24, 228)
        Me.cboUnit.Name = "cboUnit"
        Me.cboUnit.Size = New System.Drawing.Size(204, 36)
        Me.cboUnit.TabIndex = 8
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
        Me.btnNewUnit.Location = New System.Drawing.Point(236, 228)
        Me.btnNewUnit.Image = Global.DentalClinic.My.Resources.Resources.icon_add_azure
        Me.btnNewUnit.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_add_gray
        Me.btnNewUnit.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnNewUnit.Name = "btnNewUnit"
        Me.btnNewUnit.Size = New System.Drawing.Size(100, 36)
        Me.btnNewUnit.TabIndex = 9
        Me.btnNewUnit.Text = "New unit"
        '
        'lblPrice
        '
        Me.lblPrice.AutoSize = True
        Me.lblPrice.BackColor = System.Drawing.Color.Transparent
        Me.lblPrice.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblPrice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblPrice.Location = New System.Drawing.Point(22, 269)
        Me.lblPrice.Name = "lblPrice"
        Me.lblPrice.TabIndex = 10
        Me.lblPrice.Text = "Price (retail only)"
        '
        'txtPrice
        '
        Me.txtPrice.BorderRadius = 8
        Me.txtPrice.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtPrice.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtPrice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtPrice.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtPrice.Location = New System.Drawing.Point(24, 294)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(150, 36)
        Me.txtPrice.TabIndex = 11
        Me.txtPrice.PlaceholderText = "0.00"
        '
        'lblLowLevel
        '
        Me.lblLowLevel.AutoSize = True
        Me.lblLowLevel.BackColor = System.Drawing.Color.Transparent
        Me.lblLowLevel.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblLowLevel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblLowLevel.Location = New System.Drawing.Point(184, 269)
        Me.lblLowLevel.Name = "lblLowLevel"
        Me.lblLowLevel.TabIndex = 12
        Me.lblLowLevel.Text = "Low stock alert at (0 = off)"
        '
        'txtLow
        '
        Me.txtLow.BorderRadius = 8
        Me.txtLow.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtLow.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtLow.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtLow.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtLow.Location = New System.Drawing.Point(186, 294)
        Me.txtLow.Name = "txtLow"
        Me.txtLow.Size = New System.Drawing.Size(150, 36)
        Me.txtLow.TabIndex = 13
        Me.txtLow.PlaceholderText = "0"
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
        Me.btnSave.Location = New System.Drawing.Point(24, 352)
        Me.btnSave.Image = Global.DentalClinic.My.Resources.Resources.icon_save_white
        Me.btnSave.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_save_gray
        Me.btnSave.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(200, 42)
        Me.btnSave.TabIndex = 14
        Me.btnSave.Text = "Add item"
        '
        'btnCancel
        '
        Me.btnCancel.BorderRadius = 8
        Me.btnCancel.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnCancel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCancel.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnCancel.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnCancel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnCancel.Location = New System.Drawing.Point(232, 352)
        Me.btnCancel.Image = Global.DentalClinic.My.Resources.Resources.icon_cancel_azure
        Me.btnCancel.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_cancel_gray
        Me.btnCancel.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(104, 42)
        Me.btnCancel.TabIndex = 15
        Me.btnCancel.Text = "Cancel"
        '
        'ItemForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(360, 416)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.lblType)
        Me.Controls.Add(Me.cboType)
        Me.Controls.Add(Me.lblLocation)
        Me.Controls.Add(Me.txtLocation)
        Me.Controls.Add(Me.lblUnit)
        Me.Controls.Add(Me.cboUnit)
        Me.Controls.Add(Me.btnNewUnit)
        Me.Controls.Add(Me.lblPrice)
        Me.Controls.Add(Me.txtPrice)
        Me.Controls.Add(Me.lblLowLevel)
        Me.Controls.Add(Me.txtLow)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnCancel)
        Me.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Name = "ItemForm"
        Me.AcceptButton = Me.btnSave
        Me.CancelButton = Me.btnCancel
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Inventory item"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitle As System.Windows.Forms.Label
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
    Friend WithEvents txtPrice As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblLowLevel As System.Windows.Forms.Label
    Friend WithEvents txtLow As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnSave As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnCancel As Guna.UI2.WinForms.Guna2Button

End Class
