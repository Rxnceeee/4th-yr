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
        Me.pnlHeader = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.pnlEntry = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblMode = New System.Windows.Forms.Label()
        Me.picPhoto = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.btnPhoto = New Guna.UI2.WinForms.Guna2Button()
        Me.lblName = New System.Windows.Forms.Label()
        Me.txtName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblAge = New System.Windows.Forms.Label()
        Me.numAge = New Guna.UI2.WinForms.Guna2NumericUpDown()
        Me.lblGender = New System.Windows.Forms.Label()
        Me.cboGender = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.lblAddress = New System.Windows.Forms.Label()
        Me.txtAddress = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblContact = New System.Windows.Forms.Label()
        Me.txtContact = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblCourse = New System.Windows.Forms.Label()
        Me.txtCourse = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblYear = New System.Windows.Forms.Label()
        Me.cboYear = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnRegister = New Guna.UI2.WinForms.Guna2Button()
        Me.lblList = New System.Windows.Forms.Label()
        Me.btnRefresh = New Guna.UI2.WinForms.Guna2Button()
        Me.dgvStudents = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.pnlHeader.SuspendLayout()
        Me.pnlEntry.SuspendLayout()
        CType(Me.dgvStudents, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.FillColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.pnlHeader.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1120, 64)
        Me.pnlHeader.TabIndex = 0
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 18!)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(20, 14)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.TabIndex = 1
        Me.lblTitle.Text = "Student Registration"
        '
        'pnlEntry
        '
        Me.pnlEntry.Controls.Add(Me.lblMode)
        Me.pnlEntry.Controls.Add(Me.picPhoto)
        Me.pnlEntry.Controls.Add(Me.btnPhoto)
        Me.pnlEntry.Controls.Add(Me.lblName)
        Me.pnlEntry.Controls.Add(Me.txtName)
        Me.pnlEntry.Controls.Add(Me.lblAge)
        Me.pnlEntry.Controls.Add(Me.numAge)
        Me.pnlEntry.Controls.Add(Me.lblGender)
        Me.pnlEntry.Controls.Add(Me.cboGender)
        Me.pnlEntry.Controls.Add(Me.lblAddress)
        Me.pnlEntry.Controls.Add(Me.txtAddress)
        Me.pnlEntry.Controls.Add(Me.lblContact)
        Me.pnlEntry.Controls.Add(Me.txtContact)
        Me.pnlEntry.Controls.Add(Me.lblCourse)
        Me.pnlEntry.Controls.Add(Me.txtCourse)
        Me.pnlEntry.Controls.Add(Me.lblYear)
        Me.pnlEntry.Controls.Add(Me.cboYear)
        Me.pnlEntry.Controls.Add(Me.btnRegister)
        Me.pnlEntry.BackColor = System.Drawing.Color.Transparent
        Me.pnlEntry.BorderRadius = 12
        Me.pnlEntry.FillColor = System.Drawing.Color.White
        Me.pnlEntry.Location = New System.Drawing.Point(24, 84)
        Me.pnlEntry.Name = "pnlEntry"
        Me.pnlEntry.Size = New System.Drawing.Size(320, 552)
        Me.pnlEntry.TabIndex = 2
        '
        'lblMode
        '
        Me.lblMode.AutoSize = True
        Me.lblMode.BackColor = System.Drawing.Color.Transparent
        Me.lblMode.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblMode.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblMode.Location = New System.Drawing.Point(17, 12)
        Me.lblMode.Name = "lblMode"
        Me.lblMode.TabIndex = 3
        Me.lblMode.Text = "Add a student"
        '
        'picPhoto
        '
        Me.picPhoto.BackColor = System.Drawing.Color.Transparent
        Me.picPhoto.BorderRadius = 10
        Me.picPhoto.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.picPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picPhoto.Location = New System.Drawing.Point(20, 44)
        Me.picPhoto.Name = "picPhoto"
        Me.picPhoto.Size = New System.Drawing.Size(96, 96)
        Me.picPhoto.TabIndex = 4
        '
        'btnPhoto
        '
        Me.btnPhoto.BorderRadius = 8
        Me.btnPhoto.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnPhoto.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnPhoto.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPhoto.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnPhoto.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnPhoto.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnPhoto.Location = New System.Drawing.Point(130, 74)
        Me.btnPhoto.Image = Global.StudentLAN.My.Resources.Resources.icon_camera_azure
        Me.btnPhoto.DisabledState.Image = Global.StudentLAN.My.Resources.Resources.icon_camera_gray
        Me.btnPhoto.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnPhoto.Name = "btnPhoto"
        Me.btnPhoto.Size = New System.Drawing.Size(170, 36)
        Me.btnPhoto.TabIndex = 5
        Me.btnPhoto.Text = "Choose photo"
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.BackColor = System.Drawing.Color.Transparent
        Me.lblName.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblName.Location = New System.Drawing.Point(18, 143)
        Me.lblName.Name = "lblName"
        Me.lblName.TabIndex = 6
        Me.lblName.Text = "Full name"
        '
        'txtName
        '
        Me.txtName.BorderRadius = 8
        Me.txtName.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtName.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtName.Location = New System.Drawing.Point(20, 168)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(280, 36)
        Me.txtName.TabIndex = 7
        Me.txtName.MaxLength = 100
        '
        'lblAge
        '
        Me.lblAge.AutoSize = True
        Me.lblAge.BackColor = System.Drawing.Color.Transparent
        Me.lblAge.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblAge.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblAge.Location = New System.Drawing.Point(18, 205)
        Me.lblAge.Name = "lblAge"
        Me.lblAge.TabIndex = 8
        Me.lblAge.Text = "Age"
        '
        'numAge
        '
        Me.numAge.BorderRadius = 8
        Me.numAge.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.numAge.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.numAge.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.numAge.BackColor = System.Drawing.Color.Transparent
        Me.numAge.DecimalPlaces = 2
        Me.numAge.ThousandsSeparator = True
        Me.numAge.UpDownButtonFillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.numAge.UpDownButtonForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.numAge.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.numAge.Location = New System.Drawing.Point(20, 230)
        Me.numAge.Name = "numAge"
        Me.numAge.Size = New System.Drawing.Size(110, 36)
        Me.numAge.TabIndex = 9
        Me.numAge.DecimalPlaces = 0
        Me.numAge.Maximum = New Decimal(New Integer() {120, 0, 0, 0})
        '
        'lblGender
        '
        Me.lblGender.AutoSize = True
        Me.lblGender.BackColor = System.Drawing.Color.Transparent
        Me.lblGender.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblGender.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblGender.Location = New System.Drawing.Point(138, 205)
        Me.lblGender.Name = "lblGender"
        Me.lblGender.TabIndex = 10
        Me.lblGender.Text = "Gender"
        '
        'cboGender
        '
        Me.cboGender.BorderRadius = 8
        Me.cboGender.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.cboGender.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cboGender.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.cboGender.BackColor = System.Drawing.Color.Transparent
        Me.cboGender.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboGender.ItemHeight = 30
        Me.cboGender.Location = New System.Drawing.Point(140, 230)
        Me.cboGender.Name = "cboGender"
        Me.cboGender.Size = New System.Drawing.Size(160, 36)
        Me.cboGender.TabIndex = 11
        Me.cboGender.Items.AddRange(New Object() {"Male", "Female"})
        '
        'lblAddress
        '
        Me.lblAddress.AutoSize = True
        Me.lblAddress.BackColor = System.Drawing.Color.Transparent
        Me.lblAddress.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblAddress.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblAddress.Location = New System.Drawing.Point(18, 267)
        Me.lblAddress.Name = "lblAddress"
        Me.lblAddress.TabIndex = 12
        Me.lblAddress.Text = "Address"
        '
        'txtAddress
        '
        Me.txtAddress.BorderRadius = 8
        Me.txtAddress.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtAddress.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtAddress.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtAddress.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtAddress.Location = New System.Drawing.Point(20, 292)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(280, 36)
        Me.txtAddress.TabIndex = 13
        Me.txtAddress.MaxLength = 200
        '
        'lblContact
        '
        Me.lblContact.AutoSize = True
        Me.lblContact.BackColor = System.Drawing.Color.Transparent
        Me.lblContact.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblContact.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblContact.Location = New System.Drawing.Point(18, 329)
        Me.lblContact.Name = "lblContact"
        Me.lblContact.TabIndex = 14
        Me.lblContact.Text = "Contact number"
        '
        'txtContact
        '
        Me.txtContact.BorderRadius = 8
        Me.txtContact.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtContact.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtContact.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtContact.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtContact.Location = New System.Drawing.Point(20, 354)
        Me.txtContact.Name = "txtContact"
        Me.txtContact.Size = New System.Drawing.Size(280, 36)
        Me.txtContact.TabIndex = 15
        Me.txtContact.MaxLength = 30
        '
        'lblCourse
        '
        Me.lblCourse.AutoSize = True
        Me.lblCourse.BackColor = System.Drawing.Color.Transparent
        Me.lblCourse.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblCourse.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblCourse.Location = New System.Drawing.Point(18, 391)
        Me.lblCourse.Name = "lblCourse"
        Me.lblCourse.TabIndex = 16
        Me.lblCourse.Text = "Course"
        '
        'txtCourse
        '
        Me.txtCourse.BorderRadius = 8
        Me.txtCourse.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.txtCourse.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtCourse.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.txtCourse.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.txtCourse.Location = New System.Drawing.Point(20, 416)
        Me.txtCourse.Name = "txtCourse"
        Me.txtCourse.Size = New System.Drawing.Size(150, 36)
        Me.txtCourse.TabIndex = 17
        Me.txtCourse.MaxLength = 50
        '
        'lblYear
        '
        Me.lblYear.AutoSize = True
        Me.lblYear.BackColor = System.Drawing.Color.Transparent
        Me.lblYear.Font = New System.Drawing.Font("Segoe UI", 10!)
        Me.lblYear.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(122, Byte), Integer))
        Me.lblYear.Location = New System.Drawing.Point(178, 391)
        Me.lblYear.Name = "lblYear"
        Me.lblYear.TabIndex = 18
        Me.lblYear.Text = "Year"
        '
        'cboYear
        '
        Me.cboYear.BorderRadius = 8
        Me.cboYear.BorderColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.cboYear.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cboYear.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.cboYear.BackColor = System.Drawing.Color.Transparent
        Me.cboYear.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cboYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboYear.ItemHeight = 30
        Me.cboYear.Location = New System.Drawing.Point(180, 416)
        Me.cboYear.Name = "cboYear"
        Me.cboYear.Size = New System.Drawing.Size(120, 36)
        Me.cboYear.TabIndex = 19
        Me.cboYear.Items.AddRange(New Object() {"1st year", "2nd year", "3rd year", "4th year", "5th year"})
        '
        'btnRegister
        '
        Me.btnRegister.BorderRadius = 8
        Me.btnRegister.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnRegister.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRegister.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(212, Byte), Integer))
        Me.btnRegister.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnRegister.ForeColor = System.Drawing.Color.White
        Me.btnRegister.Location = New System.Drawing.Point(20, 480)
        Me.btnRegister.Image = Global.StudentLAN.My.Resources.Resources.icon_addperson_white
        Me.btnRegister.DisabledState.Image = Global.StudentLAN.My.Resources.Resources.icon_addperson_gray
        Me.btnRegister.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnRegister.Name = "btnRegister"
        Me.btnRegister.Size = New System.Drawing.Size(280, 44)
        Me.btnRegister.TabIndex = 20
        Me.btnRegister.Text = "Register"
        '
        'lblList
        '
        Me.lblList.AutoSize = True
        Me.lblList.BackColor = System.Drawing.Color.Transparent
        Me.lblList.Font = New System.Drawing.Font("Segoe UI Semibold", 12.5!)
        Me.lblList.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.lblList.Location = New System.Drawing.Point(362, 92)
        Me.lblList.Name = "lblList"
        Me.lblList.TabIndex = 21
        Me.lblList.Text = "Students"
        '
        'btnRefresh
        '
        Me.btnRefresh.BorderRadius = 8
        Me.btnRefresh.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnRefresh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRefresh.FillColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnRefresh.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.btnRefresh.Location = New System.Drawing.Point(976, 84)
        Me.btnRefresh.Image = Global.StudentLAN.My.Resources.Resources.icon_refresh_azure
        Me.btnRefresh.DisabledState.Image = Global.StudentLAN.My.Resources.Resources.icon_refresh_gray
        Me.btnRefresh.ImageOffset = New System.Drawing.Point(-4, 0)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(120, 36)
        Me.btnRefresh.TabIndex = 22
        Me.btnRefresh.Text = "Refresh"
        '
        'dgvStudents
        '
        Me.dgvStudents.AllowUserToAddRows = False
        Me.dgvStudents.AllowUserToDeleteRows = False
        Me.dgvStudents.AllowUserToResizeRows = False
        Me.dgvStudents.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvStudents.BackgroundColor = System.Drawing.Color.White
        Me.dgvStudents.ColumnHeadersHeight = 40
        Me.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvStudents.MultiSelect = False
        Me.dgvStudents.ReadOnly = True
        Me.dgvStudents.RowHeadersVisible = False
        Me.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvStudents.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvStudents.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(196, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvStudents.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvStudents.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.dgvStudents.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!)
        Me.dgvStudents.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(7, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(133, Byte), Integer))
        Me.dgvStudents.ThemeStyle.HeaderStyle.Height = 40
        Me.dgvStudents.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvStudents.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.dgvStudents.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvStudents.ThemeStyle.RowsStyle.Height = 72
        Me.dgvStudents.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(186, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.dgvStudents.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.dgvStudents.Location = New System.Drawing.Point(364, 130)
        Me.dgvStudents.Name = "dgvStudents"
        Me.dgvStudents.Size = New System.Drawing.Size(732, 506)
        Me.dgvStudents.TabIndex = 23
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1120, 660)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlEntry)
        Me.Controls.Add(Me.lblList)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.dgvStudents)
        Me.Font = New System.Drawing.Font("Segoe UI", 9!)
        Me.Name = "Form1"
        Me.AcceptButton = Me.btnRegister
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Student Registration"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlEntry.ResumeLayout(False)
        Me.pnlEntry.PerformLayout()
        CType(Me.dgvStudents, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pnlHeader As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents pnlEntry As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblMode As System.Windows.Forms.Label
    Friend WithEvents picPhoto As Guna.UI2.WinForms.Guna2PictureBox
    Friend WithEvents btnPhoto As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents txtName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblAge As System.Windows.Forms.Label
    Friend WithEvents numAge As Guna.UI2.WinForms.Guna2NumericUpDown
    Friend WithEvents lblGender As System.Windows.Forms.Label
    Friend WithEvents cboGender As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblAddress As System.Windows.Forms.Label
    Friend WithEvents txtAddress As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblContact As System.Windows.Forms.Label
    Friend WithEvents txtContact As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblCourse As System.Windows.Forms.Label
    Friend WithEvents txtCourse As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblYear As System.Windows.Forms.Label
    Friend WithEvents cboYear As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnRegister As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblList As System.Windows.Forms.Label
    Friend WithEvents btnRefresh As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgvStudents As Guna.UI2.WinForms.Guna2DataGridView

End Class
