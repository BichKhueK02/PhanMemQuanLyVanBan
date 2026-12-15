<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form8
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form8))
        TableLayoutPanel7 = New TableLayoutPanel()
        Btn_LuuMatKhauMoi = New Krypton.Toolkit.KryptonButton()
        Btn_Thoat = New Krypton.Toolkit.KryptonButton()
        CheckBox1 = New CheckBox()
        TableLayoutPanel5 = New TableLayoutPanel()
        Text_NhapLaiMatKhau = New Krypton.Toolkit.KryptonTextBox()
        Label5 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        TableLayoutPanel1 = New TableLayoutPanel()
        TableLayoutPanel9 = New TableLayoutPanel()
        ComboBox2_CauHoi2 = New ComboBox()
        Label7 = New Label()
        TableLayoutPanel6 = New TableLayoutPanel()
        TextBox1_CauTraLoi1 = New Krypton.Toolkit.KryptonTextBox()
        ComboBox1_CauHoi1 = New ComboBox()
        Label6 = New Label()
        TableLayoutPanel2 = New TableLayoutPanel()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        TableLayoutPanel8 = New TableLayoutPanel()
        Label2 = New Label()
        PictureBox2 = New PictureBox()
        TableLayoutPanel10 = New TableLayoutPanel()
        PictureBox3 = New PictureBox()
        TableLayoutPanel11 = New TableLayoutPanel()
        Text_MatKhauMoi = New Krypton.Toolkit.KryptonTextBox()
        Text_TaiKhoanMoi = New Krypton.Toolkit.KryptonTextBox()
        TextBox2_CauTraLoi2 = New Krypton.Toolkit.KryptonTextBox()
        Text_ToKen = New Krypton.Toolkit.KryptonTextBox()
        TableLayoutPanel7.SuspendLayout()
        TableLayoutPanel5.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        TableLayoutPanel9.SuspendLayout()
        TableLayoutPanel6.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel8.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel10.SuspendLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel11.SuspendLayout()
        SuspendLayout()
        ' 
        ' TableLayoutPanel7
        ' 
        TableLayoutPanel7.ColumnCount = 2
        TableLayoutPanel7.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        TableLayoutPanel7.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        TableLayoutPanel7.Controls.Add(Btn_LuuMatKhauMoi, 1, 0)
        TableLayoutPanel7.Controls.Add(Btn_Thoat, 0, 0)
        TableLayoutPanel7.Dock = DockStyle.Fill
        TableLayoutPanel7.Location = New Point(3, 403)
        TableLayoutPanel7.Name = "TableLayoutPanel7"
        TableLayoutPanel7.RowCount = 1
        TableLayoutPanel7.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        TableLayoutPanel7.Size = New Size(798, 51)
        TableLayoutPanel7.TabIndex = 4
        ' 
        ' Btn_LuuMatKhauMoi
        ' 
        Btn_LuuMatKhauMoi.Anchor = AnchorStyles.None
        Btn_LuuMatKhauMoi.CornerRoundingRadius = -1.0F
        Btn_LuuMatKhauMoi.Location = New Point(532, 9)
        Btn_LuuMatKhauMoi.Name = "Btn_LuuMatKhauMoi"
        Btn_LuuMatKhauMoi.Size = New Size(133, 32)
        Btn_LuuMatKhauMoi.TabIndex = 11
        Btn_LuuMatKhauMoi.Values.Text = "Lưu"
        ' 
        ' Btn_Thoat
        ' 
        Btn_Thoat.Anchor = AnchorStyles.None
        Btn_Thoat.CornerRoundingRadius = -1.0F
        Btn_Thoat.Location = New Point(133, 9)
        Btn_Thoat.Name = "Btn_Thoat"
        Btn_Thoat.Size = New Size(133, 32)
        Btn_Thoat.TabIndex = 12
        Btn_Thoat.Values.Text = "Thoát"
        ' 
        ' CheckBox1
        ' 
        CheckBox1.Anchor = AnchorStyles.None
        CheckBox1.AutoSize = True
        CheckBox1.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        CheckBox1.ForeColor = Color.Red
        CheckBox1.Location = New Point(321, 363)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(162, 29)
        CheckBox1.TabIndex = 18
        CheckBox1.Text = "Hiện mật khẩu"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' TableLayoutPanel5
        ' 
        TableLayoutPanel5.ColumnCount = 2
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32.4085732F))
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 67.59142F))
        TableLayoutPanel5.Controls.Add(Text_NhapLaiMatKhau, 1, 0)
        TableLayoutPanel5.Controls.Add(Label5, 0, 0)
        TableLayoutPanel5.Dock = DockStyle.Fill
        TableLayoutPanel5.Location = New Point(3, 109)
        TableLayoutPanel5.Name = "TableLayoutPanel5"
        TableLayoutPanel5.RowCount = 1
        TableLayoutPanel5.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        TableLayoutPanel5.Size = New Size(798, 42)
        TableLayoutPanel5.TabIndex = 2
        ' 
        ' Text_NhapLaiMatKhau
        ' 
        Text_NhapLaiMatKhau.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Text_NhapLaiMatKhau.Location = New Point(261, 6)
        Text_NhapLaiMatKhau.Name = "Text_NhapLaiMatKhau"
        Text_NhapLaiMatKhau.Size = New Size(534, 30)
        Text_NhapLaiMatKhau.StateCommon.Content.Font = New Font("Segoe UI", 9.792F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Text_NhapLaiMatKhau.TabIndex = 10
        ' 
        ' Label5
        ' 
        Label5.Anchor = AnchorStyles.Left
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI Semilight", 12.096F)
        Label5.ForeColor = Color.Blue
        Label5.Location = New Point(3, 6)
        Label5.Name = "Label5"
        Label5.Size = New Size(183, 30)
        Label5.TabIndex = 4
        Label5.Text = "Nhập lại mật khẩu"
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Left
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semilight", 12.096F)
        Label3.ForeColor = Color.Blue
        Label3.Location = New Point(3, 55)
        Label3.Name = "Label3"
        Label3.Size = New Size(197, 30)
        Label3.TabIndex = 2
        Label3.Text = "Nhập mật khẩu mới"
        ' 
        ' Label4
        ' 
        Label4.Anchor = AnchorStyles.Left
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI Semilight", 12.096F)
        Label4.ForeColor = Color.Blue
        Label4.Location = New Point(3, 8)
        Label4.Name = "Label4"
        Label4.Size = New Size(178, 30)
        Label4.TabIndex = 3
        Label4.Text = "Tên tài khoản mới"
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 1
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        TableLayoutPanel1.Controls.Add(TableLayoutPanel9, 0, 5)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel6, 0, 4)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 0, 2)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel5, 0, 1)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel7, 0, 7)
        TableLayoutPanel1.Controls.Add(CheckBox1, 0, 6)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel8, 0, 4)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel10, 0, 0)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 8
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 23.2403755F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 10.5193281F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 10.5193281F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 2.24771976F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 10.5193281F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 10.5193281F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 10.5193281F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 9.642717F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 12.27255F))
        TableLayoutPanel1.Size = New Size(804, 457)
        TableLayoutPanel1.TabIndex = 19
        ' 
        ' TableLayoutPanel9
        ' 
        TableLayoutPanel9.ColumnCount = 5
        TableLayoutPanel9.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.6616545F))
        TableLayoutPanel9.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 0.444668978F))
        TableLayoutPanel9.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 47.117794F))
        TableLayoutPanel9.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 0.8908686F))
        TableLayoutPanel9.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 36.8221931F))
        TableLayoutPanel9.Controls.Add(TextBox2_CauTraLoi2, 4, 0)
        TableLayoutPanel9.Controls.Add(ComboBox2_CauHoi2, 2, 0)
        TableLayoutPanel9.Controls.Add(Label7, 0, 0)
        TableLayoutPanel9.Dock = DockStyle.Fill
        TableLayoutPanel9.Location = New Point(3, 311)
        TableLayoutPanel9.Name = "TableLayoutPanel9"
        TableLayoutPanel9.RowCount = 1
        TableLayoutPanel9.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        TableLayoutPanel9.Size = New Size(798, 42)
        TableLayoutPanel9.TabIndex = 23
        ' 
        ' ComboBox2_CauHoi2
        ' 
        ComboBox2_CauHoi2.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        ComboBox2_CauHoi2.Font = New Font("Segoe UI", 9.792F)
        ComboBox2_CauHoi2.FormattingEnabled = True
        ComboBox2_CauHoi2.Items.AddRange(New Object() {"Tên con vật yêu thích của bạn?", "Giới tính của bạn là Nam hay nữ?", "Bạn vào CAND ngày tháng năm nào?", "Món quà sinh nhật đầu tiên bạn nhận được là gì?", "Bạn có thích chơi game không?", "Bạn thích đội bóng hoặc câu lạc bộ thể thao nào?", "Bài hát mà bạn nghe đi nghe lại nhiều nhất thời học sinh là gì?", "Bạn biết bơi lội không?", "Tên con mèo của bạn là gì?", "Bạn có thích ngôn ngữ Visual Basic không?"})
        ComboBox2_CauHoi2.Location = New Point(123, 5)
        ComboBox2_CauHoi2.Name = "ComboBox2_CauHoi2"
        ComboBox2_CauHoi2.Size = New Size(370, 31)
        ComboBox2_CauHoi2.TabIndex = 27
        ' 
        ' Label7
        ' 
        Label7.Anchor = AnchorStyles.Left
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI Semilight", 12.096F)
        Label7.ForeColor = Color.Blue
        Label7.Location = New Point(3, 6)
        Label7.Name = "Label7"
        Label7.Size = New Size(101, 30)
        Label7.TabIndex = 5
        Label7.Text = "Câu hỏi 2"
        ' 
        ' TableLayoutPanel6
        ' 
        TableLayoutPanel6.ColumnCount = 5
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.6616545F))
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 0.444028676F))
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 46.86717F))
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1.0007844F))
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 36.8221931F))
        TableLayoutPanel6.Controls.Add(TextBox1_CauTraLoi1, 4, 0)
        TableLayoutPanel6.Controls.Add(ComboBox1_CauHoi1, 2, 0)
        TableLayoutPanel6.Controls.Add(Label6, 0, 0)
        TableLayoutPanel6.Dock = DockStyle.Fill
        TableLayoutPanel6.Location = New Point(3, 263)
        TableLayoutPanel6.Name = "TableLayoutPanel6"
        TableLayoutPanel6.RowCount = 1
        TableLayoutPanel6.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        TableLayoutPanel6.Size = New Size(798, 42)
        TableLayoutPanel6.TabIndex = 20
        ' 
        ' TextBox1_CauTraLoi1
        ' 
        TextBox1_CauTraLoi1.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        TextBox1_CauTraLoi1.Location = New Point(505, 6)
        TextBox1_CauTraLoi1.Name = "TextBox1_CauTraLoi1"
        TextBox1_CauTraLoi1.Size = New Size(290, 30)
        TextBox1_CauTraLoi1.StateCommon.Content.Font = New Font("Segoe UI", 9.792F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox1_CauTraLoi1.TabIndex = 11
        ' 
        ' ComboBox1_CauHoi1
        ' 
        ComboBox1_CauHoi1.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        ComboBox1_CauHoi1.Font = New Font("Segoe UI", 9.792F)
        ComboBox1_CauHoi1.FormattingEnabled = True
        ComboBox1_CauHoi1.Items.AddRange(New Object() {"Họ và tên của bạn?", "Bạn sinh ra ở Tỉnh/Thành phố nào?", "Món ăn yêu thích nhất của bạn là gì?", "Tên trường THPT của bạn?", "Tên thú cưng bạn yêu thích?", "Tên cô gái bạn yêu đầu tiên?", "Tên bộ phim mà bạn yêu thích nhất?", "Tên mẹ bạn là gì?", "Nghề nghiệp mơ ước của bạn khi còn nhỏ là gì?", "Bạn đã từng đi du lịch nước ngoài chưa?"})
        ComboBox1_CauHoi1.Location = New Point(123, 5)
        ComboBox1_CauHoi1.Name = "ComboBox1_CauHoi1"
        ComboBox1_CauHoi1.Size = New Size(368, 31)
        ComboBox1_CauHoi1.TabIndex = 26
        ' 
        ' Label6
        ' 
        Label6.Anchor = AnchorStyles.Left
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI Semilight", 12.096F)
        Label6.ForeColor = Color.Blue
        Label6.Location = New Point(3, 6)
        Label6.Name = "Label6"
        Label6.Size = New Size(98, 30)
        Label6.TabIndex = 5
        Label6.Text = "Câu hỏi 1"
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 4
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32.28247F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 58.51198F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 0.804829F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 8.249497F))
        TableLayoutPanel2.Controls.Add(Text_ToKen, 1, 0)
        TableLayoutPanel2.Controls.Add(Label1, 0, 0)
        TableLayoutPanel2.Controls.Add(PictureBox1, 3, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(3, 157)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 1
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        TableLayoutPanel2.Size = New Size(798, 42)
        TableLayoutPanel2.TabIndex = 19
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Left
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semilight", 12.096F)
        Label1.ForeColor = Color.Blue
        Label1.Location = New Point(3, 6)
        Label1.Name = "Label1"
        Label1.Size = New Size(186, 30)
        Label1.TabIndex = 4
        Label1.Text = "Token bí mật CSDL"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Anchor = AnchorStyles.None
        PictureBox1.Image = My.Resources.Resources.Key4
        PictureBox1.Location = New Point(739, 3)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(51, 36)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 9
        PictureBox1.TabStop = False
        ' 
        ' TableLayoutPanel8
        ' 
        TableLayoutPanel8.ColumnCount = 2
        TableLayoutPanel8.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 91.42539F))
        TableLayoutPanel8.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 8.574611F))
        TableLayoutPanel8.Controls.Add(Label2, 0, 0)
        TableLayoutPanel8.Controls.Add(PictureBox2, 1, 0)
        TableLayoutPanel8.Dock = DockStyle.Fill
        TableLayoutPanel8.Location = New Point(3, 215)
        TableLayoutPanel8.Name = "TableLayoutPanel8"
        TableLayoutPanel8.RowCount = 1
        TableLayoutPanel8.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        TableLayoutPanel8.Size = New Size(798, 42)
        TableLayoutPanel8.TabIndex = 22
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.None
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semilight", 12.096F)
        Label2.ForeColor = Color.Blue
        Label2.Location = New Point(147, 6)
        Label2.Name = "Label2"
        Label2.Size = New Size(434, 30)
        Label2.TabIndex = 11
        Label2.Text = "Tự chọn câu hỏi bảo mật và trả lời tương ứng"
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Anchor = AnchorStyles.None
        PictureBox2.Image = My.Resources.Resources.PC161
        PictureBox2.Location = New Point(740, 9)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(46, 23)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 10
        PictureBox2.TabStop = False
        ' 
        ' TableLayoutPanel10
        ' 
        TableLayoutPanel10.ColumnCount = 2
        TableLayoutPanel10.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 21.5636826F))
        TableLayoutPanel10.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 78.43632F))
        TableLayoutPanel10.Controls.Add(PictureBox3, 0, 0)
        TableLayoutPanel10.Controls.Add(TableLayoutPanel11, 1, 0)
        TableLayoutPanel10.Dock = DockStyle.Fill
        TableLayoutPanel10.Location = New Point(3, 3)
        TableLayoutPanel10.Name = "TableLayoutPanel10"
        TableLayoutPanel10.RowCount = 1
        TableLayoutPanel10.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        TableLayoutPanel10.Size = New Size(798, 100)
        TableLayoutPanel10.TabIndex = 24
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(26, 3)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(120, 94)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 3
        PictureBox3.TabStop = False
        ' 
        ' TableLayoutPanel11
        ' 
        TableLayoutPanel11.ColumnCount = 2
        TableLayoutPanel11.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34.6774178F))
        TableLayoutPanel11.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 65.32258F))
        TableLayoutPanel11.Controls.Add(Text_MatKhauMoi, 1, 1)
        TableLayoutPanel11.Controls.Add(Label3, 0, 1)
        TableLayoutPanel11.Controls.Add(Label4, 0, 0)
        TableLayoutPanel11.Controls.Add(Text_TaiKhoanMoi, 1, 0)
        TableLayoutPanel11.Dock = DockStyle.Fill
        TableLayoutPanel11.Location = New Point(175, 3)
        TableLayoutPanel11.Name = "TableLayoutPanel11"
        TableLayoutPanel11.RowCount = 2
        TableLayoutPanel11.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        TableLayoutPanel11.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        TableLayoutPanel11.Size = New Size(620, 94)
        TableLayoutPanel11.TabIndex = 0
        ' 
        ' Text_MatKhauMoi
        ' 
        Text_MatKhauMoi.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Text_MatKhauMoi.Location = New Point(217, 55)
        Text_MatKhauMoi.Name = "Text_MatKhauMoi"
        Text_MatKhauMoi.Size = New Size(400, 30)
        Text_MatKhauMoi.StateCommon.Content.Font = New Font("Segoe UI", 9.792F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Text_MatKhauMoi.TabIndex = 9
        ' 
        ' Text_TaiKhoanMoi
        ' 
        Text_TaiKhoanMoi.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Text_TaiKhoanMoi.Location = New Point(217, 8)
        Text_TaiKhoanMoi.Name = "Text_TaiKhoanMoi"
        Text_TaiKhoanMoi.Size = New Size(400, 30)
        Text_TaiKhoanMoi.StateCommon.Content.Font = New Font("Segoe UI", 9.792F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Text_TaiKhoanMoi.TabIndex = 8
        ' 
        ' TextBox2_CauTraLoi2
        ' 
        TextBox2_CauTraLoi2.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        TextBox2_CauTraLoi2.Location = New Point(506, 6)
        TextBox2_CauTraLoi2.Name = "TextBox2_CauTraLoi2"
        TextBox2_CauTraLoi2.Size = New Size(289, 30)
        TextBox2_CauTraLoi2.StateCommon.Content.Font = New Font("Segoe UI", 9.792F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox2_CauTraLoi2.TabIndex = 11
        ' 
        ' Text_ToKen
        ' 
        Text_ToKen.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Text_ToKen.Location = New Point(261, 6)
        Text_ToKen.Name = "Text_ToKen"
        Text_ToKen.Size = New Size(461, 30)
        Text_ToKen.StateCommon.Content.Font = New Font("Segoe UI", 9.792F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Text_ToKen.TabIndex = 11
        ' 
        ' Form10
        ' 
        AutoScaleDimensions = New SizeF(9.0F, 21.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(804, 457)
        Controls.Add(TableLayoutPanel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form10"
        Text = "Đăng ký tài khoản"
        TableLayoutPanel7.ResumeLayout(False)
        TableLayoutPanel5.ResumeLayout(False)
        TableLayoutPanel5.PerformLayout()
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        TableLayoutPanel9.ResumeLayout(False)
        TableLayoutPanel9.PerformLayout()
        TableLayoutPanel6.ResumeLayout(False)
        TableLayoutPanel6.PerformLayout()
        TableLayoutPanel2.ResumeLayout(False)
        TableLayoutPanel2.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel8.ResumeLayout(False)
        TableLayoutPanel8.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel10.ResumeLayout(False)
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel11.ResumeLayout(False)
        TableLayoutPanel11.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents TableLayoutPanel5 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel7 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents TableLayoutPanel6 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel8 As TableLayoutPanel
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents TableLayoutPanel9 As TableLayoutPanel
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents ComboBox2_CauHoi2 As ComboBox
    Friend WithEvents ComboBox1_CauHoi1 As ComboBox
    Friend WithEvents TableLayoutPanel10 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel11 As TableLayoutPanel
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Btn_LuuMatKhauMoi As Krypton.Toolkit.KryptonButton
    Friend WithEvents Btn_Thoat As Krypton.Toolkit.KryptonButton
    Friend WithEvents Text_NhapLaiMatKhau As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents TextBox1_CauTraLoi1 As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents Text_MatKhauMoi As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents Text_TaiKhoanMoi As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents TextBox2_CauTraLoi2 As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents Text_ToKen As Krypton.Toolkit.KryptonTextBox
End Class
