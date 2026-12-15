<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form23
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form23))
        TableLayoutPanel1 = New TableLayoutPanel()
        TableLayoutPanel2 = New TableLayoutPanel()
        Com_GhiChu = New ComboBox()
        Label3 = New Label()
        Label2 = New Label()
        KryptonTextBox2_ID = New Krypton.Toolkit.KryptonTextBox()
        TxtTenKyHieu = New Krypton.Toolkit.KryptonTextBox()
        Label1 = New Label()
        TableLayoutPanel3 = New TableLayoutPanel()
        KryptonButton2_Sua = New Krypton.Toolkit.KryptonButton()
        KryptonButton3_Xoa = New Krypton.Toolkit.KryptonButton()
        KryptonButton1_Them = New Krypton.Toolkit.KryptonButton()
        DgvKyHieu = New Krypton.Toolkit.KryptonDataGridView()
        TableLayoutPanel1.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        TableLayoutPanel3.SuspendLayout()
        CType(DgvKyHieu, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 2
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 64.5F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 35.5F))
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 1, 0)
        TableLayoutPanel1.Controls.Add(DgvKyHieu, 0, 0)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 1
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Size = New Size(800, 572)
        TableLayoutPanel1.TabIndex = 0
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 1
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.Controls.Add(Com_GhiChu, 0, 5)
        TableLayoutPanel2.Controls.Add(Label3, 0, 4)
        TableLayoutPanel2.Controls.Add(Label2, 0, 2)
        TableLayoutPanel2.Controls.Add(KryptonTextBox2_ID, 0, 1)
        TableLayoutPanel2.Controls.Add(TxtTenKyHieu, 0, 3)
        TableLayoutPanel2.Controls.Add(Label1, 0, 0)
        TableLayoutPanel2.Controls.Add(TableLayoutPanel3, 0, 7)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(519, 3)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 11
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 7.87670469F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 7.87670469F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 7.87670469F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 7.87670469F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 7.87670469F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 7.87670469F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 7.87670469F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 7.87670469F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 7.87670469F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 7.87670469F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 21.2329426F))
        TableLayoutPanel2.Size = New Size(278, 566)
        TableLayoutPanel2.TabIndex = 0
        ' 
        ' Com_GhiChu
        ' 
        Com_GhiChu.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Com_GhiChu.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Com_GhiChu.FormattingEnabled = True
        Com_GhiChu.Items.AddRange(New Object() {"Báo cáo", "Biên bản", "Chỉ thị", "Công văn", "Giấy khen", "Giấy mời", "Hướng dẫn", "Kế hoạch", "Lịch trực tuần", "Nghị quyết", "Quyết định", "Quy chế", "Quy định", "Thư mời", "Thông báo", "Thông tư", "Tờ trình"})
        Com_GhiChu.Location = New Point(3, 225)
        Com_GhiChu.Name = "Com_GhiChu"
        Com_GhiChu.Size = New Size(272, 33)
        Com_GhiChu.TabIndex = 55
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Left
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label3.Location = New Point(3, 185)
        Label3.Name = "Label3"
        Label3.Size = New Size(76, 25)
        Label3.TabIndex = 7
        Label3.Text = "Ghi chú"
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Left
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label2.Location = New Point(3, 97)
        Label2.Name = "Label2"
        Label2.Size = New Size(168, 25)
        Label2.TabIndex = 6
        Label2.Text = "Nhập thêm ký hiệu"
        ' 
        ' KryptonTextBox2_ID
        ' 
        KryptonTextBox2_ID.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        KryptonTextBox2_ID.Location = New Point(3, 49)
        KryptonTextBox2_ID.Name = "KryptonTextBox2_ID"
        KryptonTextBox2_ID.Size = New Size(272, 33)
        KryptonTextBox2_ID.StateCommon.Content.Font = New Font("Segoe UI", 10.9439993F)
        KryptonTextBox2_ID.TabIndex = 1
        ' 
        ' TxtTenKyHieu
        ' 
        TxtTenKyHieu.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        TxtTenKyHieu.Location = New Point(3, 137)
        TxtTenKyHieu.Name = "TxtTenKyHieu"
        TxtTenKyHieu.Size = New Size(272, 33)
        TxtTenKyHieu.StateCommon.Content.Font = New Font("Segoe UI", 10.9439993F)
        TxtTenKyHieu.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Left
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label1.Location = New Point(3, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(31, 25)
        Label1.TabIndex = 5
        Label1.Text = "ID"
        ' 
        ' TableLayoutPanel3
        ' 
        TableLayoutPanel3.ColumnCount = 3
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333321F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333321F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333321F))
        TableLayoutPanel3.Controls.Add(KryptonButton2_Sua, 1, 0)
        TableLayoutPanel3.Controls.Add(KryptonButton3_Xoa, 0, 0)
        TableLayoutPanel3.Controls.Add(KryptonButton1_Them, 2, 0)
        TableLayoutPanel3.Dock = DockStyle.Fill
        TableLayoutPanel3.Location = New Point(3, 311)
        TableLayoutPanel3.Name = "TableLayoutPanel3"
        TableLayoutPanel3.RowCount = 1
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel3.Size = New Size(272, 38)
        TableLayoutPanel3.TabIndex = 9
        ' 
        ' KryptonButton2_Sua
        ' 
        KryptonButton2_Sua.Anchor = AnchorStyles.None
        KryptonButton2_Sua.CornerRoundingRadius = -1F
        KryptonButton2_Sua.Location = New Point(102, 3)
        KryptonButton2_Sua.Name = "KryptonButton2_Sua"
        KryptonButton2_Sua.Size = New Size(66, 31)
        KryptonButton2_Sua.TabIndex = 9
        KryptonButton2_Sua.Values.Text = "Sửa"
        ' 
        ' KryptonButton3_Xoa
        ' 
        KryptonButton3_Xoa.Anchor = AnchorStyles.None
        KryptonButton3_Xoa.CornerRoundingRadius = -1F
        KryptonButton3_Xoa.Location = New Point(11, 3)
        KryptonButton3_Xoa.Name = "KryptonButton3_Xoa"
        KryptonButton3_Xoa.Size = New Size(68, 31)
        KryptonButton3_Xoa.TabIndex = 8
        KryptonButton3_Xoa.Values.Text = "Xóa"
        ' 
        ' KryptonButton1_Them
        ' 
        KryptonButton1_Them.Anchor = AnchorStyles.None
        KryptonButton1_Them.CornerRoundingRadius = -1F
        KryptonButton1_Them.Location = New Point(193, 3)
        KryptonButton1_Them.Name = "KryptonButton1_Them"
        KryptonButton1_Them.Size = New Size(66, 31)
        KryptonButton1_Them.TabIndex = 3
        KryptonButton1_Them.Values.Text = "Thêm"
        ' 
        ' DgvKyHieu
        ' 
        DgvKyHieu.ColumnHeadersHeight = 39
        DgvKyHieu.Dock = DockStyle.Fill
        DgvKyHieu.Location = New Point(3, 3)
        DgvKyHieu.Name = "DgvKyHieu"
        DgvKyHieu.RowHeadersWidth = 53
        DgvKyHieu.Size = New Size(510, 566)
        DgvKyHieu.TabIndex = 1
        ' 
        ' Form23
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 572)
        Controls.Add(TableLayoutPanel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form23"
        Text = "Thêm ký hiệu văn bản"
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel2.ResumeLayout(False)
        TableLayoutPanel2.PerformLayout()
        TableLayoutPanel3.ResumeLayout(False)
        CType(DgvKyHieu, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents KryptonTextBox2_ID As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents TxtTenKyHieu As Krypton.Toolkit.KryptonTextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents KryptonButton1_Them As Krypton.Toolkit.KryptonButton
    Friend WithEvents KryptonButton3_Xoa As Krypton.Toolkit.KryptonButton
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents DgvKyHieu As Krypton.Toolkit.KryptonDataGridView
    Friend WithEvents KryptonButton2_Sua As Krypton.Toolkit.KryptonButton
    Friend WithEvents Com_GhiChu As ComboBox
End Class
