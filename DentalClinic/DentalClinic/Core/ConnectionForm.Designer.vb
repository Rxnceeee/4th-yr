<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ConnectionForm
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
        Me.pnlHeader = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.pnlHeader.SuspendLayout()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblMode = New System.Windows.Forms.Label()
        Me.lblServer = New System.Windows.Forms.Label()
        Me.txtServer = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblUserName = New System.Windows.Forms.Label()
        Me.txtUser = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtPassword = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnConnect = New Guna.UI2.WinForms.Guna2Button()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 21!)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(28, 12)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Server connection"
        '
        'lblMode
        '
        Me.lblMode.AutoSize = True
        Me.lblMode.BackColor = System.Drawing.Color.Transparent
        Me.lblMode.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblMode.ForeColor = System.Drawing.Color.White
        Me.lblMode.Location = New System.Drawing.Point(32, 54)
        Me.lblMode.Name = "lblMode"
        Me.lblMode.TabIndex = 1
        Me.lblMode.Text = "This PC cannot reach the clinic server."
        '
        'lblServer
        '
        Me.lblServer.AutoSize = True
        Me.lblServer.BackColor = System.Drawing.Color.Transparent
        Me.lblServer.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblServer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblServer.Location = New System.Drawing.Point(32, 95)
        Me.lblServer.Name = "lblServer"
        Me.lblServer.TabIndex = 2
        Me.lblServer.Text = "Server (example: 192.168.10.200,1433)"
        '
        'txtServer
        '
        Me.txtServer.BorderRadius = 8
        Me.txtServer.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtServer.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtServer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtServer.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtServer.Location = New System.Drawing.Point(34, 118)
        Me.txtServer.Name = "txtServer"
        Me.txtServer.Size = New System.Drawing.Size(292, 36)
        Me.txtServer.TabIndex = 3
        '
        'lblUserName
        '
        Me.lblUserName.AutoSize = True
        Me.lblUserName.BackColor = System.Drawing.Color.Transparent
        Me.lblUserName.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblUserName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblUserName.Location = New System.Drawing.Point(32, 163)
        Me.lblUserName.Name = "lblUserName"
        Me.lblUserName.TabIndex = 4
        Me.lblUserName.Text = "Database login"
        '
        'txtUser
        '
        Me.txtUser.BorderRadius = 8
        Me.txtUser.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtUser.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtUser.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtUser.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtUser.Location = New System.Drawing.Point(34, 186)
        Me.txtUser.Name = "txtUser"
        Me.txtUser.Size = New System.Drawing.Size(292, 36)
        Me.txtUser.TabIndex = 5
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.BackColor = System.Drawing.Color.Transparent
        Me.lblPassword.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblPassword.Location = New System.Drawing.Point(32, 231)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.TabIndex = 6
        Me.lblPassword.Text = "Database password"
        '
        'txtPassword
        '
        Me.txtPassword.BorderRadius = 8
        Me.txtPassword.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtPassword.UseSystemPasswordChar = True
        Me.txtPassword.Location = New System.Drawing.Point(34, 254)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(292, 36)
        Me.txtPassword.TabIndex = 7
        '
        'btnConnect
        '
        Me.btnConnect.BorderRadius = 8
        Me.btnConnect.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnConnect.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnConnect.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnConnect.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnConnect.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnConnect.ForeColor = System.Drawing.Color.White
        Me.btnConnect.Location = New System.Drawing.Point(34, 318)
        Me.btnConnect.Image = Global.DentalClinic.My.Resources.Resources.icon_connect_white
        Me.btnConnect.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_connect_gray
        Me.btnConnect.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnConnect.Name = "btnConnect"
        Me.btnConnect.Size = New System.Drawing.Size(292, 42)
        Me.btnConnect.TabIndex = 8
        Me.btnConnect.Text = "Connect"
        '
        'pnlHeader
        '
        Me.pnlHeader.FillColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.pnlHeader.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.pnlHeader.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Controls.Add(Me.lblMode)
        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Size = New System.Drawing.Size(360, 88)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        '
        'ConnectionForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(360, 400)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.lblServer)
        Me.Controls.Add(Me.txtServer)
        Me.Controls.Add(Me.lblUserName)
        Me.Controls.Add(Me.txtUser)
        Me.Controls.Add(Me.lblPassword)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.btnConnect)
        Me.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Name = "ConnectionForm"
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Dental Clinic"
        Me.AcceptButton = Me.btnConnect
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblMode As System.Windows.Forms.Label
    Friend WithEvents lblServer As System.Windows.Forms.Label
    Friend WithEvents txtServer As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblUserName As System.Windows.Forms.Label
    Friend WithEvents txtUser As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblPassword As System.Windows.Forms.Label
    Friend WithEvents txtPassword As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnConnect As Guna.UI2.WinForms.Guna2Button

    Friend WithEvents pnlHeader As Guna.UI2.WinForms.Guna2GradientPanel

End Class
