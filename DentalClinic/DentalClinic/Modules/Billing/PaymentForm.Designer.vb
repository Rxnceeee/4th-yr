<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PaymentForm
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
        Me.lblPatient = New System.Windows.Forms.Label()
        Me.lblDueCaption = New System.Windows.Forms.Label()
        Me.lblDue = New System.Windows.Forms.Label()
        Me.lblCash = New System.Windows.Forms.Label()
        Me.txtCash = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnExact = New Guna.UI2.WinForms.Guna2Button()
        Me.lblChangeCaption = New System.Windows.Forms.Label()
        Me.lblChange = New System.Windows.Forms.Label()
        Me.lblProblem = New System.Windows.Forms.Label()
        Me.btnConfirm = New Guna.UI2.WinForms.Guna2Button()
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
        Me.lblTitle.Text = "Receive payment"
        '
        'lblPatient
        '
        Me.lblPatient.AutoSize = True
        Me.lblPatient.BackColor = System.Drawing.Color.Transparent
        Me.lblPatient.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblPatient.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblPatient.Location = New System.Drawing.Point(22, 63)
        Me.lblPatient.Name = "lblPatient"
        Me.lblPatient.TabIndex = 1
        Me.lblPatient.Text = "Patient"
        '
        'lblDueCaption
        '
        Me.lblDueCaption.AutoSize = True
        Me.lblDueCaption.BackColor = System.Drawing.Color.Transparent
        Me.lblDueCaption.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblDueCaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblDueCaption.Location = New System.Drawing.Point(22, 95)
        Me.lblDueCaption.Name = "lblDueCaption"
        Me.lblDueCaption.TabIndex = 2
        Me.lblDueCaption.Text = "Amount due"
        '
        'lblDue
        '
        Me.lblDue.AutoSize = True
        Me.lblDue.Font = New System.Drawing.Font("Segoe UI Semibold", 20!)
        Me.lblDue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblDue.BackColor = System.Drawing.Color.Transparent
        Me.lblDue.Location = New System.Drawing.Point(18, 118)
        Me.lblDue.Name = "lblDue"
        Me.lblDue.TabIndex = 3
        Me.lblDue.Text = "0.00"
        '
        'lblCash
        '
        Me.lblCash.AutoSize = True
        Me.lblCash.BackColor = System.Drawing.Color.Transparent
        Me.lblCash.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblCash.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblCash.Location = New System.Drawing.Point(22, 169)
        Me.lblCash.Name = "lblCash"
        Me.lblCash.TabIndex = 4
        Me.lblCash.Text = "Amount paid"
        '
        'txtCash
        '
        Me.txtCash.BorderRadius = 8
        Me.txtCash.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtCash.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtCash.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtCash.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtCash.Location = New System.Drawing.Point(24, 194)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(190, 40)
        Me.txtCash.TabIndex = 5
        Me.txtCash.PlaceholderText = "0.00"
        '
        'btnExact
        '
        Me.btnExact.BorderRadius = 8
        Me.btnExact.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnExact.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnExact.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExact.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnExact.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnExact.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnExact.Location = New System.Drawing.Point(222, 194)
        Me.btnExact.Image = Global.DentalClinic.My.Resources.Resources.icon_billing_azure
        Me.btnExact.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_billing_gray
        Me.btnExact.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnExact.Name = "btnExact"
        Me.btnExact.Size = New System.Drawing.Size(94, 40)
        Me.btnExact.TabIndex = 6
        Me.btnExact.Text = "Exact"
        '
        'lblChangeCaption
        '
        Me.lblChangeCaption.AutoSize = True
        Me.lblChangeCaption.BackColor = System.Drawing.Color.Transparent
        Me.lblChangeCaption.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblChangeCaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblChangeCaption.Location = New System.Drawing.Point(22, 245)
        Me.lblChangeCaption.Name = "lblChangeCaption"
        Me.lblChangeCaption.TabIndex = 7
        Me.lblChangeCaption.Text = "Change"
        '
        'lblChange
        '
        Me.lblChange.AutoSize = True
        Me.lblChange.Font = New System.Drawing.Font("Segoe UI Semibold", 20!)
        Me.lblChange.ForeColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.lblChange.BackColor = System.Drawing.Color.Transparent
        Me.lblChange.Location = New System.Drawing.Point(18, 268)
        Me.lblChange.Name = "lblChange"
        Me.lblChange.TabIndex = 8
        Me.lblChange.Text = "0.00"
        '
        'lblProblem
        '
        Me.lblProblem.AutoSize = True
        Me.lblProblem.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.lblProblem.ForeColor = System.Drawing.Color.FromArgb(CType(CType(185, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.lblProblem.BackColor = System.Drawing.Color.Transparent
        Me.lblProblem.Location = New System.Drawing.Point(22, 318)
        Me.lblProblem.Name = "lblProblem"
        Me.lblProblem.TabIndex = 9
        '
        'btnConfirm
        '
        Me.btnConfirm.BorderRadius = 8
        Me.btnConfirm.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnConfirm.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnConfirm.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnConfirm.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnConfirm.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnConfirm.ForeColor = System.Drawing.Color.White
        Me.btnConfirm.Location = New System.Drawing.Point(24, 362)
        Me.btnConfirm.Image = Global.DentalClinic.My.Resources.Resources.icon_check_white
        Me.btnConfirm.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_check_gray
        Me.btnConfirm.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnConfirm.Name = "btnConfirm"
        Me.btnConfirm.Size = New System.Drawing.Size(190, 44)
        Me.btnConfirm.TabIndex = 10
        Me.btnConfirm.Text = "Confirm payment"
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
        Me.btnCancel.Location = New System.Drawing.Point(222, 362)
        Me.btnCancel.Image = Global.DentalClinic.My.Resources.Resources.icon_cancel_azure
        Me.btnCancel.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_cancel_gray
        Me.btnCancel.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(94, 44)
        Me.btnCancel.TabIndex = 11
        Me.btnCancel.Text = "Cancel"
        '
        'PaymentForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(340, 430)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblPatient)
        Me.Controls.Add(Me.lblDueCaption)
        Me.Controls.Add(Me.lblDue)
        Me.Controls.Add(Me.lblCash)
        Me.Controls.Add(Me.txtCash)
        Me.Controls.Add(Me.btnExact)
        Me.Controls.Add(Me.lblChangeCaption)
        Me.Controls.Add(Me.lblChange)
        Me.Controls.Add(Me.lblProblem)
        Me.Controls.Add(Me.btnConfirm)
        Me.Controls.Add(Me.btnCancel)
        Me.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Name = "PaymentForm"
        Me.AcceptButton = Me.btnConfirm
        Me.CancelButton = Me.btnCancel
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Payment"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblPatient As System.Windows.Forms.Label
    Friend WithEvents lblDueCaption As System.Windows.Forms.Label
    Friend WithEvents lblDue As System.Windows.Forms.Label
    Friend WithEvents lblCash As System.Windows.Forms.Label
    Friend WithEvents txtCash As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnExact As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblChangeCaption As System.Windows.Forms.Label
    Friend WithEvents lblChange As System.Windows.Forms.Label
    Friend WithEvents lblProblem As System.Windows.Forms.Label
    Friend WithEvents btnConfirm As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnCancel As Guna.UI2.WinForms.Guna2Button

End Class
