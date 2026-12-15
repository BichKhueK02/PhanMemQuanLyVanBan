<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form4))
        PictureBox1 = New PictureBox()
        TableLayoutPanel4 = New TableLayoutPanel()
        KryptonDataGridView1 = New Krypton.Toolkit.KryptonDataGridView()
        TableLayoutPanel1 = New TableLayoutPanel()
        ToolStrip1 = New ToolStrip()
        ToolStripLabel1_ThemVanBan = New ToolStripLabel()
        ToolStripButton1_ThemVanBan = New ToolStripButton()
        ToolStripLabel2 = New ToolStripLabel()
        ToolStripButton2_BtnPrev = New ToolStripButton()
        ToolStripLabel3 = New ToolStripLabel()
        ToolStripButton3_BtnNext = New ToolStripButton()
        ToolStripLabel1 = New ToolStripLabel()
        ToolStripTextBox1_TimKiem = New ToolStripTextBox()
        ToolStripButton1_TimKiemVanBan = New ToolStripButton()
        ToolStripButton1_XoaTimKiem = New ToolStripButton()
        KryptonToolStrip1 = New Krypton.Toolkit.KryptonToolStrip()
        lblUser = New ToolStripLabel()
        lblCount = New ToolStripLabel()
        lblStatus = New ToolStripLabel()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        TroVeTrangChu_ToolStripMenuItem = New ToolStripMenuItem()
        ThemVanBan_ToolStripMenuItem = New ToolStripMenuItem()
        TroLaiTrangTruoc_ToolStripMenuItem = New ToolStripMenuItem()
        TrangTiepTheo_ToolStripMenuItem = New ToolStripMenuItem()
        ToolStripMenuItem1_XuatDuLieu = New ToolStripMenuItem()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel4.SuspendLayout()
        CType(KryptonDataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel1.SuspendLayout()
        ToolStrip1.SuspendLayout()
        KryptonToolStrip1.SuspendLayout()
        ContextMenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(11, 3)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(72, 26)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 16
        PictureBox1.TabStop = False
        ' 
        ' TableLayoutPanel4
        ' 
        TableLayoutPanel4.ColumnCount = 1
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel4.Controls.Add(KryptonDataGridView1, 0, 1)
        TableLayoutPanel4.Controls.Add(TableLayoutPanel1, 0, 0)
        TableLayoutPanel4.Dock = DockStyle.Fill
        TableLayoutPanel4.Location = New Point(0, 0)
        TableLayoutPanel4.Name = "TableLayoutPanel4"
        TableLayoutPanel4.RowCount = 2
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 6.179389F))
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 93.8206F))
        TableLayoutPanel4.Size = New Size(1471, 629)
        TableLayoutPanel4.TabIndex = 17
        ' 
        ' KryptonDataGridView1
        ' 
        KryptonDataGridView1.ColumnHeadersHeight = 39
        KryptonDataGridView1.Dock = DockStyle.Fill
        KryptonDataGridView1.Location = New Point(3, 41)
        KryptonDataGridView1.Name = "KryptonDataGridView1"
        KryptonDataGridView1.RowHeadersWidth = 53
        KryptonDataGridView1.Size = New Size(1465, 585)
        KryptonDataGridView1.TabIndex = 16
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 2
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 6.521739F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 93.4782639F))
        TableLayoutPanel1.Controls.Add(ToolStrip1, 1, 0)
        TableLayoutPanel1.Controls.Add(PictureBox1, 0, 0)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(3, 3)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 1
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel1.Size = New Size(1465, 32)
        TableLayoutPanel1.TabIndex = 17
        ' 
        ' ToolStrip1
        ' 
        ToolStrip1.Dock = DockStyle.Fill
        ToolStrip1.Font = New Font("Segoe UI", 9.216F)
        ToolStrip1.ImageScalingSize = New Size(28, 28)
        ToolStrip1.Items.AddRange(New ToolStripItem() {ToolStripLabel1_ThemVanBan, ToolStripButton1_ThemVanBan, ToolStripLabel2, ToolStripButton2_BtnPrev, ToolStripLabel3, ToolStripButton3_BtnNext, ToolStripLabel1, ToolStripTextBox1_TimKiem, ToolStripButton1_TimKiemVanBan, ToolStripButton1_XoaTimKiem})
        ToolStrip1.Location = New Point(95, 0)
        ToolStrip1.Name = "ToolStrip1"
        ToolStrip1.Size = New Size(1370, 32)
        ToolStrip1.TabIndex = 18
        ToolStrip1.Text = "ToolStrip1"
        ' 
        ' ToolStripLabel1_ThemVanBan
        ' 
        ToolStripLabel1_ThemVanBan.Name = "ToolStripLabel1_ThemVanBan"
        ToolStripLabel1_ThemVanBan.Size = New Size(148, 28)
        ToolStripLabel1_ThemVanBan.Text = "          Thêm văn bản"
        ' 
        ' ToolStripButton1_ThemVanBan
        ' 
        ToolStripButton1_ThemVanBan.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton1_ThemVanBan.Image = CType(resources.GetObject("ToolStripButton1_ThemVanBan.Image"), Image)
        ToolStripButton1_ThemVanBan.ImageTransparentColor = Color.Magenta
        ToolStripButton1_ThemVanBan.Name = "ToolStripButton1_ThemVanBan"
        ToolStripButton1_ThemVanBan.Size = New Size(32, 28)
        ToolStripButton1_ThemVanBan.Text = "Thêm văn bản"
        ' 
        ' ToolStripLabel2
        ' 
        ToolStripLabel2.Name = "ToolStripLabel2"
        ToolStripLabel2.Size = New Size(175, 28)
        ToolStripLabel2.Text = "          Trở về trang trước"
        ' 
        ' ToolStripButton2_BtnPrev
        ' 
        ToolStripButton2_BtnPrev.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton2_BtnPrev.Image = CType(resources.GetObject("ToolStripButton2_BtnPrev.Image"), Image)
        ToolStripButton2_BtnPrev.ImageTransparentColor = Color.Magenta
        ToolStripButton2_BtnPrev.Name = "ToolStripButton2_BtnPrev"
        ToolStripButton2_BtnPrev.Size = New Size(32, 28)
        ToolStripButton2_BtnPrev.Text = "Trở về trang trước"
        ' 
        ' ToolStripLabel3
        ' 
        ToolStripLabel3.Name = "ToolStripLabel3"
        ToolStripLabel3.Size = New Size(154, 28)
        ToolStripLabel3.Text = "          Trang tiếp theo"
        ' 
        ' ToolStripButton3_BtnNext
        ' 
        ToolStripButton3_BtnNext.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton3_BtnNext.Image = CType(resources.GetObject("ToolStripButton3_BtnNext.Image"), Image)
        ToolStripButton3_BtnNext.ImageTransparentColor = Color.Magenta
        ToolStripButton3_BtnNext.Name = "ToolStripButton3_BtnNext"
        ToolStripButton3_BtnNext.Size = New Size(32, 28)
        ToolStripButton3_BtnNext.Text = "Đi đến trang tiếp theo"
        ' 
        ' ToolStripLabel1
        ' 
        ToolStripLabel1.Name = "ToolStripLabel1"
        ToolStripLabel1.Size = New Size(441, 28)
        ToolStripLabel1.Text = "           Nhập thông tin tên (hoặc trích yếu văn bản) để tìm kiếm"
        ' 
        ' ToolStripTextBox1_TimKiem
        ' 
        ToolStripTextBox1_TimKiem.Name = "ToolStripTextBox1_TimKiem"
        ToolStripTextBox1_TimKiem.Size = New Size(240, 32)
        ' 
        ' ToolStripButton1_TimKiemVanBan
        ' 
        ToolStripButton1_TimKiemVanBan.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton1_TimKiemVanBan.Image = CType(resources.GetObject("ToolStripButton1_TimKiemVanBan.Image"), Image)
        ToolStripButton1_TimKiemVanBan.ImageTransparentColor = Color.Magenta
        ToolStripButton1_TimKiemVanBan.Name = "ToolStripButton1_TimKiemVanBan"
        ToolStripButton1_TimKiemVanBan.Size = New Size(32, 28)
        ToolStripButton1_TimKiemVanBan.Text = "Tìm kiếm văn bản"
        ' 
        ' ToolStripButton1_XoaTimKiem
        ' 
        ToolStripButton1_XoaTimKiem.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton1_XoaTimKiem.Image = CType(resources.GetObject("ToolStripButton1_XoaTimKiem.Image"), Image)
        ToolStripButton1_XoaTimKiem.ImageTransparentColor = Color.Magenta
        ToolStripButton1_XoaTimKiem.Name = "ToolStripButton1_XoaTimKiem"
        ToolStripButton1_XoaTimKiem.Size = New Size(32, 28)
        ToolStripButton1_XoaTimKiem.Text = "Xóa tìm kiếm"
        ' 
        ' KryptonToolStrip1
        ' 
        KryptonToolStrip1.Dock = DockStyle.Bottom
        KryptonToolStrip1.Font = New Font("Segoe UI", 9.216F)
        KryptonToolStrip1.ImageScalingSize = New Size(21, 21)
        KryptonToolStrip1.Items.AddRange(New ToolStripItem() {lblUser, lblCount, lblStatus})
        KryptonToolStrip1.Location = New Point(0, 604)
        KryptonToolStrip1.Name = "KryptonToolStrip1"
        KryptonToolStrip1.Size = New Size(1471, 25)
        KryptonToolStrip1.TabIndex = 18
        KryptonToolStrip1.Text = "KryptonToolStrip1"
        ' 
        ' lblUser
        ' 
        lblUser.Name = "lblUser"
        lblUser.Size = New Size(17, 21)
        lblUser.Text = "*"
        ' 
        ' lblCount
        ' 
        lblCount.Name = "lblCount"
        lblCount.Size = New Size(17, 21)
        lblCount.Text = "*"
        ' 
        ' lblStatus
        ' 
        lblStatus.Alignment = ToolStripItemAlignment.Right
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(17, 21)
        lblStatus.Text = "*"
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.Font = New Font("Segoe UI", 9.216F)
        ContextMenuStrip1.ImageScalingSize = New Size(21, 21)
        ContextMenuStrip1.Items.AddRange(New ToolStripItem() {TroVeTrangChu_ToolStripMenuItem, ThemVanBan_ToolStripMenuItem, TroLaiTrangTruoc_ToolStripMenuItem, TrangTiepTheo_ToolStripMenuItem, ToolStripMenuItem1_XuatDuLieu})
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(211, 144)
        ' 
        ' TroVeTrangChu_ToolStripMenuItem
        ' 
        TroVeTrangChu_ToolStripMenuItem.Image = CType(resources.GetObject("TroVeTrangChu_ToolStripMenuItem.Image"), Image)
        TroVeTrangChu_ToolStripMenuItem.Name = "TroVeTrangChu_ToolStripMenuItem"
        TroVeTrangChu_ToolStripMenuItem.Size = New Size(210, 28)
        TroVeTrangChu_ToolStripMenuItem.Text = "Trở về Trang chủ"
        ' 
        ' ThemVanBan_ToolStripMenuItem
        ' 
        ThemVanBan_ToolStripMenuItem.Image = CType(resources.GetObject("ThemVanBan_ToolStripMenuItem.Image"), Image)
        ThemVanBan_ToolStripMenuItem.Name = "ThemVanBan_ToolStripMenuItem"
        ThemVanBan_ToolStripMenuItem.Size = New Size(210, 28)
        ThemVanBan_ToolStripMenuItem.Text = "Thêm văn bản"
        ' 
        ' TroLaiTrangTruoc_ToolStripMenuItem
        ' 
        TroLaiTrangTruoc_ToolStripMenuItem.Image = CType(resources.GetObject("TroLaiTrangTruoc_ToolStripMenuItem.Image"), Image)
        TroLaiTrangTruoc_ToolStripMenuItem.Name = "TroLaiTrangTruoc_ToolStripMenuItem"
        TroLaiTrangTruoc_ToolStripMenuItem.Size = New Size(210, 28)
        TroLaiTrangTruoc_ToolStripMenuItem.Text = "Trở lại trang trước"
        ' 
        ' TrangTiepTheo_ToolStripMenuItem
        ' 
        TrangTiepTheo_ToolStripMenuItem.Image = CType(resources.GetObject("TrangTiepTheo_ToolStripMenuItem.Image"), Image)
        TrangTiepTheo_ToolStripMenuItem.Name = "TrangTiepTheo_ToolStripMenuItem"
        TrangTiepTheo_ToolStripMenuItem.Size = New Size(210, 28)
        TrangTiepTheo_ToolStripMenuItem.Text = "Trang tiếp theo"
        ' 
        ' ToolStripMenuItem1_XuatDuLieu
        ' 
        ToolStripMenuItem1_XuatDuLieu.Image = CType(resources.GetObject("ToolStripMenuItem1_XuatDuLieu.Image"), Image)
        ToolStripMenuItem1_XuatDuLieu.Name = "ToolStripMenuItem1_XuatDuLieu"
        ToolStripMenuItem1_XuatDuLieu.Size = New Size(210, 28)
        ToolStripMenuItem1_XuatDuLieu.Text = "Xuất dữ liệu"
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1471, 629)
        Controls.Add(KryptonToolStrip1)
        Controls.Add(TableLayoutPanel4)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form4"
        Text = "Công văn đến"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel4.ResumeLayout(False)
        CType(KryptonDataGridView1, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        ToolStrip1.ResumeLayout(False)
        ToolStrip1.PerformLayout()
        KryptonToolStrip1.ResumeLayout(False)
        KryptonToolStrip1.PerformLayout()
        ContextMenuStrip1.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents KryptonDataGridView1 As Krypton.Toolkit.KryptonDataGridView
    Friend WithEvents KryptonToolStrip1 As Krypton.Toolkit.KryptonToolStrip
    Friend WithEvents lblUser As ToolStripLabel
    Friend WithEvents lblCount As ToolStripLabel
    Friend WithEvents lblStatus As ToolStripLabel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents ThemVanBan_ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TroLaiTrangTruoc_ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TrangTiepTheo_ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TroVeTrangChu_ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents ToolStripLabel1_ThemVanBan As ToolStripLabel
    Friend WithEvents ToolStripButton1_ThemVanBan As ToolStripButton
    Friend WithEvents ToolStripLabel2 As ToolStripLabel
    Friend WithEvents ToolStripButton2_BtnPrev As ToolStripButton
    Friend WithEvents ToolStripLabel3 As ToolStripLabel
    Friend WithEvents ToolStripButton3_BtnNext As ToolStripButton
    Friend WithEvents ToolStripLabel1 As ToolStripLabel
    Friend WithEvents ToolStripTextBox1_TimKiem As ToolStripTextBox
    Friend WithEvents ToolStripButton1_TimKiemVanBan As ToolStripButton
    Friend WithEvents ToolStripButton1_XoaTimKiem As ToolStripButton
    Friend WithEvents ToolStripMenuItem1_XuatDuLieu As ToolStripMenuItem
End Class
