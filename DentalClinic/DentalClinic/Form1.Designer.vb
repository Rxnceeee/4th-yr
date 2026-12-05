<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.lblTagline = New System.Windows.Forms.Label()
        Me.picLogo = New System.Windows.Forms.PictureBox()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.pnlSide = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.lblBrand = New System.Windows.Forms.Label()
        Me.btnDashboard = New Guna.UI2.WinForms.Guna2Button()
        Me.btnQueue = New Guna.UI2.WinForms.Guna2Button()
        Me.btnPatients = New Guna.UI2.WinForms.Guna2Button()
        Me.btnBilling = New Guna.UI2.WinForms.Guna2Button()
        Me.btnCounter = New Guna.UI2.WinForms.Guna2Button()
        Me.btnTreatment = New Guna.UI2.WinForms.Guna2Button()
        Me.btnInventory = New Guna.UI2.WinForms.Guna2Button()
        Me.btnServices = New Guna.UI2.WinForms.Guna2Button()
        Me.btnDiscounts = New Guna.UI2.WinForms.Guna2Button()
        Me.btnUsers = New Guna.UI2.WinForms.Guna2Button()
        Me.pnlUser = New Guna.UI2.WinForms.Guna2Panel()
        Me.pnlAvatar = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblInitials = New System.Windows.Forms.Label()
        Me.lblUserName = New System.Windows.Forms.Label()
        Me.lblUserRole = New System.Windows.Forms.Label()
        Me.btnLogout = New Guna.UI2.WinForms.Guna2Button()
        Me.pnlSide.SuspendLayout()
        Me.pnlUser.SuspendLayout()
        Me.pnlAvatar.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlContent
        '
        Me.pnlContent.Location = New System.Drawing.Point(230, 0)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Size = New System.Drawing.Size(1050, 760)
        Me.pnlContent.TabIndex = 0
        Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
        '
        'pnlSide
        '
        Me.pnlSide.Controls.Add(Me.lblBrand)
        Me.pnlSide.Controls.Add(Me.btnDashboard)
        Me.pnlSide.Controls.Add(Me.btnQueue)
        Me.pnlSide.Controls.Add(Me.btnPatients)
        Me.pnlSide.Controls.Add(Me.btnBilling)
        Me.pnlSide.Controls.Add(Me.btnCounter)
        Me.pnlSide.Controls.Add(Me.btnTreatment)
        Me.pnlSide.Controls.Add(Me.btnInventory)
        Me.pnlSide.Controls.Add(Me.btnServices)
        Me.pnlSide.Controls.Add(Me.btnDiscounts)
        Me.pnlSide.Controls.Add(Me.btnUsers)
        Me.pnlSide.Controls.Add(Me.pnlUser)
        Me.pnlSide.Controls.Add(Me.btnLogout)
        Me.pnlSide.FillColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.pnlSide.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.pnlSide.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.pnlSide.Location = New System.Drawing.Point(0, 0)
        Me.pnlSide.Name = "pnlSide"
        Me.pnlSide.Size = New System.Drawing.Size(230, 760)
        Me.pnlSide.TabIndex = 1
        Me.pnlSide.Dock = System.Windows.Forms.DockStyle.Left
        '
        'lblBrand
        '
        Me.lblBrand.AutoEllipsis = True
        Me.lblBrand.UseMnemonic = False
        Me.lblBrand.Size = New System.Drawing.Size(150, 30)
        Me.lblBrand.BackColor = System.Drawing.Color.Transparent
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI Semibold", 15!)
        Me.lblBrand.ForeColor = System.Drawing.Color.White
        Me.lblBrand.Location = New System.Drawing.Point(68, 19)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.TabIndex = 2
        Me.lblBrand.Text = "Dental Clinic"
        '
        'btnDashboard
        '
        Me.btnDashboard.BackColor = System.Drawing.Color.Transparent
        Me.btnDashboard.BorderRadius = 10
        Me.btnDashboard.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnDashboard.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnDashboard.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton
        Me.btnDashboard.CheckedState.FillColor = System.Drawing.Color.White
        Me.btnDashboard.CheckedState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDashboard.FillColor = System.Drawing.Color.Transparent
        Me.btnDashboard.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.btnDashboard.ForeColor = System.Drawing.Color.White
        Me.btnDashboard.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnDashboard.Location = New System.Drawing.Point(14, 92)
        Me.btnDashboard.Image = Global.DentalClinic.My.Resources.Resources.icon_dashboard_white
        Me.btnDashboard.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_dashboard_gray
        Me.btnDashboard.CheckedState.Image = Global.DentalClinic.My.Resources.Resources.icon_dashboard_azure
        Me.btnDashboard.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnDashboard.ImageOffset = New System.Drawing.Point(8, 0)
        Me.btnDashboard.TextOffset = New System.Drawing.Point(14, 0)
        Me.btnDashboard.Name = "btnDashboard"
        Me.btnDashboard.Size = New System.Drawing.Size(202, 46)
        Me.btnDashboard.TabIndex = 3
        Me.btnDashboard.Text = "Dashboard"
        '
        'btnQueue
        '
        Me.btnQueue.BackColor = System.Drawing.Color.Transparent
        Me.btnQueue.BorderRadius = 10
        Me.btnQueue.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnQueue.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnQueue.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton
        Me.btnQueue.CheckedState.FillColor = System.Drawing.Color.White
        Me.btnQueue.CheckedState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnQueue.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnQueue.FillColor = System.Drawing.Color.Transparent
        Me.btnQueue.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.btnQueue.ForeColor = System.Drawing.Color.White
        Me.btnQueue.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnQueue.Location = New System.Drawing.Point(14, 92)
        Me.btnQueue.Image = Global.DentalClinic.My.Resources.Resources.icon_queue_white
        Me.btnQueue.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_queue_gray
        Me.btnQueue.CheckedState.Image = Global.DentalClinic.My.Resources.Resources.icon_queue_azure
        Me.btnQueue.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnQueue.ImageOffset = New System.Drawing.Point(8, 0)
        Me.btnQueue.TextOffset = New System.Drawing.Point(14, 0)
        Me.btnQueue.Name = "btnQueue"
        Me.btnQueue.Size = New System.Drawing.Size(202, 46)
        Me.btnQueue.TabIndex = 3
        Me.btnQueue.Text = "Queue"
        '
        'btnPatients
        '
        Me.btnPatients.BackColor = System.Drawing.Color.Transparent
        Me.btnPatients.BorderRadius = 10
        Me.btnPatients.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnPatients.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnPatients.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton
        Me.btnPatients.CheckedState.FillColor = System.Drawing.Color.White
        Me.btnPatients.CheckedState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnPatients.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPatients.FillColor = System.Drawing.Color.Transparent
        Me.btnPatients.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.btnPatients.ForeColor = System.Drawing.Color.White
        Me.btnPatients.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnPatients.Location = New System.Drawing.Point(14, 144)
        Me.btnPatients.Image = Global.DentalClinic.My.Resources.Resources.icon_patients_white
        Me.btnPatients.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_patients_gray
        Me.btnPatients.CheckedState.Image = Global.DentalClinic.My.Resources.Resources.icon_patients_azure
        Me.btnPatients.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnPatients.ImageOffset = New System.Drawing.Point(8, 0)
        Me.btnPatients.TextOffset = New System.Drawing.Point(14, 0)
        Me.btnPatients.Name = "btnPatients"
        Me.btnPatients.Size = New System.Drawing.Size(202, 46)
        Me.btnPatients.TabIndex = 4
        Me.btnPatients.Text = "Patients"
        '
        'btnBilling
        '
        Me.btnBilling.BackColor = System.Drawing.Color.Transparent
        Me.btnBilling.BorderRadius = 10
        Me.btnBilling.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnBilling.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnBilling.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton
        Me.btnBilling.CheckedState.FillColor = System.Drawing.Color.White
        Me.btnBilling.CheckedState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnBilling.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBilling.FillColor = System.Drawing.Color.Transparent
        Me.btnBilling.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.btnBilling.ForeColor = System.Drawing.Color.White
        Me.btnBilling.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnBilling.Location = New System.Drawing.Point(14, 196)
        Me.btnBilling.Image = Global.DentalClinic.My.Resources.Resources.icon_billing_white
        Me.btnBilling.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_billing_gray
        Me.btnBilling.CheckedState.Image = Global.DentalClinic.My.Resources.Resources.icon_billing_azure
        Me.btnBilling.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnBilling.ImageOffset = New System.Drawing.Point(8, 0)
        Me.btnBilling.TextOffset = New System.Drawing.Point(14, 0)
        Me.btnBilling.Name = "btnBilling"
        Me.btnBilling.Size = New System.Drawing.Size(202, 46)
        Me.btnBilling.TabIndex = 5
        Me.btnBilling.Text = "Billing"
        '
        'btnTreatment
        '
        Me.btnTreatment.BackColor = System.Drawing.Color.Transparent
        Me.btnTreatment.BorderRadius = 10
        Me.btnTreatment.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnTreatment.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnTreatment.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton
        Me.btnTreatment.CheckedState.FillColor = System.Drawing.Color.White
        Me.btnTreatment.CheckedState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnTreatment.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTreatment.FillColor = System.Drawing.Color.Transparent
        Me.btnTreatment.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.btnTreatment.ForeColor = System.Drawing.Color.White
        Me.btnTreatment.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnTreatment.Location = New System.Drawing.Point(14, 196)
        Me.btnTreatment.Image = Global.DentalClinic.My.Resources.Resources.icon_mypatient_white
        Me.btnTreatment.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_mypatient_gray
        Me.btnTreatment.CheckedState.Image = Global.DentalClinic.My.Resources.Resources.icon_mypatient_azure
        Me.btnTreatment.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnTreatment.ImageOffset = New System.Drawing.Point(8, 0)
        Me.btnTreatment.TextOffset = New System.Drawing.Point(14, 0)
        Me.btnTreatment.Name = "btnTreatment"
        Me.btnTreatment.Size = New System.Drawing.Size(202, 46)
        Me.btnTreatment.TabIndex = 6
        Me.btnTreatment.Text = "My patient"
        '
        'btnCounter
        '
        Me.btnCounter.BackColor = System.Drawing.Color.Transparent
        Me.btnCounter.BorderRadius = 10
        Me.btnCounter.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnCounter.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnCounter.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton
        Me.btnCounter.CheckedState.FillColor = System.Drawing.Color.White
        Me.btnCounter.CheckedState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnCounter.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCounter.FillColor = System.Drawing.Color.Transparent
        Me.btnCounter.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.btnCounter.ForeColor = System.Drawing.Color.White
        Me.btnCounter.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnCounter.Location = New System.Drawing.Point(14, 248)
        Me.btnCounter.Image = Global.DentalClinic.My.Resources.Resources.icon_counter_white
        Me.btnCounter.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_counter_gray
        Me.btnCounter.CheckedState.Image = Global.DentalClinic.My.Resources.Resources.icon_counter_azure
        Me.btnCounter.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnCounter.ImageOffset = New System.Drawing.Point(8, 0)
        Me.btnCounter.TextOffset = New System.Drawing.Point(14, 0)
        Me.btnCounter.Name = "btnCounter"
        Me.btnCounter.Size = New System.Drawing.Size(202, 46)
        Me.btnCounter.TabIndex = 5
        Me.btnCounter.Text = "Counter sales"
        '
        'btnInventory
        '
        Me.btnInventory.BackColor = System.Drawing.Color.Transparent
        Me.btnInventory.BorderRadius = 10
        Me.btnInventory.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnInventory.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnInventory.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton
        Me.btnInventory.CheckedState.FillColor = System.Drawing.Color.White
        Me.btnInventory.CheckedState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnInventory.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnInventory.FillColor = System.Drawing.Color.Transparent
        Me.btnInventory.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.btnInventory.ForeColor = System.Drawing.Color.White
        Me.btnInventory.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnInventory.Location = New System.Drawing.Point(14, 300)
        Me.btnInventory.Image = Global.DentalClinic.My.Resources.Resources.icon_inventory_white
        Me.btnInventory.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_inventory_gray
        Me.btnInventory.CheckedState.Image = Global.DentalClinic.My.Resources.Resources.icon_inventory_azure
        Me.btnInventory.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnInventory.ImageOffset = New System.Drawing.Point(8, 0)
        Me.btnInventory.TextOffset = New System.Drawing.Point(14, 0)
        Me.btnInventory.Name = "btnInventory"
        Me.btnInventory.Size = New System.Drawing.Size(202, 46)
        Me.btnInventory.TabIndex = 7
        Me.btnInventory.Text = "Inventory"
        '
        'btnServices
        '
        Me.btnServices.BackColor = System.Drawing.Color.Transparent
        Me.btnServices.BorderRadius = 10
        Me.btnServices.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnServices.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnServices.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton
        Me.btnServices.CheckedState.FillColor = System.Drawing.Color.White
        Me.btnServices.CheckedState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnServices.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnServices.FillColor = System.Drawing.Color.Transparent
        Me.btnServices.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.btnServices.ForeColor = System.Drawing.Color.White
        Me.btnServices.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnServices.Location = New System.Drawing.Point(14, 352)
        Me.btnServices.Image = Global.DentalClinic.My.Resources.Resources.icon_services_white
        Me.btnServices.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_services_gray
        Me.btnServices.CheckedState.Image = Global.DentalClinic.My.Resources.Resources.icon_services_azure
        Me.btnServices.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnServices.ImageOffset = New System.Drawing.Point(8, 0)
        Me.btnServices.TextOffset = New System.Drawing.Point(14, 0)
        Me.btnServices.Name = "btnServices"
        Me.btnServices.Size = New System.Drawing.Size(202, 46)
        Me.btnServices.TabIndex = 8
        Me.btnServices.Text = "Services"
        '
        'btnDiscounts
        '
        Me.btnDiscounts.BackColor = System.Drawing.Color.Transparent
        Me.btnDiscounts.BorderRadius = 10
        Me.btnDiscounts.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnDiscounts.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnDiscounts.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton
        Me.btnDiscounts.CheckedState.FillColor = System.Drawing.Color.White
        Me.btnDiscounts.CheckedState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnDiscounts.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDiscounts.FillColor = System.Drawing.Color.Transparent
        Me.btnDiscounts.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.btnDiscounts.ForeColor = System.Drawing.Color.White
        Me.btnDiscounts.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnDiscounts.Location = New System.Drawing.Point(14, 404)
        Me.btnDiscounts.Image = Global.DentalClinic.My.Resources.Resources.icon_discounts_white
        Me.btnDiscounts.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_discounts_gray
        Me.btnDiscounts.CheckedState.Image = Global.DentalClinic.My.Resources.Resources.icon_discounts_azure
        Me.btnDiscounts.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnDiscounts.ImageOffset = New System.Drawing.Point(8, 0)
        Me.btnDiscounts.TextOffset = New System.Drawing.Point(14, 0)
        Me.btnDiscounts.Name = "btnDiscounts"
        Me.btnDiscounts.Size = New System.Drawing.Size(202, 46)
        Me.btnDiscounts.TabIndex = 9
        Me.btnDiscounts.Text = "Discounts"
        '
        'btnUsers
        '
        Me.btnUsers.BackColor = System.Drawing.Color.Transparent
        Me.btnUsers.BorderRadius = 10
        Me.btnUsers.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnUsers.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnUsers.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton
        Me.btnUsers.CheckedState.FillColor = System.Drawing.Color.White
        Me.btnUsers.CheckedState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnUsers.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUsers.FillColor = System.Drawing.Color.Transparent
        Me.btnUsers.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.btnUsers.ForeColor = System.Drawing.Color.White
        Me.btnUsers.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnUsers.Location = New System.Drawing.Point(14, 456)
        Me.btnUsers.Image = Global.DentalClinic.My.Resources.Resources.icon_users_white
        Me.btnUsers.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_users_gray
        Me.btnUsers.CheckedState.Image = Global.DentalClinic.My.Resources.Resources.icon_users_azure
        Me.btnUsers.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnUsers.ImageOffset = New System.Drawing.Point(8, 0)
        Me.btnUsers.TextOffset = New System.Drawing.Point(14, 0)
        Me.btnUsers.Name = "btnUsers"
        Me.btnUsers.Size = New System.Drawing.Size(202, 46)
        Me.btnUsers.TabIndex = 10
        Me.btnUsers.Text = "Users"
        '
        'pnlUser
        '
        Me.pnlUser.Controls.Add(Me.pnlAvatar)
        Me.pnlUser.Controls.Add(Me.lblUserName)
        Me.pnlUser.Controls.Add(Me.lblUserRole)
        Me.pnlUser.BackColor = System.Drawing.Color.Transparent
        Me.pnlUser.BorderRadius = 12
        Me.pnlUser.FillColor = System.Drawing.Color.White
        Me.pnlUser.Location = New System.Drawing.Point(14, 614)
        Me.pnlUser.Name = "pnlUser"
        Me.pnlUser.Size = New System.Drawing.Size(202, 76)
        Me.pnlUser.TabIndex = 11
        Me.pnlUser.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        '
        'pnlAvatar
        '
        Me.pnlAvatar.Controls.Add(Me.lblInitials)
        Me.pnlAvatar.BackColor = System.Drawing.Color.Transparent
        Me.pnlAvatar.BorderRadius = 12
        Me.pnlAvatar.FillColor = System.Drawing.Color.White
        Me.pnlAvatar.Location = New System.Drawing.Point(12, 15)
        Me.pnlAvatar.Name = "pnlAvatar"
        Me.pnlAvatar.Size = New System.Drawing.Size(46, 46)
        Me.pnlAvatar.TabIndex = 12
        Me.pnlAvatar.BorderRadius = 23
        Me.pnlAvatar.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        '
        'lblInitials
        '
        Me.lblInitials.AutoEllipsis = True
        Me.lblInitials.BackColor = System.Drawing.Color.Transparent
        Me.lblInitials.UseMnemonic = False
        Me.lblInitials.Location = New System.Drawing.Point(0, 0)
        Me.lblInitials.Name = "lblInitials"
        Me.lblInitials.Size = New System.Drawing.Size(46, 46)
        Me.lblInitials.TabIndex = 13
        Me.lblInitials.Text = "A"
        Me.lblInitials.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblInitials.ForeColor = System.Drawing.Color.White
        Me.lblInitials.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblUserName
        '
        Me.lblUserName.AutoEllipsis = True
        Me.lblUserName.BackColor = System.Drawing.Color.Transparent
        Me.lblUserName.UseMnemonic = False
        Me.lblUserName.Location = New System.Drawing.Point(64, 15)
        Me.lblUserName.Name = "lblUserName"
        Me.lblUserName.Size = New System.Drawing.Size(132, 24)
        Me.lblUserName.TabIndex = 14
        Me.lblUserName.Text = "User"
        Me.lblUserName.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.lblUserName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblUserName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblUserRole
        '
        Me.lblUserRole.AutoEllipsis = True
        Me.lblUserRole.BackColor = System.Drawing.Color.Transparent
        Me.lblUserRole.UseMnemonic = False
        Me.lblUserRole.Location = New System.Drawing.Point(64, 38)
        Me.lblUserRole.Name = "lblUserRole"
        Me.lblUserRole.Size = New System.Drawing.Size(132, 22)
        Me.lblUserRole.TabIndex = 15
        Me.lblUserRole.Text = "Role"
        Me.lblUserRole.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.lblUserRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnLogout
        '
        Me.btnLogout.BorderRadius = 8
        Me.btnLogout.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnLogout.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnLogout.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnLogout.Location = New System.Drawing.Point(14, 700)
        Me.btnLogout.Image = Global.DentalClinic.My.Resources.Resources.icon_logout_azure
        Me.btnLogout.DisabledState.Image = Global.DentalClinic.My.Resources.Resources.icon_logout_gray
        Me.btnLogout.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(202, 42)
        Me.btnLogout.TabIndex = 16
        Me.btnLogout.Text = "Log out"
        Me.btnLogout.BackColor = System.Drawing.Color.Transparent
        Me.btnLogout.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        '
        'picLogo
        '
        Me.picLogo.BackColor = System.Drawing.Color.Transparent
        Me.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picLogo.Location = New System.Drawing.Point(16, 22)
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Size = New System.Drawing.Size(44, 44)
        Me.picLogo.Image = Global.DentalClinic.My.Resources.Resources.icon_logo
        Me.picLogo.TabStop = False
        Me.pnlSide.Controls.Add(Me.picLogo)
        '
        'lblTagline
        '
        Me.lblTagline.AutoEllipsis = True
        Me.lblTagline.BackColor = System.Drawing.Color.Transparent
        Me.lblTagline.UseMnemonic = False
        Me.lblTagline.Location = New System.Drawing.Point(69, 48)
        Me.lblTagline.Name = "lblTagline"
        Me.lblTagline.Size = New System.Drawing.Size(158, 20)
        Me.lblTagline.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.lblTagline.ForeColor = System.Drawing.Color.FromArgb(CType(CType(186, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.lblTagline.Text = "Clinic management system"
        Me.pnlSide.Controls.Add(Me.lblTagline)
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1280, 760)
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.pnlSide)
        Me.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Dental Clinic"
        Me.pnlSide.ResumeLayout(False)
        Me.pnlSide.PerformLayout()
        Me.pnlUser.ResumeLayout(False)
        Me.pnlUser.PerformLayout()
        Me.pnlAvatar.ResumeLayout(False)
        Me.pnlAvatar.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlContent As System.Windows.Forms.Panel
    Friend WithEvents pnlSide As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents lblBrand As System.Windows.Forms.Label
    Friend WithEvents btnDashboard As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnQueue As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnPatients As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnBilling As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnCounter As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnTreatment As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnInventory As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnServices As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnDiscounts As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnUsers As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents pnlUser As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents pnlAvatar As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblInitials As System.Windows.Forms.Label
    Friend WithEvents lblUserName As System.Windows.Forms.Label
    Friend WithEvents lblUserRole As System.Windows.Forms.Label
    Friend WithEvents btnLogout As Guna.UI2.WinForms.Guna2Button

    Friend WithEvents picLogo As System.Windows.Forms.PictureBox

    Friend WithEvents lblTagline As System.Windows.Forms.Label

End Class
