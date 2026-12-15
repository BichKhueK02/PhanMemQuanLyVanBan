<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form15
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form15))
        Label2 = New Label()
        Text_TenTaiKhoan = New TextBox()
        TableLayoutPanel2 = New TableLayoutPanel()
        TableLayoutPanel3 = New TableLayoutPanel()
        TableLayoutPanel1 = New TableLayoutPanel()
        TableLayoutPanel9 = New TableLayoutPanel()
        PictureBox1 = New PictureBox()
        TextBox2_TraLoi2 = New Krypton.Toolkit.KryptonTextBox()
        TableLayoutPanel7 = New TableLayoutPanel()
        Label8 = New Label()
        ComboBox2_CauHoi2 = New ComboBox()
        TableLayoutPanel6 = New TableLayoutPanel()
        Label7 = New Label()
        ComboBox1_CauHoi1 = New ComboBox()
        TableLayoutPanel4 = New TableLayoutPanel()
        Label1 = New Label()
        Text_MatKhauLayLai = New TextBox()
        TableLayoutPanel8 = New TableLayoutPanel()
        PictureBox4 = New PictureBox()
        TextBox1_TraLoi1 = New Krypton.Toolkit.KryptonTextBox()
        Btn_KiemTra = New Krypton.Toolkit.KryptonButton()
        TableLayoutPanel5 = New TableLayoutPanel()
        PictureBox2 = New PictureBox()
        ProgressBar1 = New ProgressBar()
        TableLayoutPanel2.SuspendLayout()
        TableLayoutPanel3.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        TableLayoutPanel9.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel7.SuspendLayout()
        TableLayoutPanel6.SuspendLayout()
        TableLayoutPanel4.SuspendLayout()
        TableLayoutPanel8.SuspendLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel5.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Left
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semilight", 12.096F)
        Label2.ForeColor = Color.Blue
        Label2.Location = New Point(3, 8)
        Label2.Name = "Label2"
        Label2.Size = New Size(137, 30)
        Label2.TabIndex = 2
        Label2.Text = "Tên tài khoản"
        ' 
        ' Text_TenTaiKhoan
        ' 
        Text_TenTaiKhoan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Text_TenTaiKhoan.Font = New Font("Courier New", 9.792F)
        Text_TenTaiKhoan.ForeColor = Color.Red
        Text_TenTaiKhoan.Location = New Point(202, 10)
        Text_TenTaiKhoan.Name = "Text_TenTaiKhoan"
        Text_TenTaiKhoan.ReadOnly = True
        Text_TenTaiKhoan.Size = New Size(371, 27)
        Text_TenTaiKhoan.TabIndex = 3
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 2
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34.57249F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 65.4275055F))
        TableLayoutPanel2.Controls.Add(Label2, 0, 0)
        TableLayoutPanel2.Controls.Add(Text_TenTaiKhoan, 1, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(3, 223)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 1
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel2.Size = New Size(576, 47)
        TableLayoutPanel2.TabIndex = 18
        ' 
        ' TableLayoutPanel3
        ' 
        TableLayoutPanel3.ColumnCount = 2
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.572979F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 74.42702F))
        TableLayoutPanel3.Controls.Add(TableLayoutPanel1, 1, 0)
        TableLayoutPanel3.Controls.Add(TableLayoutPanel5, 0, 0)
        TableLayoutPanel3.Dock = DockStyle.Fill
        TableLayoutPanel3.Location = New Point(0, 0)
        TableLayoutPanel3.Name = "TableLayoutPanel3"
        TableLayoutPanel3.RowCount = 1
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel3.Size = New Size(789, 392)
        TableLayoutPanel3.TabIndex = 3
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 1
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Controls.Add(Btn_KiemTra, 0, 6)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 0, 4)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel6, 0, 0)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel8, 0, 1)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel7, 0, 2)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel9, 0, 3)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel4, 0, 5)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(204, 3)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 7
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 14.2857113F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 14.2857151F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 14.2857151F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 14.2857151F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 13.9751549F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 14.5962734F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 14.2857151F))
        TableLayoutPanel1.Size = New Size(582, 386)
        TableLayoutPanel1.TabIndex = 19
        ' 
        ' TableLayoutPanel9
        ' 
        TableLayoutPanel9.ColumnCount = 2
        TableLayoutPanel9.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.1438847F))
        TableLayoutPanel9.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 79.85612F))
        TableLayoutPanel9.Controls.Add(PictureBox1, 0, 0)
        TableLayoutPanel9.Controls.Add(TextBox2_TraLoi2, 1, 0)
        TableLayoutPanel9.Dock = DockStyle.Fill
        TableLayoutPanel9.Location = New Point(3, 168)
        TableLayoutPanel9.Name = "TableLayoutPanel9"
        TableLayoutPanel9.RowCount = 1
        TableLayoutPanel9.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel9.Size = New Size(576, 49)
        TableLayoutPanel9.TabIndex = 30
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Anchor = AnchorStyles.None
        PictureBox1.Image = My.Resources.Resources.PC61
        PictureBox1.Location = New Point(20, 6)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(75, 37)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 22
        PictureBox1.TabStop = False
        ' 
        ' TextBox2_TraLoi2
        ' 
        TextBox2_TraLoi2.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        TextBox2_TraLoi2.Location = New Point(119, 9)
        TextBox2_TraLoi2.Name = "TextBox2_TraLoi2"
        TextBox2_TraLoi2.Size = New Size(454, 30)
        TextBox2_TraLoi2.StateCommon.Content.Font = New Font("Segoe UI", 9.792F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBox2_TraLoi2.TabIndex = 23
        ' 
        ' TableLayoutPanel7
        ' 
        TableLayoutPanel7.ColumnCount = 2
        TableLayoutPanel7.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.1438847F))
        TableLayoutPanel7.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 79.85612F))
        TableLayoutPanel7.Controls.Add(Label8, 0, 0)
        TableLayoutPanel7.Controls.Add(ComboBox2_CauHoi2, 1, 0)
        TableLayoutPanel7.Dock = DockStyle.Fill
        TableLayoutPanel7.Location = New Point(3, 113)
        TableLayoutPanel7.Name = "TableLayoutPanel7"
        TableLayoutPanel7.RowCount = 1
        TableLayoutPanel7.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel7.Size = New Size(576, 49)
        TableLayoutPanel7.TabIndex = 28
        ' 
        ' Label8
        ' 
        Label8.Anchor = AnchorStyles.Left
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI Semilight", 12.096F)
        Label8.ForeColor = Color.Blue
        Label8.Location = New Point(3, 9)
        Label8.Name = "Label8"
        Label8.Size = New Size(106, 30)
        Label8.TabIndex = 26
        Label8.Text = "Câu hỏi 2:"
        ' 
        ' ComboBox2_CauHoi2
        ' 
        ComboBox2_CauHoi2.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        ComboBox2_CauHoi2.Font = New Font("Segoe UI", 9.792F)
        ComboBox2_CauHoi2.FormattingEnabled = True
        ComboBox2_CauHoi2.Items.AddRange(New Object() {"Tên con vật yêu thích của bạn?", "Giới tính của bạn là Nam hay nữ?", "Bạn vào CAND ngày tháng năm nào?", "Món quà sinh nhật đầu tiên bạn nhận được là gì?", "Bạn có thích chơi game không?", "Bạn thích đội bóng hoặc câu lạc bộ thể thao nào?", "Bài hát mà bạn nghe đi nghe lại nhiều nhất thời học sinh là gì?", "Bạn biết bơi lội không?", "Tên con mèo của bạn là gì?", "Bạn có thích ngôn ngữ Visual Basic không?"})
        ComboBox2_CauHoi2.Location = New Point(119, 9)
        ComboBox2_CauHoi2.Name = "ComboBox2_CauHoi2"
        ComboBox2_CauHoi2.Size = New Size(454, 31)
        ComboBox2_CauHoi2.TabIndex = 24
        ' 
        ' TableLayoutPanel6
        ' 
        TableLayoutPanel6.ColumnCount = 2
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.1438847F))
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 79.85612F))
        TableLayoutPanel6.Controls.Add(Label7, 0, 0)
        TableLayoutPanel6.Controls.Add(ComboBox1_CauHoi1, 1, 0)
        TableLayoutPanel6.Dock = DockStyle.Fill
        TableLayoutPanel6.Location = New Point(3, 3)
        TableLayoutPanel6.Name = "TableLayoutPanel6"
        TableLayoutPanel6.RowCount = 1
        TableLayoutPanel6.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel6.Size = New Size(576, 49)
        TableLayoutPanel6.TabIndex = 26
        ' 
        ' Label7
        ' 
        Label7.Anchor = AnchorStyles.Left
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI Semilight", 12.096F)
        Label7.ForeColor = Color.Blue
        Label7.Location = New Point(3, 9)
        Label7.Name = "Label7"
        Label7.Size = New Size(103, 30)
        Label7.TabIndex = 26
        Label7.Text = "Câu hỏi 1:"
        ' 
        ' ComboBox1_CauHoi1
        ' 
        ComboBox1_CauHoi1.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        ComboBox1_CauHoi1.Font = New Font("Segoe UI", 9.792F)
        ComboBox1_CauHoi1.FormattingEnabled = True
        ComboBox1_CauHoi1.Items.AddRange(New Object() {"Họ và tên của bạn?", "Bạn sinh ra ở Tỉnh/Thành phố nào?", "Món ăn yêu thích nhất của bạn là gì?", "Tên trường THPT của bạn?", "Tên thú cưng bạn yêu thích?", "Tên cô gái bạn yêu đầu tiên?", "Tên bộ phim mà bạn yêu thích nhất?", "Tên mẹ bạn là gì?", "Nghề nghiệp mơ ước của bạn khi còn nhỏ là gì?", "Bạn đã từng đi du lịch nước ngoài chưa?"})
        ComboBox1_CauHoi1.Location = New Point(119, 9)
        ComboBox1_CauHoi1.Name = "ComboBox1_CauHoi1"
        ComboBox1_CauHoi1.Size = New Size(454, 31)
        ComboBox1_CauHoi1.TabIndex = 25
        ' 
        ' TableLayoutPanel4
        ' 
        TableLayoutPanel4.ColumnCount = 2
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34.57249F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 65.4275055F))
        TableLayoutPanel4.Controls.Add(Label1, 0, 0)
        TableLayoutPanel4.Controls.Add(Text_MatKhauLayLai, 1, 0)
        TableLayoutPanel4.Dock = DockStyle.Fill
        TableLayoutPanel4.Location = New Point(3, 276)
        TableLayoutPanel4.Name = "TableLayoutPanel4"
        TableLayoutPanel4.RowCount = 1
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel4.Size = New Size(576, 50)
        TableLayoutPanel4.TabIndex = 20
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Left
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semilight", 12.096F)
        Label1.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label1.Location = New Point(3, 10)
        Label1.Name = "Label1"
        Label1.Size = New Size(180, 30)
        Label1.TabIndex = 2
        Label1.Text = "Mật khẩu của bạn"
        ' 
        ' Text_MatKhauLayLai
        ' 
        Text_MatKhauLayLai.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Text_MatKhauLayLai.Font = New Font("Courier New", 9.792F)
        Text_MatKhauLayLai.ForeColor = Color.Red
        Text_MatKhauLayLai.Location = New Point(202, 11)
        Text_MatKhauLayLai.Name = "Text_MatKhauLayLai"
        Text_MatKhauLayLai.ReadOnly = True
        Text_MatKhauLayLai.Size = New Size(371, 27)
        Text_MatKhauLayLai.TabIndex = 3
        ' 
        ' TableLayoutPanel8
        ' 
        TableLayoutPanel8.ColumnCount = 2
        TableLayoutPanel8.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.1438847F))
        TableLayoutPanel8.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 79.85612F))
        TableLayoutPanel8.Controls.Add(PictureBox4, 0, 0)
        TableLayoutPanel8.Controls.Add(TextBox1_TraLoi1, 1, 0)
        TableLayoutPanel8.Dock = DockStyle.Fill
        TableLayoutPanel8.Location = New Point(3, 58)
        TableLayoutPanel8.Name = "TableLayoutPanel8"
        TableLayoutPanel8.RowCount = 1
        TableLayoutPanel8.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel8.Size = New Size(576, 49)
        TableLayoutPanel8.TabIndex = 29
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Anchor = AnchorStyles.None
        PictureBox4.Image = My.Resources.Resources.PC61
        PictureBox4.Location = New Point(20, 6)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(75, 36)
        PictureBox4.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox4.TabIndex = 21
        PictureBox4.TabStop = False
        ' 
        ' TextBox1_TraLoi1
        ' 
        TextBox1_TraLoi1.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        TextBox1_TraLoi1.Location = New Point(119, 10)
        TextBox1_TraLoi1.Name = "TextBox1_TraLoi1"
        TextBox1_TraLoi1.Size = New Size(454, 29)
        TextBox1_TraLoi1.TabIndex = 22
        ' 
        ' Btn_KiemTra
        ' 
        Btn_KiemTra.Anchor = AnchorStyles.None
        Btn_KiemTra.CornerRoundingRadius = -1F
        Btn_KiemTra.Location = New Point(205, 341)
        Btn_KiemTra.Name = "Btn_KiemTra"
        Btn_KiemTra.Size = New Size(171, 33)
        Btn_KiemTra.TabIndex = 31
        Btn_KiemTra.Values.Text = "Kiểm tra"
        ' 
        ' TableLayoutPanel5
        ' 
        TableLayoutPanel5.ColumnCount = 1
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel5.Controls.Add(PictureBox2, 0, 0)
        TableLayoutPanel5.Controls.Add(ProgressBar1, 0, 1)
        TableLayoutPanel5.Dock = DockStyle.Fill
        TableLayoutPanel5.Location = New Point(3, 3)
        TableLayoutPanel5.Name = "TableLayoutPanel5"
        TableLayoutPanel5.RowCount = 2
        TableLayoutPanel5.RowStyles.Add(New RowStyle(SizeType.Percent, 83.22981F))
        TableLayoutPanel5.RowStyles.Add(New RowStyle(SizeType.Percent, 16.7701855F))
        TableLayoutPanel5.Size = New Size(195, 386)
        TableLayoutPanel5.TabIndex = 0
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Anchor = AnchorStyles.None
        PictureBox2.Image = My.Resources.Resources.PC621
        PictureBox2.Location = New Point(3, 36)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(189, 248)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 0
        PictureBox2.TabStop = False
        ' 
        ' ProgressBar1
        ' 
        ProgressBar1.Anchor = AnchorStyles.None
        ProgressBar1.Location = New Point(12, 346)
        ProgressBar1.Name = "ProgressBar1"
        ProgressBar1.Size = New Size(171, 15)
        ProgressBar1.TabIndex = 1
        ' 
        ' Form19
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(789, 392)
        Controls.Add(TableLayoutPanel3)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form19"
        Text = "Quên mật khẩu"
        TableLayoutPanel2.ResumeLayout(False)
        TableLayoutPanel2.PerformLayout()
        TableLayoutPanel3.ResumeLayout(False)
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel9.ResumeLayout(False)
        TableLayoutPanel9.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel7.ResumeLayout(False)
        TableLayoutPanel7.PerformLayout()
        TableLayoutPanel6.ResumeLayout(False)
        TableLayoutPanel6.PerformLayout()
        TableLayoutPanel4.ResumeLayout(False)
        TableLayoutPanel4.PerformLayout()
        TableLayoutPanel8.ResumeLayout(False)
        TableLayoutPanel8.PerformLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel5.ResumeLayout(False)
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Label2 As Label
    Friend WithEvents Text_TenTaiKhoan As TextBox
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents TextBox2_TraLoi1 As TextBox
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents Label1 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Text_MatKhauLayLai As TextBox
    Friend WithEvents TableLayoutPanel5 As TableLayoutPanel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents TableLayoutPanel6 As TableLayoutPanel
    Friend WithEvents Label7 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents TableLayoutPanel7 As TableLayoutPanel
    Friend WithEvents Label8 As Label
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents ComboBox2_CauHoi2 As ComboBox
    Friend WithEvents ComboBox1_CauHoi1 As ComboBox
    Friend WithEvents TableLayoutPanel9 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel8 As TableLayoutPanel
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents Btn_KiemTra As Krypton.Toolkit.KryptonButton
    Friend WithEvents TextBox2_TraLoi2 As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents TextBox1_TraLoi1 As Krypton.Toolkit.KryptonTextBox
End Class
