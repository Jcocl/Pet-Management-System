<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.pnlControlContainer = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.picbxExit = New System.Windows.Forms.PictureBox()
        Me.btnLogin = New System.Windows.Forms.Button()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.pnlPassword = New System.Windows.Forms.Panel()
        Me.lblUsername = New System.Windows.Forms.Label()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.pnlUsername = New System.Windows.Forms.Panel()
        Me.LinkLabel1 = New System.Windows.Forms.LinkLabel()
        Me.llChangePassword = New System.Windows.Forms.LinkLabel()
        Me.pnlLoginContainer = New System.Windows.Forms.Panel()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.pnlChangePassword = New System.Windows.Forms.Panel()
        Me.pnlContainerCP = New System.Windows.Forms.Panel()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.txtConfirmNewPassCP = New System.Windows.Forms.TextBox()
        Me.LinkLabel3 = New System.Windows.Forms.LinkLabel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.txtNewPassOP = New System.Windows.Forms.TextBox()
        Me.txtMasterKey = New System.Windows.Forms.TextBox()
        Me.btnSubmit = New System.Windows.Forms.Button()
        Me.pnlControlContainer.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picbxExit, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlLoginContainer.SuspendLayout()
        Me.pnlChangePassword.SuspendLayout()
        Me.pnlContainerCP.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlControlContainer
        '
        Me.pnlControlContainer.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.pnlControlContainer.Controls.Add(Me.PictureBox1)
        Me.pnlControlContainer.Controls.Add(Me.Label1)
        Me.pnlControlContainer.Controls.Add(Me.picbxExit)
        Me.pnlControlContainer.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlControlContainer.Location = New System.Drawing.Point(0, 0)
        Me.pnlControlContainer.Name = "pnlControlContainer"
        Me.pnlControlContainer.Size = New System.Drawing.Size(742, 24)
        Me.pnlControlContainer.TabIndex = 6
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.NOMVC.My.Resources.Resources.security
        Me.PictureBox1.Image = Global.NOMVC.My.Resources.Resources.administrator_24
        Me.PictureBox1.Location = New System.Drawing.Point(7, 2)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(16, 20)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 7
        Me.PictureBox1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(27, 5)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(74, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Login System"
        '
        'picbxExit
        '
        Me.picbxExit.Image = Global.NOMVC.My.Resources.Resources.Close_256
        Me.picbxExit.Location = New System.Drawing.Point(720, 5)
        Me.picbxExit.Name = "picbxExit"
        Me.picbxExit.Size = New System.Drawing.Size(15, 15)
        Me.picbxExit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picbxExit.TabIndex = 0
        Me.picbxExit.TabStop = False
        '
        'btnLogin
        '
        Me.btnLogin.BackColor = System.Drawing.Color.FromArgb(CType(CType(73, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(106, Byte), Integer))
        Me.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogin.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.btnLogin.Location = New System.Drawing.Point(91, 181)
        Me.btnLogin.Name = "btnLogin"
        Me.btnLogin.Size = New System.Drawing.Size(127, 42)
        Me.btnLogin.TabIndex = 2
        Me.btnLogin.Text = "Login"
        Me.btnLogin.UseVisualStyleBackColor = False
        '
        'txtUsername
        '
        Me.txtUsername.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtUsername.Location = New System.Drawing.Point(34, 57)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(226, 18)
        Me.txtUsername.TabIndex = 3
        '
        'txtPassword
        '
        Me.txtPassword.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPassword.Location = New System.Drawing.Point(34, 125)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassword.Size = New System.Drawing.Size(226, 18)
        Me.txtPassword.TabIndex = 4
        Me.txtPassword.UseSystemPasswordChar = True
        '
        'pnlPassword
        '
        Me.pnlPassword.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.pnlPassword.Location = New System.Drawing.Point(34, 145)
        Me.pnlPassword.Name = "pnlPassword"
        Me.pnlPassword.Size = New System.Drawing.Size(226, 1)
        Me.pnlPassword.TabIndex = 6
        '
        'lblUsername
        '
        Me.lblUsername.AutoSize = True
        Me.lblUsername.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.lblUsername.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUsername.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblUsername.Location = New System.Drawing.Point(31, 36)
        Me.lblUsername.Name = "lblUsername"
        Me.lblUsername.Size = New System.Drawing.Size(58, 13)
        Me.lblUsername.TabIndex = 3
        Me.lblUsername.Text = "Username"
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.lblPassword.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblPassword.Location = New System.Drawing.Point(31, 103)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(56, 13)
        Me.lblPassword.TabIndex = 4
        Me.lblPassword.Text = "Password"
        '
        'pnlUsername
        '
        Me.pnlUsername.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.pnlUsername.Location = New System.Drawing.Point(34, 77)
        Me.pnlUsername.Name = "pnlUsername"
        Me.pnlUsername.Size = New System.Drawing.Size(226, 1)
        Me.pnlUsername.TabIndex = 7
        '
        'LinkLabel1
        '
        Me.LinkLabel1.AutoSize = True
        Me.LinkLabel1.Location = New System.Drawing.Point(118, 240)
        Me.LinkLabel1.Name = "LinkLabel1"
        Me.LinkLabel1.Size = New System.Drawing.Size(0, 13)
        Me.LinkLabel1.TabIndex = 10
        '
        'llChangePassword
        '
        Me.llChangePassword.AutoSize = True
        Me.llChangePassword.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.llChangePassword.LinkColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.llChangePassword.Location = New System.Drawing.Point(105, 240)
        Me.llChangePassword.Name = "llChangePassword"
        Me.llChangePassword.Size = New System.Drawing.Size(100, 13)
        Me.llChangePassword.TabIndex = 11
        Me.llChangePassword.TabStop = True
        Me.llChangePassword.Text = "Change password"
        '
        'pnlLoginContainer
        '
        Me.pnlLoginContainer.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.pnlLoginContainer.Controls.Add(Me.llChangePassword)
        Me.pnlLoginContainer.Controls.Add(Me.LinkLabel1)
        Me.pnlLoginContainer.Controls.Add(Me.pnlUsername)
        Me.pnlLoginContainer.Controls.Add(Me.lblPassword)
        Me.pnlLoginContainer.Controls.Add(Me.lblUsername)
        Me.pnlLoginContainer.Controls.Add(Me.pnlPassword)
        Me.pnlLoginContainer.Controls.Add(Me.txtPassword)
        Me.pnlLoginContainer.Controls.Add(Me.txtUsername)
        Me.pnlLoginContainer.Controls.Add(Me.btnLogin)
        Me.pnlLoginContainer.Location = New System.Drawing.Point(118, 88)
        Me.pnlLoginContainer.Name = "pnlLoginContainer"
        Me.pnlLoginContainer.Size = New System.Drawing.Size(290, 312)
        Me.pnlLoginContainer.TabIndex = 5
        '
        'btnExit
        '
        Me.btnExit.BackColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.btnExit.FlatAppearance.BorderSize = 0
        Me.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExit.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.ForeColor = System.Drawing.SystemColors.ControlLight
        Me.btnExit.Location = New System.Drawing.Point(12, 37)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(67, 25)
        Me.btnExit.TabIndex = 10
        Me.btnExit.Text = "Exit"
        Me.btnExit.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'pnlChangePassword
        '
        Me.pnlChangePassword.BackColor = System.Drawing.Color.FromArgb(CType(CType(73, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(106, Byte), Integer))
        Me.pnlChangePassword.BackgroundImage = Global.NOMVC.My.Resources.Resources.Change_Passwor1
        Me.pnlChangePassword.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pnlChangePassword.Controls.Add(Me.pnlContainerCP)
        Me.pnlChangePassword.Controls.Add(Me.btnExit)
        Me.pnlChangePassword.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlChangePassword.Location = New System.Drawing.Point(0, 0)
        Me.pnlChangePassword.Name = "pnlChangePassword"
        Me.pnlChangePassword.Size = New System.Drawing.Size(742, 449)
        Me.pnlChangePassword.TabIndex = 7
        Me.pnlChangePassword.Visible = False
        '
        'pnlContainerCP
        '
        Me.pnlContainerCP.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.pnlContainerCP.Controls.Add(Me.Label8)
        Me.pnlContainerCP.Controls.Add(Me.Panel5)
        Me.pnlContainerCP.Controls.Add(Me.txtConfirmNewPassCP)
        Me.pnlContainerCP.Controls.Add(Me.LinkLabel3)
        Me.pnlContainerCP.Controls.Add(Me.Panel3)
        Me.pnlContainerCP.Controls.Add(Me.Label2)
        Me.pnlContainerCP.Controls.Add(Me.Label3)
        Me.pnlContainerCP.Controls.Add(Me.Panel4)
        Me.pnlContainerCP.Controls.Add(Me.txtNewPassOP)
        Me.pnlContainerCP.Controls.Add(Me.txtMasterKey)
        Me.pnlContainerCP.Controls.Add(Me.btnSubmit)
        Me.pnlContainerCP.Location = New System.Drawing.Point(230, 103)
        Me.pnlContainerCP.Name = "pnlContainerCP"
        Me.pnlContainerCP.Size = New System.Drawing.Size(290, 312)
        Me.pnlContainerCP.TabIndex = 12
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.Label8.Location = New System.Drawing.Point(27, 133)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(126, 13)
        Me.Label8.TabIndex = 12
        Me.Label8.Text = "Confirm New Password"
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.Panel5.Location = New System.Drawing.Point(30, 175)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(226, 1)
        Me.Panel5.TabIndex = 14
        '
        'txtConfirmNewPassCP
        '
        Me.txtConfirmNewPassCP.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.txtConfirmNewPassCP.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtConfirmNewPassCP.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfirmNewPassCP.Location = New System.Drawing.Point(30, 155)
        Me.txtConfirmNewPassCP.Name = "txtConfirmNewPassCP"
        Me.txtConfirmNewPassCP.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtConfirmNewPassCP.Size = New System.Drawing.Size(226, 18)
        Me.txtConfirmNewPassCP.TabIndex = 13
        Me.txtConfirmNewPassCP.UseSystemPasswordChar = True
        '
        'LinkLabel3
        '
        Me.LinkLabel3.AutoSize = True
        Me.LinkLabel3.Location = New System.Drawing.Point(118, 240)
        Me.LinkLabel3.Name = "LinkLabel3"
        Me.LinkLabel3.Size = New System.Drawing.Size(0, 13)
        Me.LinkLabel3.TabIndex = 10
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.Panel3.Location = New System.Drawing.Point(30, 56)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(226, 1)
        Me.Panel3.TabIndex = 7
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(27, 77)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(82, 13)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "New Password"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(27, 20)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(114, 13)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Master Key Password"
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.Panel4.Location = New System.Drawing.Point(30, 116)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(226, 1)
        Me.Panel4.TabIndex = 6
        '
        'txtNewPassOP
        '
        Me.txtNewPassOP.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.txtNewPassOP.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtNewPassOP.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNewPassOP.Location = New System.Drawing.Point(30, 96)
        Me.txtNewPassOP.Name = "txtNewPassOP"
        Me.txtNewPassOP.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtNewPassOP.Size = New System.Drawing.Size(226, 18)
        Me.txtNewPassOP.TabIndex = 4
        Me.txtNewPassOP.UseSystemPasswordChar = True
        '
        'txtMasterKey
        '
        Me.txtMasterKey.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.txtMasterKey.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtMasterKey.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtMasterKey.Location = New System.Drawing.Point(30, 36)
        Me.txtMasterKey.Name = "txtMasterKey"
        Me.txtMasterKey.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtMasterKey.Size = New System.Drawing.Size(226, 18)
        Me.txtMasterKey.TabIndex = 3
        Me.txtMasterKey.UseSystemPasswordChar = True
        '
        'btnSubmit
        '
        Me.btnSubmit.BackColor = System.Drawing.Color.FromArgb(CType(CType(73, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(106, Byte), Integer))
        Me.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSubmit.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSubmit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.btnSubmit.Location = New System.Drawing.Point(81, 211)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(127, 42)
        Me.btnSubmit.TabIndex = 2
        Me.btnSubmit.Text = "Change Password"
        Me.btnSubmit.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.ClientSize = New System.Drawing.Size(742, 449)
        Me.Controls.Add(Me.pnlLoginContainer)
        Me.Controls.Add(Me.pnlControlContainer)
        Me.Controls.Add(Me.pnlChangePassword)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form1"
        Me.pnlControlContainer.ResumeLayout(False)
        Me.pnlControlContainer.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picbxExit, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlLoginContainer.ResumeLayout(False)
        Me.pnlLoginContainer.PerformLayout()
        Me.pnlChangePassword.ResumeLayout(False)
        Me.pnlContainerCP.ResumeLayout(False)
        Me.pnlContainerCP.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlControlContainer As Panel
    Friend WithEvents picbxExit As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents pnlPassword As Panel
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents pnlUsername As Panel
    Friend WithEvents LinkLabel1 As LinkLabel
    Friend WithEvents llChangePassword As LinkLabel
    Friend WithEvents pnlLoginContainer As Panel
    Friend WithEvents btnExit As Button
    Friend WithEvents pnlChangePassword As Panel
    Friend WithEvents pnlContainerCP As Panel
    Friend WithEvents Label8 As Label
    Friend WithEvents Panel5 As Panel
    Friend WithEvents txtConfirmNewPassCP As TextBox
    Friend WithEvents LinkLabel3 As LinkLabel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents txtNewPassOP As TextBox
    Friend WithEvents txtMasterKey As TextBox
    Friend WithEvents btnSubmit As Button
End Class
