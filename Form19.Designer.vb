<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form19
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form19))
        TableLayoutPanel1 = New TableLayoutPanel()
        Com_NgayThangNamDen = New Krypton.Toolkit.KryptonTextBox()
        Label5 = New Label()
        Com_TheLoai = New ComboBox()
        Label1 = New Label()
        Label2 = New Label()
        Com_NoiNhanHoacNguoiNhan = New ComboBox()
        Label10 = New Label()
        KryptonTextBox1_SoDen = New Krypton.Toolkit.KryptonTextBox()
        Label12 = New Label()
        Label7 = New Label()
        Label13 = New Label()
        Label16 = New Label()
        Label3 = New Label()
        Label19 = New Label()
        Label4 = New Label()
        Label20_Thongbao = New Label()
        KryptonTextBox1_YKienCuaLanhDao = New Krypton.Toolkit.KryptonTextBox()
        KryptonTextBox1_GhiChu = New Krypton.Toolkit.KryptonTextBox()
        RichTextBox1_VeViec = New RichTextBox()
        KryptonButton1_CapNhatThongTin = New Krypton.Toolkit.KryptonButton()
        KryptonTextBox1_SoKyHieuVanBan = New Krypton.Toolkit.KryptonTextBox()
        Com_NgayThangNamCuaVanBan = New Krypton.Toolkit.KryptonTextBox()
        Com_NoiGuiVanBan = New Krypton.Toolkit.KryptonTextBox()
        Com_NgayThangNamNhanVanBan = New Krypton.Toolkit.KryptonTextBox()
        TableLayoutPanel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 3
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32.549942F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 66.15746F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1.21506679F))
        TableLayoutPanel1.Controls.Add(Com_NgayThangNamDen, 1, 0)
        TableLayoutPanel1.Controls.Add(Label5, 0, 7)
        TableLayoutPanel1.Controls.Add(Com_TheLoai, 1, 5)
        TableLayoutPanel1.Controls.Add(Label1, 0, 5)
        TableLayoutPanel1.Controls.Add(Label2, 0, 6)
        TableLayoutPanel1.Controls.Add(Com_NoiNhanHoacNguoiNhan, 1, 8)
        TableLayoutPanel1.Controls.Add(Label10, 0, 0)
        TableLayoutPanel1.Controls.Add(KryptonTextBox1_SoDen, 1, 1)
        TableLayoutPanel1.Controls.Add(Label12, 0, 1)
        TableLayoutPanel1.Controls.Add(Label7, 0, 2)
        TableLayoutPanel1.Controls.Add(Label13, 0, 3)
        TableLayoutPanel1.Controls.Add(Label16, 0, 4)
        TableLayoutPanel1.Controls.Add(Label3, 0, 8)
        TableLayoutPanel1.Controls.Add(Label19, 0, 9)
        TableLayoutPanel1.Controls.Add(Label4, 0, 10)
        TableLayoutPanel1.Controls.Add(Label20_Thongbao, 0, 11)
        TableLayoutPanel1.Controls.Add(KryptonTextBox1_YKienCuaLanhDao, 1, 7)
        TableLayoutPanel1.Controls.Add(KryptonTextBox1_GhiChu, 1, 10)
        TableLayoutPanel1.Controls.Add(RichTextBox1_VeViec, 1, 6)
        TableLayoutPanel1.Controls.Add(KryptonButton1_CapNhatThongTin, 1, 11)
        TableLayoutPanel1.Controls.Add(KryptonTextBox1_SoKyHieuVanBan, 1, 2)
        TableLayoutPanel1.Controls.Add(Com_NgayThangNamCuaVanBan, 1, 3)
        TableLayoutPanel1.Controls.Add(Com_NoiGuiVanBan, 1, 4)
        TableLayoutPanel1.Controls.Add(Com_NgayThangNamNhanVanBan, 1, 9)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 12
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 7.01427174F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 7.014272F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 7.014272F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 7.014272F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 7.014272F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 7.014272F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 22.8458157F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 7.014272F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 7.014272F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 7.01427174F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 7.011466F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 7.014272F))
        TableLayoutPanel1.Size = New Size(902, 700)
        TableLayoutPanel1.TabIndex = 18
        ' 
        ' Com_NgayThangNamDen
        ' 
        Com_NgayThangNamDen.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_NgayThangNamDen.Location = New Point(296, 8)
        Com_NgayThangNamDen.Name = "Com_NgayThangNamDen"
        Com_NgayThangNamDen.Size = New Size(591, 33)
        Com_NgayThangNamDen.StateCommon.Content.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_NgayThangNamDen.TabIndex = 76
        ' 
        ' Label5
        ' 
        Label5.Anchor = AnchorStyles.Right
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 10.9439993F)
        Label5.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label5.Location = New Point(113, 465)
        Label5.Name = "Label5"
        Label5.Size = New Size(177, 25)
        Label5.TabIndex = 60
        Label5.Text = "Ý kiến của lãnh đạo"
        ' 
        ' Com_TheLoai
        ' 
        Com_TheLoai.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_TheLoai.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_TheLoai.FormattingEnabled = True
        Com_TheLoai.Items.AddRange(New Object() {"Báo cáo", "Biên bản", "Chỉ thị", "Công văn", "Giấy khen", "Giấy mời", "Hướng dẫn", "Kế hoạch", "Lịch trực tuần", "Nghị quyết", "Quyết định", "Quy chế", "Quy định", "Thư mời", "Thông báo", "Thông tư", "Tờ trình"})
        Com_TheLoai.Location = New Point(296, 253)
        Com_TheLoai.Name = "Com_TheLoai"
        Com_TheLoai.Size = New Size(591, 33)
        Com_TheLoai.TabIndex = 54
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Right
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 10.9439993F)
        Label1.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label1.Location = New Point(211, 257)
        Label1.Name = "Label1"
        Label1.Size = New Size(79, 25)
        Label1.TabIndex = 22
        Label1.Text = "Thể loại"
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Right
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 10.9439993F)
        Label2.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label2.Location = New Point(122, 361)
        Label2.Name = "Label2"
        Label2.Size = New Size(168, 25)
        Label2.TabIndex = 23
        Label2.Text = "Trích yếu nội dung"
        ' 
        ' Com_NoiNhanHoacNguoiNhan
        ' 
        Com_NoiNhanHoacNguoiNhan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_NoiNhanHoacNguoiNhan.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_NoiNhanHoacNguoiNhan.FormattingEnabled = True
        Com_NoiNhanHoacNguoiNhan.Items.AddRange(New Object() {"Văn thư", "Tổ Tham mưu", "Tổ Chính trị", "Tổ Hậu cần", "Tổ Hậu cần", "Tổ Tham mưu - Chính trị", "Đại đội 1", "Đại đội 2", "Đại đội 3", "Đại đội 4", "Đại đội Cơ giới", "Đại đội Nghi lễ", "Đội đặc nhiệm", "Tiểu đoàn 1", "Tiểu đoàn 2", "Tiểu đoàn 3", "Tiểu đoàn 4", "Tiểu đoàn BVMT & BVHĐB"})
        Com_NoiNhanHoacNguoiNhan.Location = New Point(296, 510)
        Com_NoiNhanHoacNguoiNhan.Name = "Com_NoiNhanHoacNguoiNhan"
        Com_NoiNhanHoacNguoiNhan.Size = New Size(591, 33)
        Com_NoiNhanHoacNguoiNhan.TabIndex = 56
        ' 
        ' Label10
        ' 
        Label10.Anchor = AnchorStyles.Right
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 10.9439993F)
        Label10.ForeColor = Color.Blue
        Label10.Location = New Point(101, 12)
        Label10.Name = "Label10"
        Label10.Size = New Size(189, 25)
        Label10.TabIndex = 33
        Label10.Text = "Ngày tháng năm đến"
        ' 
        ' KryptonTextBox1_SoDen
        ' 
        KryptonTextBox1_SoDen.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        KryptonTextBox1_SoDen.Location = New Point(296, 57)
        KryptonTextBox1_SoDen.Name = "KryptonTextBox1_SoDen"
        KryptonTextBox1_SoDen.Size = New Size(591, 33)
        KryptonTextBox1_SoDen.StateCommon.Content.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        KryptonTextBox1_SoDen.TabIndex = 53
        ' 
        ' Label12
        ' 
        Label12.Anchor = AnchorStyles.Right
        Label12.AutoSize = True
        Label12.Font = New Font("Segoe UI", 10.9439993F)
        Label12.ForeColor = Color.Blue
        Label12.Location = New Point(220, 61)
        Label12.Name = "Label12"
        Label12.Size = New Size(70, 25)
        Label12.TabIndex = 52
        Label12.Text = "Số đến"
        ' 
        ' Label7
        ' 
        Label7.Anchor = AnchorStyles.Right
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 10.9439993F)
        Label7.ForeColor = Color.Blue
        Label7.Location = New Point(116, 110)
        Label7.Name = "Label7"
        Label7.Size = New Size(174, 25)
        Label7.TabIndex = 31
        Label7.Text = "Số, ký hiệu văn bản"
        ' 
        ' Label13
        ' 
        Label13.Anchor = AnchorStyles.Right
        Label13.AutoSize = True
        Label13.Font = New Font("Segoe UI", 10.9439993F)
        Label13.ForeColor = Color.Blue
        Label13.Location = New Point(31, 159)
        Label13.Name = "Label13"
        Label13.Size = New Size(259, 25)
        Label13.TabIndex = 62
        Label13.Text = "Ngày tháng năm của văn bản"
        ' 
        ' Label16
        ' 
        Label16.Anchor = AnchorStyles.Right
        Label16.AutoSize = True
        Label16.Font = New Font("Segoe UI", 10.9439993F)
        Label16.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label16.Location = New Point(144, 208)
        Label16.Name = "Label16"
        Label16.Size = New Size(146, 25)
        Label16.TabIndex = 64
        Label16.Text = "Nơi gửi văn bản"
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Right
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 10.9439993F)
        Label3.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label3.Location = New Point(46, 514)
        Label3.Name = "Label3"
        Label3.Size = New Size(244, 25)
        Label3.TabIndex = 24
        Label3.Text = "Đơn vị, người nhận văn bản"
        ' 
        ' Label19
        ' 
        Label19.Anchor = AnchorStyles.Right
        Label19.AutoSize = True
        Label19.Font = New Font("Segoe UI", 10.9439993F)
        Label19.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label19.Location = New Point(186, 563)
        Label19.Name = "Label19"
        Label19.Size = New Size(104, 25)
        Label19.TabIndex = 49
        Label19.Text = "Ngày nhận"
        ' 
        ' Label4
        ' 
        Label4.Anchor = AnchorStyles.Right
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 10.9439993F)
        Label4.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label4.Location = New Point(213, 612)
        Label4.Name = "Label4"
        Label4.Size = New Size(77, 25)
        Label4.TabIndex = 67
        Label4.Text = "Ghi chú"
        ' 
        ' Label20_Thongbao
        ' 
        Label20_Thongbao.Anchor = AnchorStyles.Left
        Label20_Thongbao.AutoSize = True
        Label20_Thongbao.Font = New Font("Segoe UI", 10.9439993F)
        Label20_Thongbao.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label20_Thongbao.Location = New Point(3, 662)
        Label20_Thongbao.Name = "Label20_Thongbao"
        Label20_Thongbao.Size = New Size(20, 25)
        Label20_Thongbao.TabIndex = 50
        Label20_Thongbao.Text = "*"
        ' 
        ' KryptonTextBox1_YKienCuaLanhDao
        ' 
        KryptonTextBox1_YKienCuaLanhDao.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        KryptonTextBox1_YKienCuaLanhDao.Location = New Point(296, 461)
        KryptonTextBox1_YKienCuaLanhDao.Name = "KryptonTextBox1_YKienCuaLanhDao"
        KryptonTextBox1_YKienCuaLanhDao.Size = New Size(591, 33)
        KryptonTextBox1_YKienCuaLanhDao.StateCommon.Content.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        KryptonTextBox1_YKienCuaLanhDao.TabIndex = 68
        ' 
        ' KryptonTextBox1_GhiChu
        ' 
        KryptonTextBox1_GhiChu.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        KryptonTextBox1_GhiChu.Location = New Point(296, 608)
        KryptonTextBox1_GhiChu.Name = "KryptonTextBox1_GhiChu"
        KryptonTextBox1_GhiChu.Size = New Size(591, 33)
        KryptonTextBox1_GhiChu.StateCommon.Content.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        KryptonTextBox1_GhiChu.TabIndex = 69
        ' 
        ' RichTextBox1_VeViec
        ' 
        RichTextBox1_VeViec.Dock = DockStyle.Fill
        RichTextBox1_VeViec.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1_VeViec.Location = New Point(296, 297)
        RichTextBox1_VeViec.Name = "RichTextBox1_VeViec"
        RichTextBox1_VeViec.Size = New Size(591, 153)
        RichTextBox1_VeViec.TabIndex = 70
        RichTextBox1_VeViec.Text = ""
        ' 
        ' KryptonButton1_CapNhatThongTin
        ' 
        KryptonButton1_CapNhatThongTin.Anchor = AnchorStyles.None
        KryptonButton1_CapNhatThongTin.CornerRoundingRadius = -1F
        KryptonButton1_CapNhatThongTin.Location = New Point(530, 660)
        KryptonButton1_CapNhatThongTin.Name = "KryptonButton1_CapNhatThongTin"
        KryptonButton1_CapNhatThongTin.Size = New Size(122, 29)
        KryptonButton1_CapNhatThongTin.TabIndex = 71
        KryptonButton1_CapNhatThongTin.Values.Text = "Cập nhật"
        ' 
        ' KryptonTextBox1_SoKyHieuVanBan
        ' 
        KryptonTextBox1_SoKyHieuVanBan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        KryptonTextBox1_SoKyHieuVanBan.Location = New Point(296, 106)
        KryptonTextBox1_SoKyHieuVanBan.Name = "KryptonTextBox1_SoKyHieuVanBan"
        KryptonTextBox1_SoKyHieuVanBan.Size = New Size(591, 33)
        KryptonTextBox1_SoKyHieuVanBan.StateCommon.Content.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        KryptonTextBox1_SoKyHieuVanBan.TabIndex = 74
        ' 
        ' Com_NgayThangNamCuaVanBan
        ' 
        Com_NgayThangNamCuaVanBan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_NgayThangNamCuaVanBan.Location = New Point(296, 155)
        Com_NgayThangNamCuaVanBan.Name = "Com_NgayThangNamCuaVanBan"
        Com_NgayThangNamCuaVanBan.Size = New Size(591, 33)
        Com_NgayThangNamCuaVanBan.StateCommon.Content.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_NgayThangNamCuaVanBan.TabIndex = 77
        ' 
        ' Com_NoiGuiVanBan
        ' 
        Com_NoiGuiVanBan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_NoiGuiVanBan.Location = New Point(296, 204)
        Com_NoiGuiVanBan.Name = "Com_NoiGuiVanBan"
        Com_NoiGuiVanBan.Size = New Size(591, 33)
        Com_NoiGuiVanBan.StateCommon.Content.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_NoiGuiVanBan.TabIndex = 78
        ' 
        ' Com_NgayThangNamNhanVanBan
        ' 
        Com_NgayThangNamNhanVanBan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_NgayThangNamNhanVanBan.Location = New Point(296, 559)
        Com_NgayThangNamNhanVanBan.Name = "Com_NgayThangNamNhanVanBan"
        Com_NgayThangNamNhanVanBan.Size = New Size(591, 33)
        Com_NgayThangNamNhanVanBan.StateCommon.Content.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_NgayThangNamNhanVanBan.TabIndex = 79
        ' 
        ' Form19
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(902, 700)
        Controls.Add(TableLayoutPanel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form19"
        Text = "Chỉnh sửa thông tin"
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Label8 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Com_TheLoai As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Com_NoiNhanHoacNguoiNhan As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents KryptonTextBox1_SoDen As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label20_Thongbao As Label
    Friend WithEvents KryptonTextBox1_YKienCuaLanhDao As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents KryptonTextBox1_GhiChu As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents RichTextBox1_VeViec As RichTextBox
    Friend WithEvents KryptonButton1_CapNhatThongTin As Krypton.Toolkit.KryptonButton
    Friend WithEvents KryptonTextBox1_SoKyHieuVanBan As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents Com_NgayThangNamDen As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents Com_NgayThangNamCuaVanBan As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents Com_NoiGuiVanBan As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents Com_NgayThangNamNhanVanBan As Krypton.Toolkit.KryptonTextBox
End Class
