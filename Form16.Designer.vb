<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form16
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form16))
        TableLayoutPanel5 = New TableLayoutPanel()
        PictureBox3 = New PictureBox()
        TableLayoutPanel1 = New TableLayoutPanel()
        TableLayoutPanel3 = New TableLayoutPanel()
        Btn_DangNhap = New Krypton.Toolkit.KryptonButton()
        Btn_Thoat = New Krypton.Toolkit.KryptonButton()
        TableLayoutPanel4 = New TableLayoutPanel()
        PictureBox1 = New PictureBox()
        Text_Password = New Krypton.Toolkit.KryptonTextBox()
        TableLayoutPanel2 = New TableLayoutPanel()
        PictureBox2 = New PictureBox()
        Text_Admin = New Krypton.Toolkit.KryptonTextBox()
        Chex_HienMatKhau = New CheckBox()
        TableLayoutPanel5.SuspendLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel1.SuspendLayout()
        TableLayoutPanel3.SuspendLayout()
        TableLayoutPanel4.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel2.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' TableLayoutPanel5
        ' 
        TableLayoutPanel5.ColumnCount = 3
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32.44147F))
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 0.909090936F))
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 66.7224045F))
        TableLayoutPanel5.Controls.Add(PictureBox3, 0, 0)
        TableLayoutPanel5.Controls.Add(TableLayoutPanel1, 2, 0)
        TableLayoutPanel5.Dock = DockStyle.Fill
        TableLayoutPanel5.Location = New Point(0, 0)
        TableLayoutPanel5.Name = "TableLayoutPanel5"
        TableLayoutPanel5.RowCount = 1
        TableLayoutPanel5.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel5.Size = New Size(607, 248)
        TableLayoutPanel5.TabIndex = 12
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        PictureBox3.Image = My.Resources.Resources.PC79
        PictureBox3.Location = New Point(3, 40)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(190, 168)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 13
        PictureBox3.TabStop = False
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 1
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Controls.Add(TableLayoutPanel3, 0, 3)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel4, 0, 1)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 0, 0)
        TableLayoutPanel1.Controls.Add(Chex_HienMatKhau, 0, 2)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(204, 3)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 5
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 29.0102386F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 26.9624577F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 18.115942F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 23.3962269F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 4.15094328F))
        TableLayoutPanel1.Size = New Size(400, 242)
        TableLayoutPanel1.TabIndex = 9
        ' 
        ' TableLayoutPanel3
        ' 
        TableLayoutPanel3.ColumnCount = 2
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 49.4680862F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.5319138F))
        TableLayoutPanel3.Controls.Add(Btn_DangNhap, 1, 0)
        TableLayoutPanel3.Controls.Add(Btn_Thoat, 0, 0)
        TableLayoutPanel3.Dock = DockStyle.Fill
        TableLayoutPanel3.Location = New Point(3, 179)
        TableLayoutPanel3.Name = "TableLayoutPanel3"
        TableLayoutPanel3.RowCount = 1
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Absolute, 56F))
        TableLayoutPanel3.Size = New Size(394, 49)
        TableLayoutPanel3.TabIndex = 10
        ' 
        ' Btn_DangNhap
        ' 
        Btn_DangNhap.Anchor = AnchorStyles.None
        Btn_DangNhap.CornerRoundingRadius = -1F
        Btn_DangNhap.Location = New Point(228, 9)
        Btn_DangNhap.Name = "Btn_DangNhap"
        Btn_DangNhap.Size = New Size(132, 31)
        Btn_DangNhap.TabIndex = 6
        Btn_DangNhap.Values.Text = "Đăng nhập"
        ' 
        ' Btn_Thoat
        ' 
        Btn_Thoat.Anchor = AnchorStyles.None
        Btn_Thoat.CornerRoundingRadius = -1F
        Btn_Thoat.Location = New Point(34, 9)
        Btn_Thoat.Name = "Btn_Thoat"
        Btn_Thoat.Size = New Size(126, 31)
        Btn_Thoat.TabIndex = 7
        Btn_Thoat.Values.Text = "Thoát"
        ' 
        ' TableLayoutPanel4
        ' 
        TableLayoutPanel4.ColumnCount = 3
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 68.3417053F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 6.78392F))
        TableLayoutPanel4.Controls.Add(PictureBox1, 0, 0)
        TableLayoutPanel4.Controls.Add(Text_Password, 1, 0)
        TableLayoutPanel4.Dock = DockStyle.Fill
        TableLayoutPanel4.Location = New Point(3, 72)
        TableLayoutPanel4.Name = "TableLayoutPanel4"
        TableLayoutPanel4.RowCount = 1
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel4.Size = New Size(394, 58)
        TableLayoutPanel4.TabIndex = 11
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Anchor = AnchorStyles.None
        PictureBox1.Image = My.Resources.Resources.pass_removebg_preview4
        PictureBox1.Location = New Point(12, 6)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(74, 46)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' Text_Password
        ' 
        Text_Password.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Text_Password.Location = New Point(101, 14)
        Text_Password.Name = "Text_Password"
        Text_Password.Size = New Size(262, 29)
        Text_Password.TabIndex = 1
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 3
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 68.3417053F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 6.78392F))
        TableLayoutPanel2.Controls.Add(PictureBox2, 0, 0)
        TableLayoutPanel2.Controls.Add(Text_Admin, 1, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(3, 3)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 1
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.Size = New Size(394, 63)
        TableLayoutPanel2.TabIndex = 0
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Anchor = AnchorStyles.None
        PictureBox2.Image = My.Resources.Resources.ICON_ADMIN_removebg_preview2
        PictureBox2.Location = New Point(11, 6)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(75, 51)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 1
        PictureBox2.TabStop = False
        ' 
        ' Text_Admin
        ' 
        Text_Admin.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Text_Admin.Location = New Point(101, 17)
        Text_Admin.Name = "Text_Admin"
        Text_Admin.Size = New Size(262, 29)
        Text_Admin.TabIndex = 2
        ' 
        ' Chex_HienMatKhau
        ' 
        Chex_HienMatKhau.Anchor = AnchorStyles.None
        Chex_HienMatKhau.AutoSize = True
        Chex_HienMatKhau.Font = New Font("Segoe UI", 9.216F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Chex_HienMatKhau.ForeColor = Color.Red
        Chex_HienMatKhau.Location = New Point(128, 142)
        Chex_HienMatKhau.Name = "Chex_HienMatKhau"
        Chex_HienMatKhau.Size = New Size(143, 25)
        Chex_HienMatKhau.TabIndex = 4
        Chex_HienMatKhau.Text = "Hiện mật khẩu"
        Chex_HienMatKhau.UseVisualStyleBackColor = True
        ' 
        ' Form20
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(607, 248)
        Controls.Add(TableLayoutPanel5)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form20"
        Text = "Khai báo quyền admin để xóa nhật ký"
        TableLayoutPanel5.ResumeLayout(False)
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        TableLayoutPanel3.ResumeLayout(False)
        TableLayoutPanel4.ResumeLayout(False)
        TableLayoutPanel4.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel2.ResumeLayout(False)
        TableLayoutPanel2.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents TableLayoutPanel5 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Chex_HienMatKhau As CheckBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents Btn_DangNhap As Krypton.Toolkit.KryptonButton
    Friend WithEvents Btn_Thoat As Krypton.Toolkit.KryptonButton
    Friend WithEvents Text_Password As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents Text_Admin As Krypton.Toolkit.KryptonTextBox
End Class
