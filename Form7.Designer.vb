<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form7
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form7))
        Label5 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        TableLayoutPanel1 = New TableLayoutPanel()
        TextBox1 = New TextBox()
        Text_nguoiviet = New TextBox()
        TextBox3 = New TextBox()
        Btn_dong = New Krypton.Toolkit.KryptonButton()
        TableLayoutPanel3 = New TableLayoutPanel()
        PictureBox1 = New PictureBox()
        TableLayoutPanel1.SuspendLayout()
        TableLayoutPanel3.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label5
        ' 
        Label5.Anchor = AnchorStyles.Left
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 9.792F)
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(8, 111)
        Label5.Name = "Label5"
        Label5.Size = New Size(132, 23)
        Label5.TabIndex = 8
        Label5.Text = "Đơn vị (lúc viết):"
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Left
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 9.792F)
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(8, 64)
        Label3.Name = "Label3"
        Label3.Size = New Size(115, 23)
        Label3.TabIndex = 4
        Label3.Text = "Số điện thoại:"
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Left
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9.792F)
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(8, 17)
        Label2.Name = "Label2"
        Label2.Size = New Size(73, 23)
        Label2.TabIndex = 2
        Label2.Text = "Viết bởi:"
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.BackColor = SystemColors.Control
        TableLayoutPanel1.ColumnCount = 5
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1.21643984F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 36.6085F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1.25600052F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 59.2124138F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 1.70663953F))
        TableLayoutPanel1.Controls.Add(TextBox1, 3, 2)
        TableLayoutPanel1.Controls.Add(Text_nguoiviet, 3, 1)
        TableLayoutPanel1.Controls.Add(Label3, 1, 2)
        TableLayoutPanel1.Controls.Add(Label2, 1, 1)
        TableLayoutPanel1.Controls.Add(TextBox3, 3, 3)
        TableLayoutPanel1.Controls.Add(Label5, 1, 3)
        TableLayoutPanel1.Controls.Add(Btn_dong, 3, 4)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Font = New Font("Segoe UI", 9.792F)
        TableLayoutPanel1.ForeColor = SystemColors.Control
        TableLayoutPanel1.Location = New Point(202, 3)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 5
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 2.57874274F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 24.3561153F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 24.3561153F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 24.3561153F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 24.352911F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel1.Size = New Size(418, 195)
        TableLayoutPanel1.TabIndex = 1
        ' 
        ' TextBox1
        ' 
        TextBox1.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        TextBox1.Font = New Font("Segoe UI", 9.792F)
        TextBox1.ForeColor = Color.Black
        TextBox1.Location = New Point(166, 60)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(241, 30)
        TextBox1.TabIndex = 5
        TextBox1.Text = "0975 2879 73"
        ' 
        ' Text_nguoiviet
        ' 
        Text_nguoiviet.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        Text_nguoiviet.Font = New Font("Segoe UI", 9.792F)
        Text_nguoiviet.ForeColor = Color.Black
        Text_nguoiviet.Location = New Point(166, 13)
        Text_nguoiviet.Name = "Text_nguoiviet"
        Text_nguoiviet.Size = New Size(241, 30)
        Text_nguoiviet.TabIndex = 3
        Text_nguoiviet.Text = "LeTrungKien"
        ' 
        ' TextBox3
        ' 
        TextBox3.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        TextBox3.Font = New Font("Segoe UI", 9.792F)
        TextBox3.ForeColor = Color.Black
        TextBox3.Location = New Point(166, 107)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(241, 30)
        TextBox3.TabIndex = 9
        TextBox3.Text = "Tổ Chính trị - D2 - E29 - K02"
        ' 
        ' Btn_dong
        ' 
        Btn_dong.Anchor = AnchorStyles.None
        Btn_dong.CornerRoundingRadius = -1F
        Btn_dong.Location = New Point(229, 154)
        Btn_dong.Name = "Btn_dong"
        Btn_dong.Size = New Size(114, 33)
        Btn_dong.TabIndex = 18
        Btn_dong.Values.Text = "Đóng"
        ' 
        ' TableLayoutPanel3
        ' 
        TableLayoutPanel3.BackColor = SystemColors.Control
        TableLayoutPanel3.ColumnCount = 2
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32.0644226F))
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 67.93558F))
        TableLayoutPanel3.Controls.Add(PictureBox1, 0, 0)
        TableLayoutPanel3.Controls.Add(TableLayoutPanel1, 1, 0)
        TableLayoutPanel3.Dock = DockStyle.Fill
        TableLayoutPanel3.Location = New Point(0, 0)
        TableLayoutPanel3.Name = "TableLayoutPanel3"
        TableLayoutPanel3.RowCount = 1
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel3.Size = New Size(623, 201)
        TableLayoutPanel3.TabIndex = 2
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        PictureBox1.BackColor = SystemColors.Control
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(3, 3)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(193, 195)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 3
        PictureBox1.TabStop = False
        ' 
        ' Form8
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.Control
        ClientSize = New Size(623, 201)
        Controls.Add(TableLayoutPanel3)
        ForeColor = SystemColors.Control
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form8"
        Text = "Thông tin Admin"
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        TableLayoutPanel3.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Label2 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents TextBox9 As TextBox
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Text_nguoiviet As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents Btn_dong As Krypton.Toolkit.KryptonButton
End Class
