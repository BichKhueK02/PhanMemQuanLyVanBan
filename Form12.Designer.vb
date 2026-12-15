<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form12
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form12))
        TableLayoutPanel1 = New TableLayoutPanel()
        TableLayoutPanel3 = New TableLayoutPanel()
        Label4 = New Label()
        Text_TaiKhoan = New Krypton.Toolkit.KryptonTextBox()
        TableLayoutPanel4 = New TableLayoutPanel()
        Label3 = New Label()
        Text_MatKhau = New Krypton.Toolkit.KryptonTextBox()
        CheckBox1 = New CheckBox()
        TableLayoutPanel7 = New TableLayoutPanel()
        Btn_DangNhap = New Krypton.Toolkit.KryptonButton()
        Btn_Thoat = New Krypton.Toolkit.KryptonButton()
        TableLayoutPanel2 = New TableLayoutPanel()
        PictureBox1 = New PictureBox()
        TableLayoutPanel1.SuspendLayout()
        TableLayoutPanel3.SuspendLayout()
        TableLayoutPanel4.SuspendLayout()
        TableLayoutPanel7.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 1
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Controls.Add(TableLayoutPanel3, 0, 0)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel4, 0, 1)
        TableLayoutPanel1.Controls.Add(CheckBox1, 0, 2)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel7, 0, 3)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(190, 3)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 4
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 28.2322826F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 28.2322826F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 18.4015713F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 25.1338577F))
        TableLayoutPanel1.Size = New Size(424, 240)
        TableLayoutPanel1.TabIndex = 20
        ' 
        ' TableLayoutPanel3
        ' 
        TableLayoutPanel3.ColumnCount = 3
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 28.6343613F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 71.36564F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20F))
        TableLayoutPanel3.Controls.Add(Label4, 0, 0)
        TableLayoutPanel3.Controls.Add(Text_TaiKhoan, 1, 0)
        TableLayoutPanel3.Dock = DockStyle.Fill
        TableLayoutPanel3.Location = New Point(3, 3)
        TableLayoutPanel3.Name = "TableLayoutPanel3"
        TableLayoutPanel3.RowCount = 1
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel3.Size = New Size(418, 61)
        TableLayoutPanel3.TabIndex = 0
        ' 
        ' Label4
        ' 
        Label4.Anchor = AnchorStyles.Right
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12.096F)
        Label4.ForeColor = Color.Blue
        Label4.Location = New Point(9, 15)
        Label4.Name = "Label4"
        Label4.Size = New Size(101, 30)
        Label4.TabIndex = 3
        Label4.Text = "Tài khoản"
        ' 
        ' Text_TaiKhoan
        ' 
        Text_TaiKhoan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Text_TaiKhoan.Location = New Point(116, 16)
        Text_TaiKhoan.Name = "Text_TaiKhoan"
        Text_TaiKhoan.Size = New Size(278, 29)
        Text_TaiKhoan.TabIndex = 4
        ' 
        ' TableLayoutPanel4
        ' 
        TableLayoutPanel4.ColumnCount = 3
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 28.6343613F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 71.36564F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20F))
        TableLayoutPanel4.Controls.Add(Label3, 0, 0)
        TableLayoutPanel4.Controls.Add(Text_MatKhau, 1, 0)
        TableLayoutPanel4.Dock = DockStyle.Fill
        TableLayoutPanel4.Location = New Point(3, 70)
        TableLayoutPanel4.Name = "TableLayoutPanel4"
        TableLayoutPanel4.RowCount = 1
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel4.Size = New Size(418, 61)
        TableLayoutPanel4.TabIndex = 1
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Right
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12.096F)
        Label3.ForeColor = Color.Blue
        Label3.Location = New Point(9, 15)
        Label3.Name = "Label3"
        Label3.Size = New Size(101, 30)
        Label3.TabIndex = 2
        Label3.Text = "Mật khẩu"
        ' 
        ' Text_MatKhau
        ' 
        Text_MatKhau.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Text_MatKhau.Location = New Point(116, 16)
        Text_MatKhau.Name = "Text_MatKhau"
        Text_MatKhau.Size = New Size(278, 29)
        Text_MatKhau.TabIndex = 3
        ' 
        ' CheckBox1
        ' 
        CheckBox1.Anchor = AnchorStyles.None
        CheckBox1.AutoSize = True
        CheckBox1.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        CheckBox1.ForeColor = Color.Red
        CheckBox1.Location = New Point(131, 141)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(162, 29)
        CheckBox1.TabIndex = 18
        CheckBox1.Text = "Hiện mật khẩu"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' TableLayoutPanel7
        ' 
        TableLayoutPanel7.ColumnCount = 2
        TableLayoutPanel7.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel7.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel7.Controls.Add(Btn_DangNhap, 1, 0)
        TableLayoutPanel7.Controls.Add(Btn_Thoat, 0, 0)
        TableLayoutPanel7.Dock = DockStyle.Fill
        TableLayoutPanel7.Location = New Point(3, 181)
        TableLayoutPanel7.Name = "TableLayoutPanel7"
        TableLayoutPanel7.RowCount = 1
        TableLayoutPanel7.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel7.Size = New Size(418, 56)
        TableLayoutPanel7.TabIndex = 4
        ' 
        ' Btn_DangNhap
        ' 
        Btn_DangNhap.Anchor = AnchorStyles.None
        Btn_DangNhap.CornerRoundingRadius = -1F
        Btn_DangNhap.Location = New Point(257, 14)
        Btn_DangNhap.Name = "Btn_DangNhap"
        Btn_DangNhap.Size = New Size(113, 28)
        Btn_DangNhap.TabIndex = 11
        Btn_DangNhap.Values.Text = "Xác thực"
        ' 
        ' Btn_Thoat
        ' 
        Btn_Thoat.Anchor = AnchorStyles.None
        Btn_Thoat.CornerRoundingRadius = -1F
        Btn_Thoat.Location = New Point(48, 14)
        Btn_Thoat.Name = "Btn_Thoat"
        Btn_Thoat.Size = New Size(113, 28)
        Btn_Thoat.TabIndex = 12
        Btn_Thoat.Values.Text = "Thoát"
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 2
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 30.32787F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 69.6721344F))
        TableLayoutPanel2.Controls.Add(TableLayoutPanel1, 1, 0)
        TableLayoutPanel2.Controls.Add(PictureBox1, 0, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(0, 0)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 1
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel2.Size = New Size(617, 246)
        TableLayoutPanel2.TabIndex = 21
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Anchor = AnchorStyles.None
        PictureBox1.Image = My.Resources.Resources.PC47
        PictureBox1.Location = New Point(3, 39)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(181, 167)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 21
        PictureBox1.TabStop = False
        ' 
        ' Form12
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(617, 246)
        Controls.Add(TableLayoutPanel2)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form12"
        Text = "Xác thực quyền admin khôi phục cài đặt gốc"
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        TableLayoutPanel3.ResumeLayout(False)
        TableLayoutPanel3.PerformLayout()
        TableLayoutPanel4.ResumeLayout(False)
        TableLayoutPanel4.PerformLayout()
        TableLayoutPanel7.ResumeLayout(False)
        TableLayoutPanel2.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents Label4 As Label
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents Label3 As Label
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents TableLayoutPanel7 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Btn_DangNhap As Krypton.Toolkit.KryptonButton
    Friend WithEvents Btn_Thoat As Krypton.Toolkit.KryptonButton
    Friend WithEvents Text_TaiKhoan As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents Text_MatKhau As Krypton.Toolkit.KryptonTextBox
End Class
