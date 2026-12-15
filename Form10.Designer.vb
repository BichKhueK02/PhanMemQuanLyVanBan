<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form10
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form10))
        ListBox1 = New ListBox()
        TableLayoutPanel1 = New TableLayoutPanel()
        TableLayoutPanel3 = New TableLayoutPanel()
        Lbl_TrangThai = New Label()
        Label1 = New Label()
        TableLayoutPanel2 = New TableLayoutPanel()
        PictureBox2 = New PictureBox()
        Btn_Thoat = New Krypton.Toolkit.KryptonButton()
        Btn_BatDau = New Krypton.Toolkit.KryptonButton()
        ToolTip1 = New ToolTip(components)
        TableLayoutPanel1.SuspendLayout()
        TableLayoutPanel3.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' ListBox1
        ' 
        ListBox1.Dock = DockStyle.Fill
        ListBox1.ForeColor = Color.Black
        ListBox1.FormattingEnabled = True
        ListBox1.ItemHeight = 21
        ListBox1.Location = New Point(3, 57)
        ListBox1.Name = "ListBox1"
        ListBox1.Size = New Size(491, 495)
        ListBox1.TabIndex = 5
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 1
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Controls.Add(TableLayoutPanel3, 0, 0)
        TableLayoutPanel1.Controls.Add(ListBox1, 0, 1)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 0, 2)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 3
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 8.845577F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 81.7091446F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 9.287926F))
        TableLayoutPanel1.Size = New Size(497, 613)
        TableLayoutPanel1.TabIndex = 6
        ' 
        ' TableLayoutPanel3
        ' 
        TableLayoutPanel3.ColumnCount = 2
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 277F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20F))
        TableLayoutPanel3.Controls.Add(Lbl_TrangThai, 0, 0)
        TableLayoutPanel3.Controls.Add(Label1, 1, 0)
        TableLayoutPanel3.Dock = DockStyle.Fill
        TableLayoutPanel3.Location = New Point(3, 3)
        TableLayoutPanel3.Name = "TableLayoutPanel3"
        TableLayoutPanel3.RowCount = 1
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel3.Size = New Size(491, 48)
        TableLayoutPanel3.TabIndex = 7
        ' 
        ' Lbl_TrangThai
        ' 
        Lbl_TrangThai.Anchor = AnchorStyles.Left
        Lbl_TrangThai.AutoSize = True
        Lbl_TrangThai.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Lbl_TrangThai.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Lbl_TrangThai.Location = New Point(3, 11)
        Lbl_TrangThai.Name = "Lbl_TrangThai"
        Lbl_TrangThai.Size = New Size(181, 25)
        Lbl_TrangThai.TabIndex = 4
        Lbl_TrangThai.Text = "Kiểm tra tài nguyên"
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Left
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Red
        Label1.Location = New Point(217, 11)
        Label1.Name = "Label1"
        Label1.Size = New Size(0, 25)
        Label1.TabIndex = 3
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 7
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 0.950059652F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 14.4482927F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 38.82784F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 22.1611729F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1.4652015F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.69597F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1.191272F))
        TableLayoutPanel2.Controls.Add(PictureBox2, 1, 0)
        TableLayoutPanel2.Controls.Add(Btn_Thoat, 5, 0)
        TableLayoutPanel2.Controls.Add(Btn_BatDau, 3, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(3, 558)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 1
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.Size = New Size(491, 52)
        TableLayoutPanel2.TabIndex = 6
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        PictureBox2.Image = My.Resources.Resources.PC861
        PictureBox2.Location = New Point(7, 3)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(65, 46)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 10
        PictureBox2.TabStop = False
        ' 
        ' Btn_Thoat
        ' 
        Btn_Thoat.Anchor = AnchorStyles.None
        Btn_Thoat.CornerRoundingRadius = -1F
        Btn_Thoat.Location = New Point(385, 11)
        Btn_Thoat.Name = "Btn_Thoat"
        Btn_Thoat.Size = New Size(95, 29)
        Btn_Thoat.TabIndex = 11
        Btn_Thoat.Values.Text = "Đóng"
        ' 
        ' Btn_BatDau
        ' 
        Btn_BatDau.Anchor = AnchorStyles.None
        Btn_BatDau.CornerRoundingRadius = -1F
        Btn_BatDau.Location = New Point(272, 11)
        Btn_BatDau.Name = "Btn_BatDau"
        Btn_BatDau.Size = New Size(97, 29)
        Btn_BatDau.TabIndex = 12
        Btn_BatDau.Values.Text = "Khôi phục"
        ' 
        ' Form13
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(497, 613)
        Controls.Add(TableLayoutPanel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form13"
        Text = "Kiểm tra tài nguyên phần mềm"
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel3.ResumeLayout(False)
        TableLayoutPanel3.PerformLayout()
        TableLayoutPanel2.ResumeLayout(False)
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents Lbl_TrangThai As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Btn_Thoat As Krypton.Toolkit.KryptonButton
    Friend WithEvents Btn_BatDau As Krypton.Toolkit.KryptonButton
End Class
