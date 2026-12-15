<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        TableLayoutPanel5 = New TableLayoutPanel()
        TableLayoutPanel1 = New TableLayoutPanel()
        TableLayoutPanel3 = New TableLayoutPanel()
        Btn_DangNhap = New Krypton.Toolkit.KryptonButton()
        Btn_Thoat = New Krypton.Toolkit.KryptonButton()
        TableLayoutPanel4 = New TableLayoutPanel()
        PictureBox3 = New PictureBox()
        Text_Password = New Krypton.Toolkit.KryptonTextBox()
        TableLayoutPanel2 = New TableLayoutPanel()
        PictureBox2 = New PictureBox()
        Text_Admin = New Krypton.Toolkit.KryptonTextBox()
        Check_Pass = New CheckBox()
        TableLayoutPanel6 = New TableLayoutPanel()
        LinkLabel_QuenMatKhau = New LinkLabel()
        LinkLabel1_DangKyTaiKhoanMoi = New LinkLabel()
        PictureBox1 = New PictureBox()
        TableLayoutPanel5.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        TableLayoutPanel3.SuspendLayout()
        TableLayoutPanel4.SuspendLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel2.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel6.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' TableLayoutPanel5
        ' 
        TableLayoutPanel5.ColumnCount = 3
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 27.18601F))
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 0.909090936F))
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 72.01908F))
        TableLayoutPanel5.Controls.Add(TableLayoutPanel1, 2, 0)
        TableLayoutPanel5.Controls.Add(TableLayoutPanel6, 0, 0)
        TableLayoutPanel5.Dock = DockStyle.Fill
        TableLayoutPanel5.Location = New Point(0, 0)
        TableLayoutPanel5.Name = "TableLayoutPanel5"
        TableLayoutPanel5.RowCount = 1
        TableLayoutPanel5.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel5.Size = New Size(630, 256)
        TableLayoutPanel5.TabIndex = 11
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 1
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Controls.Add(TableLayoutPanel3, 0, 3)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel4, 0, 1)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 0, 0)
        TableLayoutPanel1.Controls.Add(Check_Pass, 0, 2)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(179, 3)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 5
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 29.0102386F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 25.0825081F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 19.1056919F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 25.2032528F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 3.25203252F))
        TableLayoutPanel1.Size = New Size(448, 250)
        TableLayoutPanel1.TabIndex = 9
        ' 
        ' TableLayoutPanel3
        ' 
        TableLayoutPanel3.ColumnCount = 3
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 48.97959F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 2.04081631F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 48.97959F))
        TableLayoutPanel3.Controls.Add(Btn_DangNhap, 2, 0)
        TableLayoutPanel3.Controls.Add(Btn_Thoat, 0, 0)
        TableLayoutPanel3.Dock = DockStyle.Fill
        TableLayoutPanel3.Location = New Point(3, 181)
        TableLayoutPanel3.Name = "TableLayoutPanel3"
        TableLayoutPanel3.RowCount = 1
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel3.Size = New Size(442, 55)
        TableLayoutPanel3.TabIndex = 10
        ' 
        ' Btn_DangNhap
        ' 
        Btn_DangNhap.Anchor = AnchorStyles.None
        Btn_DangNhap.CornerRoundingRadius = -1F
        Btn_DangNhap.Location = New Point(259, 9)
        Btn_DangNhap.Name = "Btn_DangNhap"
        Btn_DangNhap.Size = New Size(148, 36)
        Btn_DangNhap.TabIndex = 3
        Btn_DangNhap.Values.Text = "Đăng nhập"
        ' 
        ' Btn_Thoat
        ' 
        Btn_Thoat.Anchor = AnchorStyles.None
        Btn_Thoat.CornerRoundingRadius = -1F
        Btn_Thoat.Location = New Point(34, 9)
        Btn_Thoat.Name = "Btn_Thoat"
        Btn_Thoat.Size = New Size(148, 36)
        Btn_Thoat.TabIndex = 4
        Btn_Thoat.Values.Text = "Thoát"
        ' 
        ' TableLayoutPanel4
        ' 
        TableLayoutPanel4.ColumnCount = 3
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 68.8588F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 6.189555F))
        TableLayoutPanel4.Controls.Add(PictureBox3, 0, 0)
        TableLayoutPanel4.Controls.Add(Text_Password, 1, 0)
        TableLayoutPanel4.Dock = DockStyle.Fill
        TableLayoutPanel4.Location = New Point(3, 74)
        TableLayoutPanel4.Name = "TableLayoutPanel4"
        TableLayoutPanel4.RowCount = 1
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel4.Size = New Size(442, 55)
        TableLayoutPanel4.TabIndex = 11
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Dock = DockStyle.Fill
        PictureBox3.Image = My.Resources.Resources.PC742
        PictureBox3.Location = New Point(3, 3)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(104, 49)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 10
        PictureBox3.TabStop = False
        ' 
        ' Text_Password
        ' 
        Text_Password.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Text_Password.Location = New Point(113, 13)
        Text_Password.Name = "Text_Password"
        Text_Password.Size = New Size(298, 29)
        Text_Password.TabIndex = 1
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 3
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 68.8588F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 6.189555F))
        TableLayoutPanel2.Controls.Add(PictureBox2, 0, 0)
        TableLayoutPanel2.Controls.Add(Text_Admin, 1, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(3, 3)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 1
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.Size = New Size(442, 65)
        TableLayoutPanel2.TabIndex = 0
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Anchor = AnchorStyles.None
        PictureBox2.Image = My.Resources.Resources.PC641
        PictureBox2.Location = New Point(19, 10)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(71, 45)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 1
        PictureBox2.TabStop = False
        ' 
        ' Text_Admin
        ' 
        Text_Admin.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Text_Admin.Location = New Point(113, 18)
        Text_Admin.Name = "Text_Admin"
        Text_Admin.Size = New Size(298, 29)
        Text_Admin.TabIndex = 0
        ' 
        ' Check_Pass
        ' 
        Check_Pass.Anchor = AnchorStyles.None
        Check_Pass.AutoSize = True
        Check_Pass.Font = New Font("Segoe UI Semibold", 9.792F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Check_Pass.ForeColor = Color.Red
        Check_Pass.Location = New Point(149, 141)
        Check_Pass.Name = "Check_Pass"
        Check_Pass.Size = New Size(149, 27)
        Check_Pass.TabIndex = 2
        Check_Pass.Text = "Hiện mật khẩu"
        Check_Pass.UseVisualStyleBackColor = True
        ' 
        ' TableLayoutPanel6
        ' 
        TableLayoutPanel6.ColumnCount = 1
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel6.Controls.Add(LinkLabel_QuenMatKhau, 0, 2)
        TableLayoutPanel6.Controls.Add(LinkLabel1_DangKyTaiKhoanMoi, 0, 1)
        TableLayoutPanel6.Controls.Add(PictureBox1, 0, 0)
        TableLayoutPanel6.Dock = DockStyle.Fill
        TableLayoutPanel6.Location = New Point(3, 3)
        TableLayoutPanel6.Name = "TableLayoutPanel6"
        TableLayoutPanel6.RowCount = 3
        TableLayoutPanel6.RowStyles.Add(New RowStyle(SizeType.Percent, 75.2809F))
        TableLayoutPanel6.RowStyles.Add(New RowStyle(SizeType.Percent, 14.23221F))
        TableLayoutPanel6.RowStyles.Add(New RowStyle(SizeType.Percent, 10.2310228F))
        TableLayoutPanel6.Size = New Size(165, 250)
        TableLayoutPanel6.TabIndex = 10
        ' 
        ' LinkLabel_QuenMatKhau
        ' 
        LinkLabel_QuenMatKhau.Anchor = AnchorStyles.None
        LinkLabel_QuenMatKhau.AutoSize = True
        LinkLabel_QuenMatKhau.Font = New Font("Segoe UI", 8.064F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        LinkLabel_QuenMatKhau.Location = New Point(29, 227)
        LinkLabel_QuenMatKhau.Name = "LinkLabel_QuenMatKhau"
        LinkLabel_QuenMatKhau.Size = New Size(107, 19)
        LinkLabel_QuenMatKhau.TabIndex = 1
        LinkLabel_QuenMatKhau.TabStop = True
        LinkLabel_QuenMatKhau.Text = "Quên mật khẩu"
        ' 
        ' LinkLabel1_DangKyTaiKhoanMoi
        ' 
        LinkLabel1_DangKyTaiKhoanMoi.Anchor = AnchorStyles.None
        LinkLabel1_DangKyTaiKhoanMoi.AutoSize = True
        LinkLabel1_DangKyTaiKhoanMoi.Font = New Font("Segoe UI", 8.064F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        LinkLabel1_DangKyTaiKhoanMoi.Location = New Point(6, 196)
        LinkLabel1_DangKyTaiKhoanMoi.Name = "LinkLabel1_DangKyTaiKhoanMoi"
        LinkLabel1_DangKyTaiKhoanMoi.Size = New Size(153, 19)
        LinkLabel1_DangKyTaiKhoanMoi.TabIndex = 0
        LinkLabel1_DangKyTaiKhoanMoi.TabStop = True
        LinkLabel1_DangKyTaiKhoanMoi.Text = "Đăng ký tài khoản mới"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Anchor = AnchorStyles.None
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(10, 31)
        PictureBox1.Margin = New Padding(4)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(144, 125)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(630, 256)
        Controls.Add(TableLayoutPanel5)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form1"
        Text = "Đăng nhập Phần mềm quản lý văn bản"
        TableLayoutPanel5.ResumeLayout(False)
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        TableLayoutPanel3.ResumeLayout(False)
        TableLayoutPanel4.ResumeLayout(False)
        TableLayoutPanel4.PerformLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel2.ResumeLayout(False)
        TableLayoutPanel2.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel6.ResumeLayout(False)
        TableLayoutPanel6.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Check_Pass As CheckBox
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents LinkLabel1_DangKyTaiKhoanMoi As LinkLabel
    Friend WithEvents TableLayoutPanel5 As TableLayoutPanel
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents TableLayoutPanel6 As TableLayoutPanel
    Friend WithEvents LinkLabel_QuenMatKhau As LinkLabel
    Friend WithEvents Btn_DangNhap As Krypton.Toolkit.KryptonButton
    Friend WithEvents Btn_Thoat As Krypton.Toolkit.KryptonButton
    Friend WithEvents Text_Password As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents Text_Admin As Krypton.Toolkit.KryptonTextBox

End Class
