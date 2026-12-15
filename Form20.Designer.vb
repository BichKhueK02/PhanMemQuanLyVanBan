<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form20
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form20))
        Label20_Thongbao = New Label()
        Label4 = New Label()
        TableLayoutPanel5 = New TableLayoutPanel()
        Com_NamNhan = New ComboBox()
        Com_ThangNhan = New ComboBox()
        Com_NgayNhan = New ComboBox()
        Label17 = New Label()
        Label18 = New Label()
        Label19 = New Label()
        Label3 = New Label()
        Com_NoiGuiVanBan = New ComboBox()
        Label16 = New Label()
        TableLayoutPanel6 = New TableLayoutPanel()
        Com_NamCuaVanBan = New ComboBox()
        Com_ThangCuaVanBan = New ComboBox()
        Com_NgayCuaVanBan = New ComboBox()
        Label14 = New Label()
        Label15 = New Label()
        Label13 = New Label()
        Label7 = New Label()
        Label12 = New Label()
        TableLayoutPanel3 = New TableLayoutPanel()
        Com_NamDen = New ComboBox()
        Com_ThangDen = New ComboBox()
        Com_NgayDen = New ComboBox()
        Label11 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        Com_NoiNhanHoacNguoiNhan = New ComboBox()
        TableLayoutPanel4 = New TableLayoutPanel()
        KryptonButton1_LamSachForm = New Krypton.Toolkit.KryptonButton()
        KryptonButton1_LuuThongTin = New Krypton.Toolkit.KryptonButton()
        Label2 = New Label()
        Label1 = New Label()
        Com_TheLoai = New ComboBox()
        Label5 = New Label()
        TableLayoutPanel2 = New TableLayoutPanel()
        KryptonTextBox2_SoVanBan = New Krypton.Toolkit.KryptonTextBox()
        Com_KyHieuVanBan = New ComboBox()
        TableLayoutPanel1 = New TableLayoutPanel()
        KryptonTextBox1_SoDen = New Krypton.Toolkit.KryptonTextBox()
        KryptonTextBox1_YKienCuaLanhDao = New Krypton.Toolkit.KryptonTextBox()
        KryptonTextBox1_GhiChu = New Krypton.Toolkit.KryptonTextBox()
        RichTextBox1_VeViec = New RichTextBox()
        TableLayoutPanel5.SuspendLayout()
        TableLayoutPanel6.SuspendLayout()
        TableLayoutPanel3.SuspendLayout()
        TableLayoutPanel4.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label20_Thongbao
        ' 
        Label20_Thongbao.Anchor = AnchorStyles.Left
        Label20_Thongbao.AutoSize = True
        Label20_Thongbao.Font = New Font("Segoe UI", 10.9439993F)
        Label20_Thongbao.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label20_Thongbao.Location = New Point(3, 664)
        Label20_Thongbao.Name = "Label20_Thongbao"
        Label20_Thongbao.Size = New Size(20, 25)
        Label20_Thongbao.TabIndex = 50
        Label20_Thongbao.Text = "*"
        ' 
        ' Label4
        ' 
        Label4.Anchor = AnchorStyles.Right
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 10.9439993F)
        Label4.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label4.Location = New Point(210, 613)
        Label4.Name = "Label4"
        Label4.Size = New Size(77, 25)
        Label4.TabIndex = 67
        Label4.Text = "Ghi chú"
        ' 
        ' TableLayoutPanel5
        ' 
        TableLayoutPanel5.ColumnCount = 5
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32.3204422F))
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 3.314917F))
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 27.486187F))
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 4.281768F))
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32.5966835F))
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20F))
        TableLayoutPanel5.Controls.Add(Com_NamNhan, 4, 0)
        TableLayoutPanel5.Controls.Add(Com_ThangNhan, 2, 0)
        TableLayoutPanel5.Controls.Add(Com_NgayNhan, 0, 0)
        TableLayoutPanel5.Controls.Add(Label17, 3, 0)
        TableLayoutPanel5.Controls.Add(Label18, 1, 0)
        TableLayoutPanel5.Dock = DockStyle.Fill
        TableLayoutPanel5.Location = New Point(293, 555)
        TableLayoutPanel5.Name = "TableLayoutPanel5"
        TableLayoutPanel5.RowCount = 1
        TableLayoutPanel5.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel5.Size = New Size(585, 43)
        TableLayoutPanel5.TabIndex = 48
        ' 
        ' Com_NamNhan
        ' 
        Com_NamNhan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_NamNhan.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_NamNhan.FormattingEnabled = True
        Com_NamNhan.Items.AddRange(New Object() {"Công văn", "Hướng dẫn", "Thông tư", "Kế hoạch", "Tài liệu khác"})
        Com_NamNhan.Location = New Point(396, 5)
        Com_NamNhan.Name = "Com_NamNhan"
        Com_NamNhan.Size = New Size(186, 33)
        Com_NamNhan.TabIndex = 61
        ' 
        ' Com_ThangNhan
        ' 
        Com_ThangNhan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_ThangNhan.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_ThangNhan.FormattingEnabled = True
        Com_ThangNhan.Items.AddRange(New Object() {"Công văn", "Hướng dẫn", "Thông tư", "Kế hoạch", "Tài liệu khác"})
        Com_ThangNhan.Location = New Point(211, 5)
        Com_ThangNhan.Name = "Com_ThangNhan"
        Com_ThangNhan.Size = New Size(154, 33)
        Com_ThangNhan.TabIndex = 60
        ' 
        ' Com_NgayNhan
        ' 
        Com_NgayNhan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_NgayNhan.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_NgayNhan.FormattingEnabled = True
        Com_NgayNhan.Items.AddRange(New Object() {"Công văn", "Hướng dẫn", "Thông tư", "Kế hoạch", "Tài liệu khác"})
        Com_NgayNhan.Location = New Point(3, 5)
        Com_NgayNhan.Name = "Com_NgayNhan"
        Com_NgayNhan.Size = New Size(183, 33)
        Com_NgayNhan.TabIndex = 59
        ' 
        ' Label17
        ' 
        Label17.Anchor = AnchorStyles.Right
        Label17.AutoSize = True
        Label17.Font = New Font("Segoe UI", 9.216F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label17.ForeColor = Color.Blue
        Label17.Location = New Point(374, 11)
        Label17.Name = "Label17"
        Label17.Size = New Size(16, 21)
        Label17.TabIndex = 35
        Label17.Text = "/"
        ' 
        ' Label18
        ' 
        Label18.Anchor = AnchorStyles.Right
        Label18.AutoSize = True
        Label18.Font = New Font("Segoe UI", 9.216F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label18.ForeColor = Color.Blue
        Label18.Location = New Point(192, 11)
        Label18.Name = "Label18"
        Label18.Size = New Size(13, 21)
        Label18.TabIndex = 33
        Label18.Text = "/"
        ' 
        ' Label19
        ' 
        Label19.Anchor = AnchorStyles.Right
        Label19.AutoSize = True
        Label19.Font = New Font("Segoe UI", 10.9439993F)
        Label19.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label19.Location = New Point(183, 564)
        Label19.Name = "Label19"
        Label19.Size = New Size(104, 25)
        Label19.TabIndex = 49
        Label19.Text = "Ngày nhận"
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Right
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 10.9439993F)
        Label3.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label3.Location = New Point(43, 515)
        Label3.Name = "Label3"
        Label3.Size = New Size(244, 25)
        Label3.TabIndex = 24
        Label3.Text = "Đơn vị, người nhận văn bản"
        ' 
        ' Com_NoiGuiVanBan
        ' 
        Com_NoiGuiVanBan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_NoiGuiVanBan.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_NoiGuiVanBan.FormattingEnabled = True
        Com_NoiGuiVanBan.Items.AddRange(New Object() {"BTM", "BHL", "BCT", "BHC", "BX", "D1", "D2", "D3", "D4", "DĐN"})
        Com_NoiGuiVanBan.Location = New Point(293, 204)
        Com_NoiGuiVanBan.Name = "Com_NoiGuiVanBan"
        Com_NoiGuiVanBan.Size = New Size(585, 33)
        Com_NoiGuiVanBan.TabIndex = 65
        ' 
        ' Label16
        ' 
        Label16.Anchor = AnchorStyles.Right
        Label16.AutoSize = True
        Label16.Font = New Font("Segoe UI", 10.9439993F)
        Label16.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label16.Location = New Point(141, 208)
        Label16.Name = "Label16"
        Label16.Size = New Size(146, 25)
        Label16.TabIndex = 64
        Label16.Text = "Nơi gửi văn bản"
        ' 
        ' TableLayoutPanel6
        ' 
        TableLayoutPanel6.ColumnCount = 5
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32.3204422F))
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 5.6F))
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 4.8F))
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33F))
        TableLayoutPanel6.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20F))
        TableLayoutPanel6.Controls.Add(Com_NamCuaVanBan, 4, 0)
        TableLayoutPanel6.Controls.Add(Com_ThangCuaVanBan, 2, 0)
        TableLayoutPanel6.Controls.Add(Com_NgayCuaVanBan, 0, 0)
        TableLayoutPanel6.Controls.Add(Label14, 3, 0)
        TableLayoutPanel6.Controls.Add(Label15, 1, 0)
        TableLayoutPanel6.Dock = DockStyle.Fill
        TableLayoutPanel6.Location = New Point(293, 150)
        TableLayoutPanel6.Name = "TableLayoutPanel6"
        TableLayoutPanel6.RowCount = 1
        TableLayoutPanel6.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel6.Size = New Size(585, 43)
        TableLayoutPanel6.TabIndex = 63
        ' 
        ' Com_NamCuaVanBan
        ' 
        Com_NamCuaVanBan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_NamCuaVanBan.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_NamCuaVanBan.FormattingEnabled = True
        Com_NamCuaVanBan.Items.AddRange(New Object() {"Công văn", "Hướng dẫn", "Thông tư", "Kế hoạch", "Tài liệu khác"})
        Com_NamCuaVanBan.Location = New Point(394, 5)
        Com_NamCuaVanBan.Name = "Com_NamCuaVanBan"
        Com_NamCuaVanBan.Size = New Size(188, 33)
        Com_NamCuaVanBan.TabIndex = 38
        ' 
        ' Com_ThangCuaVanBan
        ' 
        Com_ThangCuaVanBan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_ThangCuaVanBan.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_ThangCuaVanBan.FormattingEnabled = True
        Com_ThangCuaVanBan.Items.AddRange(New Object() {"Công văn", "Hướng dẫn", "Thông tư", "Kế hoạch", "Tài liệu khác"})
        Com_ThangCuaVanBan.Location = New Point(222, 5)
        Com_ThangCuaVanBan.Name = "Com_ThangCuaVanBan"
        Com_ThangCuaVanBan.Size = New Size(139, 33)
        Com_ThangCuaVanBan.TabIndex = 37
        ' 
        ' Com_NgayCuaVanBan
        ' 
        Com_NgayCuaVanBan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_NgayCuaVanBan.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_NgayCuaVanBan.FormattingEnabled = True
        Com_NgayCuaVanBan.Items.AddRange(New Object() {"Công văn", "Hướng dẫn", "Thông tư", "Kế hoạch", "Tài liệu khác"})
        Com_NgayCuaVanBan.Location = New Point(3, 5)
        Com_NgayCuaVanBan.Name = "Com_NgayCuaVanBan"
        Com_NgayCuaVanBan.Size = New Size(181, 33)
        Com_NgayCuaVanBan.TabIndex = 36
        ' 
        ' Label14
        ' 
        Label14.Anchor = AnchorStyles.Right
        Label14.AutoSize = True
        Label14.Font = New Font("Segoe UI", 9.216F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label14.ForeColor = Color.Blue
        Label14.Location = New Point(372, 11)
        Label14.Name = "Label14"
        Label14.Size = New Size(16, 21)
        Label14.TabIndex = 35
        Label14.Text = "/"
        ' 
        ' Label15
        ' 
        Label15.Anchor = AnchorStyles.Right
        Label15.AutoSize = True
        Label15.Font = New Font("Segoe UI", 9.216F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label15.ForeColor = Color.Blue
        Label15.Location = New Point(200, 11)
        Label15.Name = "Label15"
        Label15.Size = New Size(16, 21)
        Label15.TabIndex = 33
        Label15.Text = "/"
        ' 
        ' Label13
        ' 
        Label13.Anchor = AnchorStyles.Right
        Label13.AutoSize = True
        Label13.Font = New Font("Segoe UI", 10.9439993F)
        Label13.ForeColor = Color.Blue
        Label13.Location = New Point(28, 159)
        Label13.Name = "Label13"
        Label13.Size = New Size(259, 25)
        Label13.TabIndex = 62
        Label13.Text = "Ngày tháng năm của văn bản"
        ' 
        ' Label7
        ' 
        Label7.Anchor = AnchorStyles.Right
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 10.9439993F)
        Label7.ForeColor = Color.Blue
        Label7.Location = New Point(113, 110)
        Label7.Name = "Label7"
        Label7.Size = New Size(174, 25)
        Label7.TabIndex = 31
        Label7.Text = "Số, ký hiệu văn bản"
        ' 
        ' Label12
        ' 
        Label12.Anchor = AnchorStyles.Right
        Label12.AutoSize = True
        Label12.Font = New Font("Segoe UI", 10.9439993F)
        Label12.ForeColor = Color.Blue
        Label12.Location = New Point(217, 61)
        Label12.Name = "Label12"
        Label12.Size = New Size(70, 25)
        Label12.TabIndex = 52
        Label12.Text = "Số đến"
        ' 
        ' TableLayoutPanel3
        ' 
        TableLayoutPanel3.ColumnCount = 5
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32.3204422F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 3.314917F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 26.4F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 5.2F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32.5966835F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20F))
        TableLayoutPanel3.Controls.Add(Com_NamDen, 4, 0)
        TableLayoutPanel3.Controls.Add(Com_ThangDen, 2, 0)
        TableLayoutPanel3.Controls.Add(Com_NgayDen, 0, 0)
        TableLayoutPanel3.Controls.Add(Label11, 3, 0)
        TableLayoutPanel3.Controls.Add(Label9, 1, 0)
        TableLayoutPanel3.Dock = DockStyle.Fill
        TableLayoutPanel3.Location = New Point(293, 3)
        TableLayoutPanel3.Name = "TableLayoutPanel3"
        TableLayoutPanel3.RowCount = 1
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel3.Size = New Size(585, 43)
        TableLayoutPanel3.TabIndex = 32
        ' 
        ' Com_NamDen
        ' 
        Com_NamDen.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_NamDen.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_NamDen.FormattingEnabled = True
        Com_NamDen.Items.AddRange(New Object() {"Công văn", "Hướng dẫn", "Thông tư", "Kế hoạch", "Tài liệu khác"})
        Com_NamDen.Location = New Point(395, 5)
        Com_NamDen.Name = "Com_NamDen"
        Com_NamDen.Size = New Size(187, 33)
        Com_NamDen.TabIndex = 38
        ' 
        ' Com_ThangDen
        ' 
        Com_ThangDen.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_ThangDen.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_ThangDen.FormattingEnabled = True
        Com_ThangDen.Items.AddRange(New Object() {"Công văn", "Hướng dẫn", "Thông tư", "Kế hoạch", "Tài liệu khác"})
        Com_ThangDen.Location = New Point(211, 5)
        Com_ThangDen.Name = "Com_ThangDen"
        Com_ThangDen.Size = New Size(148, 33)
        Com_ThangDen.TabIndex = 37
        ' 
        ' Com_NgayDen
        ' 
        Com_NgayDen.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_NgayDen.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_NgayDen.FormattingEnabled = True
        Com_NgayDen.Items.AddRange(New Object() {"Công văn", "Hướng dẫn", "Thông tư", "Kế hoạch", "Tài liệu khác"})
        Com_NgayDen.Location = New Point(3, 5)
        Com_NgayDen.Name = "Com_NgayDen"
        Com_NgayDen.Size = New Size(183, 33)
        Com_NgayDen.TabIndex = 36
        ' 
        ' Label11
        ' 
        Label11.Anchor = AnchorStyles.Right
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 9.216F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = Color.Blue
        Label11.Location = New Point(373, 11)
        Label11.Name = "Label11"
        Label11.Size = New Size(16, 21)
        Label11.TabIndex = 35
        Label11.Text = "/"
        ' 
        ' Label9
        ' 
        Label9.Anchor = AnchorStyles.Right
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 9.216F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.Blue
        Label9.Location = New Point(192, 11)
        Label9.Name = "Label9"
        Label9.Size = New Size(13, 21)
        Label9.TabIndex = 33
        Label9.Text = "/"
        ' 
        ' Label10
        ' 
        Label10.Anchor = AnchorStyles.Right
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 10.9439993F)
        Label10.ForeColor = Color.Blue
        Label10.Location = New Point(98, 12)
        Label10.Name = "Label10"
        Label10.Size = New Size(189, 25)
        Label10.TabIndex = 33
        Label10.Text = "Ngày tháng năm đến"
        ' 
        ' Com_NoiNhanHoacNguoiNhan
        ' 
        Com_NoiNhanHoacNguoiNhan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_NoiNhanHoacNguoiNhan.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_NoiNhanHoacNguoiNhan.FormattingEnabled = True
        Com_NoiNhanHoacNguoiNhan.Items.AddRange(New Object() {"Tổ Tham mưu", "Tổ Chính trị", "Tổ Hậu cần", "Tổ Hậu cần", "Tổ Tham mưu - Chính trị", "Đại đội 1", "Đại đội 2", "Đại đội 3", "Đại đội 4", "Đại đội Cơ giới", "Đại đội Nghi lễ", "Đội đặc nhiệm", "Tiểu đoàn 1", "Tiểu đoàn 2", "Tiểu đoàn 3", "Tiểu đoàn 4", "Tiểu đoàn BVMT & BVHĐB"})
        Com_NoiNhanHoacNguoiNhan.Location = New Point(293, 511)
        Com_NoiNhanHoacNguoiNhan.Name = "Com_NoiNhanHoacNguoiNhan"
        Com_NoiNhanHoacNguoiNhan.Size = New Size(585, 33)
        Com_NoiNhanHoacNguoiNhan.TabIndex = 56
        ' 
        ' TableLayoutPanel4
        ' 
        TableLayoutPanel4.ColumnCount = 3
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 48.2112427F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 2.21465087F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 49.5741043F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20F))
        TableLayoutPanel4.Controls.Add(KryptonButton1_LamSachForm, 0, 0)
        TableLayoutPanel4.Controls.Add(KryptonButton1_LuuThongTin, 2, 0)
        TableLayoutPanel4.Dock = DockStyle.Fill
        TableLayoutPanel4.Location = New Point(293, 653)
        TableLayoutPanel4.Name = "TableLayoutPanel4"
        TableLayoutPanel4.RowCount = 1
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel4.Size = New Size(585, 47)
        TableLayoutPanel4.TabIndex = 59
        ' 
        ' KryptonButton1_LamSachForm
        ' 
        KryptonButton1_LamSachForm.Anchor = AnchorStyles.None
        KryptonButton1_LamSachForm.CornerRoundingRadius = -1F
        KryptonButton1_LamSachForm.Location = New Point(80, 9)
        KryptonButton1_LamSachForm.Name = "KryptonButton1_LamSachForm"
        KryptonButton1_LamSachForm.Size = New Size(122, 29)
        KryptonButton1_LamSachForm.TabIndex = 21
        KryptonButton1_LamSachForm.Values.Text = "Làm mới"
        ' 
        ' KryptonButton1_LuuThongTin
        ' 
        KryptonButton1_LuuThongTin.Anchor = AnchorStyles.None
        KryptonButton1_LuuThongTin.CornerRoundingRadius = -1F
        KryptonButton1_LuuThongTin.Location = New Point(378, 9)
        KryptonButton1_LuuThongTin.Name = "KryptonButton1_LuuThongTin"
        KryptonButton1_LuuThongTin.Size = New Size(122, 29)
        KryptonButton1_LuuThongTin.TabIndex = 20
        KryptonButton1_LuuThongTin.Values.Text = "Lưu"
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Right
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 10.9439993F)
        Label2.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label2.Location = New Point(119, 361)
        Label2.Name = "Label2"
        Label2.Size = New Size(168, 25)
        Label2.TabIndex = 23
        Label2.Text = "Trích yếu nội dung"
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Right
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 10.9439993F)
        Label1.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label1.Location = New Point(208, 257)
        Label1.Name = "Label1"
        Label1.Size = New Size(79, 25)
        Label1.TabIndex = 22
        Label1.Text = "Thể loại"
        ' 
        ' Com_TheLoai
        ' 
        Com_TheLoai.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_TheLoai.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_TheLoai.FormattingEnabled = True
        Com_TheLoai.Items.AddRange(New Object() {"Báo cáo", "Biên bản", "Chỉ thị", "Công văn", "Giấy khen", "Giấy mời", "Hướng dẫn", "Kế hoạch", "Lịch trực tuần", "Nghị quyết", "Quyết định", "Quy chế", "Quy định", "Thư mời", "Thông báo", "Thông tư", "Tờ trình"})
        Com_TheLoai.Location = New Point(293, 253)
        Com_TheLoai.Name = "Com_TheLoai"
        Com_TheLoai.Size = New Size(585, 33)
        Com_TheLoai.TabIndex = 54
        ' 
        ' Label5
        ' 
        Label5.Anchor = AnchorStyles.Right
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 10.9439993F)
        Label5.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label5.Location = New Point(110, 466)
        Label5.Name = "Label5"
        Label5.Size = New Size(177, 25)
        Label5.TabIndex = 60
        Label5.Text = "Ý kiến của lãnh đạo"
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 3
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32.02479F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1.615799F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 66.42729F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20F))
        TableLayoutPanel2.Controls.Add(KryptonTextBox2_SoVanBan, 0, 0)
        TableLayoutPanel2.Controls.Add(Com_KyHieuVanBan, 2, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(293, 101)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 1
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.Size = New Size(585, 43)
        TableLayoutPanel2.TabIndex = 30
        ' 
        ' KryptonTextBox2_SoVanBan
        ' 
        KryptonTextBox2_SoVanBan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        KryptonTextBox2_SoVanBan.Location = New Point(3, 5)
        KryptonTextBox2_SoVanBan.Name = "KryptonTextBox2_SoVanBan"
        KryptonTextBox2_SoVanBan.Size = New Size(181, 33)
        KryptonTextBox2_SoVanBan.StateCommon.Content.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        KryptonTextBox2_SoVanBan.TabIndex = 54
        ' 
        ' Com_KyHieuVanBan
        ' 
        Com_KyHieuVanBan.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_KyHieuVanBan.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_KyHieuVanBan.FormattingEnabled = True
        Com_KyHieuVanBan.Items.AddRange(New Object() {"Công văn", "Hướng dẫn", "Thông tư", "Kế hoạch", "Tài liệu khác"})
        Com_KyHieuVanBan.Location = New Point(199, 5)
        Com_KyHieuVanBan.Name = "Com_KyHieuVanBan"
        Com_KyHieuVanBan.Size = New Size(383, 33)
        Com_KyHieuVanBan.TabIndex = 34
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 3
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32.549942F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 66.15746F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1.21506679F))
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 1, 2)
        TableLayoutPanel1.Controls.Add(Label5, 0, 7)
        TableLayoutPanel1.Controls.Add(Com_TheLoai, 1, 5)
        TableLayoutPanel1.Controls.Add(Label1, 0, 5)
        TableLayoutPanel1.Controls.Add(Label2, 0, 6)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel4, 1, 11)
        TableLayoutPanel1.Controls.Add(Com_NoiNhanHoacNguoiNhan, 1, 8)
        TableLayoutPanel1.Controls.Add(Label10, 0, 0)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel3, 1, 0)
        TableLayoutPanel1.Controls.Add(KryptonTextBox1_SoDen, 1, 1)
        TableLayoutPanel1.Controls.Add(Label12, 0, 1)
        TableLayoutPanel1.Controls.Add(Label7, 0, 2)
        TableLayoutPanel1.Controls.Add(Label13, 0, 3)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel6, 1, 3)
        TableLayoutPanel1.Controls.Add(Label16, 0, 4)
        TableLayoutPanel1.Controls.Add(Com_NoiGuiVanBan, 1, 4)
        TableLayoutPanel1.Controls.Add(Label3, 0, 8)
        TableLayoutPanel1.Controls.Add(Label19, 0, 9)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel5, 1, 9)
        TableLayoutPanel1.Controls.Add(Label4, 0, 10)
        TableLayoutPanel1.Controls.Add(Label20_Thongbao, 0, 11)
        TableLayoutPanel1.Controls.Add(KryptonTextBox1_YKienCuaLanhDao, 1, 7)
        TableLayoutPanel1.Controls.Add(KryptonTextBox1_GhiChu, 1, 10)
        TableLayoutPanel1.Controls.Add(RichTextBox1_VeViec, 1, 6)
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
        TableLayoutPanel1.Size = New Size(893, 703)
        TableLayoutPanel1.TabIndex = 17
        ' 
        ' KryptonTextBox1_SoDen
        ' 
        KryptonTextBox1_SoDen.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        KryptonTextBox1_SoDen.Location = New Point(293, 57)
        KryptonTextBox1_SoDen.Name = "KryptonTextBox1_SoDen"
        KryptonTextBox1_SoDen.Size = New Size(585, 33)
        KryptonTextBox1_SoDen.StateCommon.Content.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        KryptonTextBox1_SoDen.TabIndex = 53
        ' 
        ' KryptonTextBox1_YKienCuaLanhDao
        ' 
        KryptonTextBox1_YKienCuaLanhDao.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        KryptonTextBox1_YKienCuaLanhDao.Location = New Point(293, 462)
        KryptonTextBox1_YKienCuaLanhDao.Name = "KryptonTextBox1_YKienCuaLanhDao"
        KryptonTextBox1_YKienCuaLanhDao.Size = New Size(585, 33)
        KryptonTextBox1_YKienCuaLanhDao.StateCommon.Content.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        KryptonTextBox1_YKienCuaLanhDao.TabIndex = 68
        ' 
        ' KryptonTextBox1_GhiChu
        ' 
        KryptonTextBox1_GhiChu.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        KryptonTextBox1_GhiChu.Location = New Point(293, 609)
        KryptonTextBox1_GhiChu.Name = "KryptonTextBox1_GhiChu"
        KryptonTextBox1_GhiChu.Size = New Size(585, 33)
        KryptonTextBox1_GhiChu.StateCommon.Content.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        KryptonTextBox1_GhiChu.TabIndex = 69
        ' 
        ' RichTextBox1_VeViec
        ' 
        RichTextBox1_VeViec.Dock = DockStyle.Fill
        RichTextBox1_VeViec.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1_VeViec.Location = New Point(293, 297)
        RichTextBox1_VeViec.Name = "RichTextBox1_VeViec"
        RichTextBox1_VeViec.Size = New Size(585, 154)
        RichTextBox1_VeViec.TabIndex = 70
        RichTextBox1_VeViec.Text = ""
        ' 
        ' Form20
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(893, 703)
        Controls.Add(TableLayoutPanel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form20"
        Text = "Tạo mới"
        TableLayoutPanel5.ResumeLayout(False)
        TableLayoutPanel5.PerformLayout()
        TableLayoutPanel6.ResumeLayout(False)
        TableLayoutPanel6.PerformLayout()
        TableLayoutPanel3.ResumeLayout(False)
        TableLayoutPanel3.PerformLayout()
        TableLayoutPanel4.ResumeLayout(False)
        TableLayoutPanel2.ResumeLayout(False)
        TableLayoutPanel2.PerformLayout()
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Label20_Thongbao As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TableLayoutPanel5 As TableLayoutPanel
    Friend WithEvents Com_NamNhan As ComboBox
    Friend WithEvents Com_ThangNhan As ComboBox
    Friend WithEvents Com_NgayNhan As ComboBox
    Friend WithEvents Label17 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Com_NoiGuiVanBan As ComboBox
    Friend WithEvents Label16 As Label
    Friend WithEvents TableLayoutPanel6 As TableLayoutPanel
    Friend WithEvents Com_NamCuaVanBan As ComboBox
    Friend WithEvents Com_ThangCuaVanBan As ComboBox
    Friend WithEvents Com_NgayCuaVanBan As ComboBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents Com_NamDen As ComboBox
    Friend WithEvents Com_ThangDen As ComboBox
    Friend WithEvents Com_NgayDen As ComboBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Com_NoiNhanHoacNguoiNhan As ComboBox
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents KryptonButton1_LamSachForm As Krypton.Toolkit.KryptonButton
    Friend WithEvents KryptonButton1_LuuThongTin As Krypton.Toolkit.KryptonButton
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Com_TheLoai As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents KryptonTextBox2_SoVanBan As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents Com_KyHieuVanBan As ComboBox
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents KryptonTextBox1_SoDen As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents KryptonTextBox1_YKienCuaLanhDao As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents KryptonTextBox1_GhiChu As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Com_DonViSoanThao As ComboBox
    Friend WithEvents Com_SoBanDongDau As ComboBox
    Friend WithEvents Com_NguoiKy As ComboBox
    Friend WithEvents RichTextBox1_VeViec As RichTextBox
End Class
