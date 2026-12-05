<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ReceiptForm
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
        Me.pnlPaper = New System.Windows.Forms.Panel()
        Me.lblReceipt = New System.Windows.Forms.Label()
        Me.btnPrint = New Guna.UI2.WinForms.Guna2Button()
        Me.pnlPaper.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlPaper
        '
        Me.pnlPaper.Controls.Add(Me.lblReceipt)
        Me.pnlPaper.AutoScroll = True
        Me.pnlPaper.BackColor = System.Drawing.Color.White
        Me.pnlPaper.Location = New System.Drawing.Point(16, 16)
        Me.pnlPaper.Name = "pnlPaper"
        Me.pnlPaper.Size = New System.Drawing.Size(308, 510)
        Me.pnlPaper.TabIndex = 0
        '
        'lblReceipt
        '
        Me.lblReceipt.AutoSize = True
        Me.lblReceipt.Font = New System.Drawing.Font("Consolas", 10.5!)
        Me.lblReceipt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblReceipt.UseMnemonic = False
        Me.lblReceipt.Location = New System.Drawing.Point(16, 14)
        Me.lblReceipt.Name = "lblReceipt"
        Me.lblReceipt.TabIndex = 1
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
        Me.btnPrint.Location = New System.Drawing.Point(16, 540)
        Me.btnPrint.Image = Global.DentalClinic.My.Resources.Resources.icon_print_white
        Me.btnPrint.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_print_gray
        Me.btnPrint.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(308, 44)
        Me.btnPrint.TabIndex = 2
        Me.btnPrint.Text = "Print receipt"
        '
        'ReceiptForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(340, 600)
        Me.Controls.Add(Me.pnlPaper)
        Me.Controls.Add(Me.btnPrint)
        Me.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Name = "ReceiptForm"
        Me.AcceptButton = Me.btnPrint
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Receipt"
        Me.pnlPaper.ResumeLayout(False)
        Me.pnlPaper.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pnlPaper As System.Windows.Forms.Panel
    Friend WithEvents lblReceipt As System.Windows.Forms.Label
    Friend WithEvents btnPrint As Guna.UI2.WinForms.Guna2Button

End Class
