<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form11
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form11))
        ToolTip1 = New ToolTip(components)
        MenuStrip1 = New MenuStrip()
        TrangChu = New ToolStripMenuItem()
        KhoiPhucDuLieuKhach = New ToolStripMenuItem()
        XoaTatCa = New ToolStripMenuItem()
        XoaMuc = New ToolStripMenuItem()
        TableLayoutPanel1 = New TableLayoutPanel()
        TableLayoutPanel2 = New TableLayoutPanel()
        Label3 = New Label()
        Label2 = New Label()
        TableLayoutPanel3 = New TableLayoutPanel()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        ListView1 = New ListView()
        MenuStrip1.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        TableLayoutPanel3.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.Control
        MenuStrip1.Font = New Font("Segoe UI", 9.216F)
        MenuStrip1.ImageScalingSize = New Size(21, 21)
        MenuStrip1.Items.AddRange(New ToolStripItem() {TrangChu, KhoiPhucDuLieuKhach, XoaTatCa, XoaMuc})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1074, 33)
        MenuStrip1.TabIndex = 5
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' TrangChu
        ' 
        TrangChu.Font = New Font("Segoe UI", 10.9439993F)
        TrangChu.Image = CType(resources.GetObject("TrangChu.Image"), Image)
        TrangChu.Name = "TrangChu"
        TrangChu.Size = New Size(130, 29)
        TrangChu.Text = "Trang chủ"
        ' 
        ' KhoiPhucDuLieuKhach
        ' 
        KhoiPhucDuLieuKhach.Font = New Font("Segoe UI", 10.9439993F)
        KhoiPhucDuLieuKhach.Image = CType(resources.GetObject("KhoiPhucDuLieuKhach.Image"), Image)
        KhoiPhucDuLieuKhach.Name = "KhoiPhucDuLieuKhach"
        KhoiPhucDuLieuKhach.Size = New Size(132, 29)
        KhoiPhucDuLieuKhach.Text = "Khôi phục"
        ' 
        ' XoaTatCa
        ' 
        XoaTatCa.Font = New Font("Segoe UI", 10.9439993F)
        XoaTatCa.Image = CType(resources.GetObject("XoaTatCa.Image"), Image)
        XoaTatCa.Name = "XoaTatCa"
        XoaTatCa.Size = New Size(130, 29)
        XoaTatCa.Text = "Xóa tất cả"
        ' 
        ' XoaMuc
        ' 
        XoaMuc.Font = New Font("Segoe UI", 10.9439993F)
        XoaMuc.Image = CType(resources.GetObject("XoaMuc.Image"), Image)
        XoaMuc.Name = "XoaMuc"
        XoaMuc.Size = New Size(120, 29)
        XoaMuc.Text = "Xóa mục"
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 1
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 0, 2)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel3, 0, 0)
        TableLayoutPanel1.Controls.Add(ListView1, 0, 1)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 33)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 3
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 10.434783F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 77.91304F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 11.5131578F))
        TableLayoutPanel1.Size = New Size(1074, 575)
        TableLayoutPanel1.TabIndex = 6
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 2
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 36.6998558F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 63.30014F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20F))
        TableLayoutPanel2.Controls.Add(Label3, 0, 0)
        TableLayoutPanel2.Controls.Add(Label2, 1, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(3, 511)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 1
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.Size = New Size(1068, 61)
        TableLayoutPanel2.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Left
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 8.064F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Blue
        Label3.Location = New Point(3, 21)
        Label3.Name = "Label3"
        Label3.Size = New Size(15, 19)
        Label3.TabIndex = 5
        Label3.Text = "*"
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Left
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9.216F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Blue
        Label2.Location = New Point(394, 20)
        Label2.Name = "Label2"
        Label2.Size = New Size(0, 21)
        Label2.TabIndex = 4
        ' 
        ' TableLayoutPanel3
        ' 
        TableLayoutPanel3.ColumnCount = 3
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 10.3232536F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 0.8342023F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 88.8425446F))
        TableLayoutPanel3.Controls.Add(Label1, 2, 0)
        TableLayoutPanel3.Controls.Add(PictureBox1, 0, 0)
        TableLayoutPanel3.Dock = DockStyle.Fill
        TableLayoutPanel3.Location = New Point(3, 3)
        TableLayoutPanel3.Name = "TableLayoutPanel3"
        TableLayoutPanel3.RowCount = 1
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel3.Size = New Size(1068, 54)
        TableLayoutPanel3.TabIndex = 3
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Left
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 9.216F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Green
        Label1.Location = New Point(121, 16)
        Label1.Name = "Label1"
        Label1.Size = New Size(332, 21)
        Label1.TabIndex = 2
        Label1.Text = "Đồng chí hãy chọn bản sao lưu cần khôi phục"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom
        PictureBox1.Image = My.Resources.Resources.PC922
        PictureBox1.Location = New Point(16, 3)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(77, 48)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 3
        PictureBox1.TabStop = False
        ' 
        ' ListView1
        ' 
        ListView1.Dock = DockStyle.Fill
        ListView1.Location = New Point(3, 63)
        ListView1.Name = "ListView1"
        ListView1.Size = New Size(1068, 442)
        ListView1.TabIndex = 4
        ListView1.UseCompatibleStateImageBehavior = False
        ' 
        ' Form14
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1074, 608)
        Controls.Add(TableLayoutPanel1)
        Controls.Add(MenuStrip1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MainMenuStrip = MenuStrip1
        Name = "Form14"
        Text = "Khôi phục dữ liệu người dùng "
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel2.ResumeLayout(False)
        TableLayoutPanel2.PerformLayout()
        TableLayoutPanel3.ResumeLayout(False)
        TableLayoutPanel3.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents TrangChu As ToolStripMenuItem
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents KhoiPhucDuLieuKhach As ToolStripMenuItem
    Friend WithEvents XoaTatCa As ToolStripMenuItem
    Friend WithEvents XoaMuc As ToolStripMenuItem
    Friend WithEvents ListView1 As ListView
End Class
