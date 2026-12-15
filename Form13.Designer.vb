<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form13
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form13))
        StatusStrip2 = New StatusStrip()
        lblUser = New ToolStripStatusLabel()
        lblTrang = New ToolStripStatusLabel()
        lblTime = New ToolStripStatusLabel()
        XuatTepExcel = New ToolStripMenuItem()
        TableLayoutPanel1 = New TableLayoutPanel()
        TableLayoutPanel2 = New TableLayoutPanel()
        TableLayoutPanel3 = New TableLayoutPanel()
        TableLayoutPanel5 = New TableLayoutPanel()
        PictureBox3 = New PictureBox()
        btn_TrangTiepTheo = New Krypton.Toolkit.KryptonButton()
        Label2 = New Label()
        TableLayoutPanel4 = New TableLayoutPanel()
        PictureBox2 = New PictureBox()
        btn_TroLai = New Krypton.Toolkit.KryptonButton()
        PictureBox1 = New PictureBox()
        DataGridView1 = New Krypton.Toolkit.KryptonDataGridView()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        TroVeTrangChu_ToolStripMenuItem = New ToolStripMenuItem()
        ChiaSeNhatKy_ToolStripMenuItem = New ToolStripMenuItem()
        LamMoi_ToolStripMenuItem = New ToolStripMenuItem()
        GoiY_ToolStripMenuItem = New ToolStripMenuItem()
        Xoa_ToolStripMenuItem = New ToolStripMenuItem()
        TroLaiTrangTruoc_ToolStripMenuItem = New ToolStripMenuItem()
        DiToiTrangTiepTheo_ToolStripMenuItem = New ToolStripMenuItem()
        StatusStrip2.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        TableLayoutPanel3.SuspendLayout()
        TableLayoutPanel5.SuspendLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel4.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        ContextMenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' StatusStrip2
        ' 
        StatusStrip2.ImageScalingSize = New Size(21, 21)
        StatusStrip2.Items.AddRange(New ToolStripItem() {lblUser, lblTrang, lblTime})
        StatusStrip2.Location = New Point(0, 815)
        StatusStrip2.Name = "StatusStrip2"
        StatusStrip2.Size = New Size(1295, 28)
        StatusStrip2.TabIndex = 1
        StatusStrip2.Text = "StatusStrip2"
        ' 
        ' lblUser
        ' 
        lblUser.Name = "lblUser"
        lblUser.Size = New Size(59, 21)
        lblUser.Text = "lblUser"
        lblUser.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblTrang
        ' 
        lblTrang.Name = "lblTrang"
        lblTrang.Size = New Size(66, 21)
        lblTrang.Text = "lblTrang"
        ' 
        ' lblTime
        ' 
        lblTime.Name = "lblTime"
        lblTime.Size = New Size(61, 21)
        lblTime.Text = "lblTime"
        lblTime.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' XuatTepExcel
        ' 
        XuatTepExcel.Name = "XuatTepExcel"
        XuatTepExcel.Size = New Size(32, 19)
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 1
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 0, 0)
        TableLayoutPanel1.Controls.Add(DataGridView1, 0, 1)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 2
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 10F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 90F))
        TableLayoutPanel1.Size = New Size(1295, 815)
        TableLayoutPanel1.TabIndex = 3
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.BackColor = SystemColors.Control
        TableLayoutPanel2.ColumnCount = 2
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 7.21489525F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 92.7851F))
        TableLayoutPanel2.Controls.Add(TableLayoutPanel3, 1, 0)
        TableLayoutPanel2.Controls.Add(PictureBox1, 0, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(3, 3)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 1
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel2.Size = New Size(1289, 75)
        TableLayoutPanel2.TabIndex = 3
        ' 
        ' TableLayoutPanel3
        ' 
        TableLayoutPanel3.ColumnCount = 6
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 28.7021F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 31.0749168F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 3.56272912F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 12.9087782F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 11.7900171F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 11.8974209F))
        TableLayoutPanel3.Controls.Add(TableLayoutPanel5, 5, 1)
        TableLayoutPanel3.Controls.Add(Label2, 0, 1)
        TableLayoutPanel3.Controls.Add(TableLayoutPanel4, 4, 1)
        TableLayoutPanel3.Dock = DockStyle.Fill
        TableLayoutPanel3.Location = New Point(96, 3)
        TableLayoutPanel3.Name = "TableLayoutPanel3"
        TableLayoutPanel3.RowCount = 2
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 30F))
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 70F))
        TableLayoutPanel3.Size = New Size(1190, 69)
        TableLayoutPanel3.TabIndex = 2
        ' 
        ' TableLayoutPanel5
        ' 
        TableLayoutPanel5.ColumnCount = 2
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 78.07487F))
        TableLayoutPanel5.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 21.9251328F))
        TableLayoutPanel5.Controls.Add(PictureBox3, 1, 0)
        TableLayoutPanel5.Controls.Add(btn_TrangTiepTheo, 0, 0)
        TableLayoutPanel5.Dock = DockStyle.Fill
        TableLayoutPanel5.Location = New Point(1049, 23)
        TableLayoutPanel5.Name = "TableLayoutPanel5"
        TableLayoutPanel5.RowCount = 1
        TableLayoutPanel5.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel5.Size = New Size(138, 43)
        TableLayoutPanel5.TabIndex = 16
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Anchor = AnchorStyles.None
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(110, 13)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(24, 16)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 1
        PictureBox3.TabStop = False
        ' 
        ' btn_TrangTiepTheo
        ' 
        btn_TrangTiepTheo.Anchor = AnchorStyles.Right
        btn_TrangTiepTheo.CornerRoundingRadius = -1F
        btn_TrangTiepTheo.Location = New Point(9, 7)
        btn_TrangTiepTheo.Name = "btn_TrangTiepTheo"
        btn_TrangTiepTheo.Size = New Size(95, 28)
        btn_TrangTiepTheo.TabIndex = 18
        btn_TrangTiepTheo.Values.Text = "Tiếp theo"
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Left
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12.096F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(0), CByte(192), CByte(0))
        Label2.Location = New Point(3, 29)
        Label2.Name = "Label2"
        Label2.Size = New Size(0, 30)
        Label2.TabIndex = 14
        ' 
        ' TableLayoutPanel4
        ' 
        TableLayoutPanel4.ColumnCount = 2
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 23.5294113F))
        TableLayoutPanel4.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 76.47059F))
        TableLayoutPanel4.Controls.Add(PictureBox2, 0, 0)
        TableLayoutPanel4.Controls.Add(btn_TroLai, 1, 0)
        TableLayoutPanel4.Dock = DockStyle.Fill
        TableLayoutPanel4.Location = New Point(909, 23)
        TableLayoutPanel4.Name = "TableLayoutPanel4"
        TableLayoutPanel4.RowCount = 1
        TableLayoutPanel4.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel4.Size = New Size(134, 43)
        TableLayoutPanel4.TabIndex = 15
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Anchor = AnchorStyles.None
        PictureBox2.Image = My.Resources.Resources.PC491
        PictureBox2.Location = New Point(3, 13)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(24, 16)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 0
        PictureBox2.TabStop = False
        ' 
        ' btn_TroLai
        ' 
        btn_TroLai.Anchor = AnchorStyles.Left
        btn_TroLai.CornerRoundingRadius = -1F
        btn_TroLai.Location = New Point(34, 7)
        btn_TroLai.Name = "btn_TroLai"
        btn_TroLai.Size = New Size(94, 28)
        btn_TroLai.TabIndex = 17
        btn_TroLai.Values.Text = "Trở lại"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Dock = DockStyle.Fill
        PictureBox1.Image = My.Resources.Resources.PC911
        PictureBox1.Location = New Point(3, 3)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(87, 69)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeight = 39
        DataGridView1.Dock = DockStyle.Fill
        DataGridView1.Location = New Point(3, 84)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 53
        DataGridView1.Size = New Size(1289, 728)
        DataGridView1.TabIndex = 4
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.Font = New Font("Segoe UI", 9.216F)
        ContextMenuStrip1.ImageScalingSize = New Size(21, 21)
        ContextMenuStrip1.Items.AddRange(New ToolStripItem() {TroVeTrangChu_ToolStripMenuItem, ChiaSeNhatKy_ToolStripMenuItem, LamMoi_ToolStripMenuItem, GoiY_ToolStripMenuItem, Xoa_ToolStripMenuItem, TroLaiTrangTruoc_ToolStripMenuItem, DiToiTrangTiepTheo_ToolStripMenuItem})
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(244, 200)
        ' 
        ' TroVeTrangChu_ToolStripMenuItem
        ' 
        TroVeTrangChu_ToolStripMenuItem.Image = CType(resources.GetObject("TroVeTrangChu_ToolStripMenuItem.Image"), Image)
        TroVeTrangChu_ToolStripMenuItem.Name = "TroVeTrangChu_ToolStripMenuItem"
        TroVeTrangChu_ToolStripMenuItem.Size = New Size(243, 28)
        TroVeTrangChu_ToolStripMenuItem.Text = "Trở về Trang chủ"
        ' 
        ' ChiaSeNhatKy_ToolStripMenuItem
        ' 
        ChiaSeNhatKy_ToolStripMenuItem.Image = CType(resources.GetObject("ChiaSeNhatKy_ToolStripMenuItem.Image"), Image)
        ChiaSeNhatKy_ToolStripMenuItem.Name = "ChiaSeNhatKy_ToolStripMenuItem"
        ChiaSeNhatKy_ToolStripMenuItem.Size = New Size(243, 28)
        ChiaSeNhatKy_ToolStripMenuItem.Text = "Chia sẽ nhật ký"
        ' 
        ' LamMoi_ToolStripMenuItem
        ' 
        LamMoi_ToolStripMenuItem.Image = CType(resources.GetObject("LamMoi_ToolStripMenuItem.Image"), Image)
        LamMoi_ToolStripMenuItem.Name = "LamMoi_ToolStripMenuItem"
        LamMoi_ToolStripMenuItem.Size = New Size(243, 28)
        LamMoi_ToolStripMenuItem.Text = "Làm mới"
        ' 
        ' GoiY_ToolStripMenuItem
        ' 
        GoiY_ToolStripMenuItem.Image = CType(resources.GetObject("GoiY_ToolStripMenuItem.Image"), Image)
        GoiY_ToolStripMenuItem.Name = "GoiY_ToolStripMenuItem"
        GoiY_ToolStripMenuItem.Size = New Size(243, 28)
        GoiY_ToolStripMenuItem.Text = "Gợi ý"
        ' 
        ' Xoa_ToolStripMenuItem
        ' 
        Xoa_ToolStripMenuItem.Image = CType(resources.GetObject("Xoa_ToolStripMenuItem.Image"), Image)
        Xoa_ToolStripMenuItem.Name = "Xoa_ToolStripMenuItem"
        Xoa_ToolStripMenuItem.Size = New Size(243, 28)
        Xoa_ToolStripMenuItem.Text = "Xóa"
        ' 
        ' TroLaiTrangTruoc_ToolStripMenuItem
        ' 
        TroLaiTrangTruoc_ToolStripMenuItem.Image = CType(resources.GetObject("TroLaiTrangTruoc_ToolStripMenuItem.Image"), Image)
        TroLaiTrangTruoc_ToolStripMenuItem.Name = "TroLaiTrangTruoc_ToolStripMenuItem"
        TroLaiTrangTruoc_ToolStripMenuItem.Size = New Size(243, 28)
        TroLaiTrangTruoc_ToolStripMenuItem.Text = "Trở lại trang trước"
        ' 
        ' DiToiTrangTiepTheo_ToolStripMenuItem
        ' 
        DiToiTrangTiepTheo_ToolStripMenuItem.Image = CType(resources.GetObject("DiToiTrangTiepTheo_ToolStripMenuItem.Image"), Image)
        DiToiTrangTiepTheo_ToolStripMenuItem.Name = "DiToiTrangTiepTheo_ToolStripMenuItem"
        DiToiTrangTiepTheo_ToolStripMenuItem.Size = New Size(243, 28)
        DiToiTrangTiepTheo_ToolStripMenuItem.Text = "Tiến tới trang tiếp theo"
        ' 
        ' Form13
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1295, 843)
        Controls.Add(TableLayoutPanel1)
        Controls.Add(StatusStrip2)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form13"
        Text = "Nhật ký phần mềm"
        StatusStrip2.ResumeLayout(False)
        StatusStrip2.PerformLayout()
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel2.ResumeLayout(False)
        TableLayoutPanel3.ResumeLayout(False)
        TableLayoutPanel3.PerformLayout()
        TableLayoutPanel5.ResumeLayout(False)
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel4.ResumeLayout(False)
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ContextMenuStrip1.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents StatusStrip2 As StatusStrip
    Friend WithEvents XuatTepExcel As ToolStripMenuItem
    Friend WithEvents XoaTatCa As ToolStripMenuItem
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents lblUser As ToolStripStatusLabel
    Friend WithEvents lblTrang As ToolStripStatusLabel
    Friend WithEvents lblTime As ToolStripStatusLabel
    Friend WithEvents Label2 As Label
    Friend WithEvents TableLayoutPanel5 As TableLayoutPanel
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents btn_TrangTiepTheo As Krypton.Toolkit.KryptonButton
    Friend WithEvents btn_TroLai As Krypton.Toolkit.KryptonButton
    Friend WithEvents DataGridView1 As Krypton.Toolkit.KryptonDataGridView
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents TroVeTrangChu_ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ChiaSeNhatKy_ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Xoa_ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LamMoi_ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GoiY_ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TroLaiTrangTruoc_ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DiToiTrangTiepTheo_ToolStripMenuItem As ToolStripMenuItem
End Class
