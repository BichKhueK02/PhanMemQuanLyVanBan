<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form2))
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New DataVisualization.Charting.Legend()
        Dim Series1 As System.Windows.Forms.DataVisualization.Charting.Series = New DataVisualization.Charting.Series()
        MenuStrip1 = New MenuStrip()
        CoSoDuLieu = New ToolStripMenuItem()
        KiemTraTaiNguyen = New ToolStripMenuItem()
        KiemTraKetNoiCoSoDuLieu = New ToolStripMenuItem()
        HoTroKhaiThacCSDL = New ToolStripMenuItem()
        CaiDat = New ToolStripMenuItem()
        SaoLuu = New ToolStripMenuItem()
        KhoiPhucDuLieuNguoiDung = New ToolStripMenuItem()
        CôngCụToolStripMenuItem = New ToolStripMenuItem()
        HỗTrợToolStripMenuItem = New ToolStripMenuItem()
        MaHoaThuMucChiaSe = New ToolStripMenuItem()
        GiaiMaThuMucChiSe = New ToolStripMenuItem()
        KiemTraTuongThich = New ToolStripMenuItem()
        ThongTinUngDung = New ToolStripMenuItem()
        ThongTinNguoiTrien = New ToolStripMenuItem()
        Timer1 = New Timer(components)
        XuatDuLieuAnToan = New ToolStripMenuItem()
        ToolTip1 = New ToolTip(components)
        miniToolStrip = New ToolStrip()
        StatusStrip2 = New StatusStrip()
        ToolStripStatusLabel1 = New ToolStripStatusLabel()
        SplitContainer1 = New SplitContainer()
        KryptonDataGridView1 = New Krypton.Toolkit.KryptonDataGridView()
        TableLayoutPanel1 = New TableLayoutPanel()
        Label1 = New Label()
        Chart1 = New DataVisualization.Charting.Chart()
        BackgroundWorker1 = New ComponentModel.BackgroundWorker()
        MenuStrip1.SuspendLayout()
        StatusStrip2.SuspendLayout()
        CType(SplitContainer1, ComponentModel.ISupportInitialize).BeginInit()
        SplitContainer1.Panel1.SuspendLayout()
        SplitContainer1.Panel2.SuspendLayout()
        SplitContainer1.SuspendLayout()
        CType(KryptonDataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel1.SuspendLayout()
        CType(Chart1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(255))
        MenuStrip1.Font = New Font("Segoe UI", 9.216F)
        MenuStrip1.ImageScalingSize = New Size(25, 25)
        MenuStrip1.Items.AddRange(New ToolStripItem() {CoSoDuLieu, CaiDat, HỗTrợToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1369, 38)
        MenuStrip1.TabIndex = 4
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' CoSoDuLieu
        ' 
        CoSoDuLieu.DropDownItems.AddRange(New ToolStripItem() {KiemTraTaiNguyen, KiemTraKetNoiCoSoDuLieu, HoTroKhaiThacCSDL})
        CoSoDuLieu.Font = New Font("Segoe UI", 12.096F)
        CoSoDuLieu.Image = My.Resources.Resources.PC44
        CoSoDuLieu.Name = "CoSoDuLieu"
        CoSoDuLieu.Size = New Size(175, 34)
        CoSoDuLieu.Text = "Cơ sở dữ liệu"
        ' 
        ' KiemTraTaiNguyen
        ' 
        KiemTraTaiNguyen.Image = CType(resources.GetObject("KiemTraTaiNguyen.Image"), Image)
        KiemTraTaiNguyen.Name = "KiemTraTaiNguyen"
        KiemTraTaiNguyen.Size = New Size(334, 34)
        KiemTraTaiNguyen.Text = "1. Kiểm tra tài nguyên"
        ' 
        ' KiemTraKetNoiCoSoDuLieu
        ' 
        KiemTraKetNoiCoSoDuLieu.Image = CType(resources.GetObject("KiemTraKetNoiCoSoDuLieu.Image"), Image)
        KiemTraKetNoiCoSoDuLieu.Name = "KiemTraKetNoiCoSoDuLieu"
        KiemTraKetNoiCoSoDuLieu.Size = New Size(334, 34)
        KiemTraKetNoiCoSoDuLieu.Text = "2. Kiểm tra kết nối"
        ' 
        ' HoTroKhaiThacCSDL
        ' 
        HoTroKhaiThacCSDL.Image = My.Resources.Resources.PC35
        HoTroKhaiThacCSDL.Name = "HoTroKhaiThacCSDL"
        HoTroKhaiThacCSDL.Size = New Size(334, 34)
        HoTroKhaiThacCSDL.Text = "3. Cấu hình cơ sở dữ liệu"
        ' 
        ' CaiDat
        ' 
        CaiDat.DropDownItems.AddRange(New ToolStripItem() {SaoLuu, KhoiPhucDuLieuNguoiDung, CôngCụToolStripMenuItem})
        CaiDat.Font = New Font("Segoe UI", 12.096F)
        CaiDat.Image = CType(resources.GetObject("CaiDat.Image"), Image)
        CaiDat.Name = "CaiDat"
        CaiDat.Size = New Size(129, 34)
        CaiDat.Text = "Công cụ"
        ' 
        ' SaoLuu
        ' 
        SaoLuu.Image = My.Resources.Resources.PC301
        SaoLuu.Name = "SaoLuu"
        SaoLuu.Size = New Size(401, 34)
        SaoLuu.Text = "1. Sao lưu dữ liệu người dùng"
        ' 
        ' KhoiPhucDuLieuNguoiDung
        ' 
        KhoiPhucDuLieuNguoiDung.Image = My.Resources.Resources.KhoiPhucCSDL11
        KhoiPhucDuLieuNguoiDung.Name = "KhoiPhucDuLieuNguoiDung"
        KhoiPhucDuLieuNguoiDung.Size = New Size(401, 34)
        KhoiPhucDuLieuNguoiDung.Text = "2. Khôi phục dữ liệu người dùng"
        ' 
        ' CôngCụToolStripMenuItem
        ' 
        CôngCụToolStripMenuItem.Name = "CôngCụToolStripMenuItem"
        CôngCụToolStripMenuItem.Size = New Size(401, 34)
        CôngCụToolStripMenuItem.Text = "Công cụ"
        ' 
        ' HỗTrợToolStripMenuItem
        ' 
        HỗTrợToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {MaHoaThuMucChiaSe, GiaiMaThuMucChiSe, KiemTraTuongThich, ThongTinUngDung, ThongTinNguoiTrien})
        HỗTrợToolStripMenuItem.Font = New Font("Segoe UI", 12.096F)
        HỗTrợToolStripMenuItem.Image = My.Resources.Resources.PC32
        HỗTrợToolStripMenuItem.Name = "HỗTrợToolStripMenuItem"
        HỗTrợToolStripMenuItem.Size = New Size(112, 34)
        HỗTrợToolStripMenuItem.Text = "Hỗ trợ"
        ' 
        ' MaHoaThuMucChiaSe
        ' 
        MaHoaThuMucChiaSe.Image = CType(resources.GetObject("MaHoaThuMucChiaSe.Image"), Image)
        MaHoaThuMucChiaSe.Name = "MaHoaThuMucChiaSe"
        MaHoaThuMucChiaSe.Size = New Size(358, 34)
        MaHoaThuMucChiaSe.Text = "1. Mã hóa thư mục gửi đi"
        ' 
        ' GiaiMaThuMucChiSe
        ' 
        GiaiMaThuMucChiSe.Image = CType(resources.GetObject("GiaiMaThuMucChiSe.Image"), Image)
        GiaiMaThuMucChiSe.Name = "GiaiMaThuMucChiSe"
        GiaiMaThuMucChiSe.Size = New Size(358, 34)
        GiaiMaThuMucChiSe.Text = "2. Giải mã thư mục nhận về"
        ' 
        ' KiemTraTuongThich
        ' 
        KiemTraTuongThich.Image = My.Resources.Resources.z6538321939829_df8bbfb8d15f4dce3b04148562a9bad1_removebg_preview
        KiemTraTuongThich.Name = "KiemTraTuongThich"
        KiemTraTuongThich.Size = New Size(358, 34)
        KiemTraTuongThich.Text = "3. Kiểm tra tương thích"
        ' 
        ' ThongTinUngDung
        ' 
        ThongTinUngDung.Image = My.Resources.Resources.PC29
        ThongTinUngDung.Name = "ThongTinUngDung"
        ThongTinUngDung.Size = New Size(358, 34)
        ThongTinUngDung.Text = "4. Thông tin phần mềm"
        ' 
        ' ThongTinNguoiTrien
        ' 
        ThongTinNguoiTrien.Image = My.Resources.Resources.ICON_ADMIN_removebg_preview12
        ThongTinNguoiTrien.Name = "ThongTinNguoiTrien"
        ThongTinNguoiTrien.Size = New Size(358, 34)
        ThongTinNguoiTrien.Text = "5. Thông tin Admin"
        ' 
        ' XuatDuLieuAnToan
        ' 
        XuatDuLieuAnToan.Name = "XuatDuLieuAnToan"
        XuatDuLieuAnToan.Size = New Size(372, 34)
        XuatDuLieuAnToan.Text = "1. Xuất dữ liệu an toàn"
        ' 
        ' miniToolStrip
        ' 
        miniToolStrip.AccessibleName = "New item selection"
        miniToolStrip.AccessibleRole = AccessibleRole.ButtonDropDown
        miniToolStrip.AutoSize = False
        miniToolStrip.CanOverflow = False
        miniToolStrip.Dock = DockStyle.None
        miniToolStrip.Font = New Font("Segoe UI", 9.216F)
        miniToolStrip.GripStyle = ToolStripGripStyle.Hidden
        miniToolStrip.ImageScalingSize = New Size(21, 21)
        miniToolStrip.Location = New Point(412, 8)
        miniToolStrip.Name = "miniToolStrip"
        miniToolStrip.Size = New Size(570, 42)
        miniToolStrip.TabIndex = 2
        ' 
        ' StatusStrip2
        ' 
        StatusStrip2.ImageScalingSize = New Size(21, 21)
        StatusStrip2.Items.AddRange(New ToolStripItem() {ToolStripStatusLabel1})
        StatusStrip2.Location = New Point(0, 863)
        StatusStrip2.Name = "StatusStrip2"
        StatusStrip2.Size = New Size(1369, 28)
        StatusStrip2.TabIndex = 7
        StatusStrip2.Text = "StatusStrip2"
        ' 
        ' ToolStripStatusLabel1
        ' 
        ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        ToolStripStatusLabel1.Size = New Size(56, 21)
        ToolStripStatusLabel1.Text = "Admin"
        ' 
        ' SplitContainer1
        ' 
        SplitContainer1.Dock = DockStyle.Fill
        SplitContainer1.Location = New Point(0, 38)
        SplitContainer1.Name = "SplitContainer1"
        SplitContainer1.Orientation = Orientation.Horizontal
        ' 
        ' SplitContainer1.Panel1
        ' 
        SplitContainer1.Panel1.Controls.Add(KryptonDataGridView1)
        ' 
        ' SplitContainer1.Panel2
        ' 
        SplitContainer1.Panel2.Controls.Add(TableLayoutPanel1)
        SplitContainer1.Size = New Size(1369, 825)
        SplitContainer1.SplitterDistance = 170
        SplitContainer1.TabIndex = 8
        ' 
        ' KryptonDataGridView1
        ' 
        KryptonDataGridView1.ColumnHeadersHeight = 39
        KryptonDataGridView1.Dock = DockStyle.Fill
        KryptonDataGridView1.Location = New Point(0, 0)
        KryptonDataGridView1.Name = "KryptonDataGridView1"
        KryptonDataGridView1.RowHeadersWidth = 53
        KryptonDataGridView1.Size = New Size(1369, 170)
        KryptonDataGridView1.TabIndex = 0
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 1
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel1.Controls.Add(Label1, 0, 0)
        TableLayoutPanel1.Controls.Add(Chart1, 0, 1)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 2
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 6.58082962F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 93.41917F))
        TableLayoutPanel1.Size = New Size(1369, 651)
        TableLayoutPanel1.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Left
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 9.792F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Red
        Label1.Location = New Point(3, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(318, 23)
        Label1.TabIndex = 0
        Label1.Text = "Biểu đồ thống kê thể loại Công văn đến"
        ' 
        ' Chart1
        ' 
        ChartArea1.Name = "ChartArea1"
        Chart1.ChartAreas.Add(ChartArea1)
        Chart1.Dock = DockStyle.Fill
        Legend1.Name = "Legend1"
        Chart1.Legends.Add(Legend1)
        Chart1.Location = New Point(3, 45)
        Chart1.Name = "Chart1"
        Series1.ChartArea = "ChartArea1"
        Series1.Legend = "Legend1"
        Series1.Name = "Series1"
        Chart1.Series.Add(Series1)
        Chart1.Size = New Size(1363, 603)
        Chart1.TabIndex = 1
        Chart1.Text = "Chart1"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.Control
        ClientSize = New Size(1369, 891)
        Controls.Add(SplitContainer1)
        Controls.Add(StatusStrip2)
        Controls.Add(MenuStrip1)
        Cursor = Cursors.Hand
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form2"
        Text = "Phần mềm quản lý văn bản"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        StatusStrip2.ResumeLayout(False)
        StatusStrip2.PerformLayout()
        SplitContainer1.Panel1.ResumeLayout(False)
        SplitContainer1.Panel2.ResumeLayout(False)
        CType(SplitContainer1, ComponentModel.ISupportInitialize).EndInit()
        SplitContainer1.ResumeLayout(False)
        CType(KryptonDataGridView1, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        CType(Chart1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Btn_XoaHoSo As Button
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents CaiDat As ToolStripMenuItem
    Friend WithEvents HỗTrợToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ThongTinUngDung As ToolStripMenuItem
    Friend WithEvents ThongTinNguoiTrien As ToolStripMenuItem
    Friend WithEvents XemCoSoDuLieuB5 As ToolStripMenuItem
    Friend WithEvents SaoLuu As ToolStripMenuItem
    Friend WithEvents Timer1 As Timer
    Friend WithEvents CoSoDuLieu As ToolStripMenuItem
    Friend WithEvents KiemTraKetNoiCoSoDuLieu As ToolStripMenuItem
    Friend WithEvents KhoiPhucDuLieuNguoiDung As ToolStripMenuItem
    Friend WithEvents HoTroKhaiThacCSDL As ToolStripMenuItem
    Friend WithEvents KiemTraTuongThich As ToolStripMenuItem
    Friend WithEvents XuatDuLieuAnToan As ToolStripMenuItem
    Friend WithEvents KhoiPhucDuLieuAnToan As ToolStripMenuItem
    Friend WithEvents KhôiPhụcDữLiệuAnToànToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents lblTime As ToolStripStatusLabel
    Friend WithEvents GiaiMaThuMucChiSe As ToolStripMenuItem
    Friend WithEvents MaHoaThuMucChiaSe As ToolStripMenuItem
    Friend WithEvents KiemTraTaiNguyen As ToolStripMenuItem
    Friend WithEvents XemHuongDanThamTra As ToolStripMenuItem
    Friend WithEvents miniToolStrip As ToolStrip
    Friend WithEvents CôngCụToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StatusStrip2 As StatusStrip
    Friend WithEvents ToolStripStatusLabel1 As ToolStripStatusLabel
    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents KryptonDataGridView1 As Krypton.Toolkit.KryptonDataGridView
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Label1 As Label
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Chart1 As DataVisualization.Charting.Chart
End Class
