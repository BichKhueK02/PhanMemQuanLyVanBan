<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form3))
        PanelLeft = New Panel()
        KryptonButton2_Thoat = New Krypton.Toolkit.KryptonButton()
        KryptonButton1_CaiDat = New Krypton.Toolkit.KryptonButton()
        KryptonLinkLabel1_PhienBanPhanMem = New LinkLabel()
        KryptonButton4_NhatKyPhanMem = New Krypton.Toolkit.KryptonButton()
        KryptonButton3_CongVanDi = New Krypton.Toolkit.KryptonButton()
        KryptonButton1_CongVanDen = New Krypton.Toolkit.KryptonButton()
        KryptonButton1_TrangDauTien = New Krypton.Toolkit.KryptonButton()
        PictureBox1 = New PictureBox()
        PanelTop = New Panel()
        TableLayoutPanel1 = New TableLayoutPanel()
        Label2 = New Label()
        Label1 = New Label()
        TableLayoutPanel2 = New TableLayoutPanel()
        MoMenuPhanMem = New Krypton.Toolkit.KryptonButton()
        PictureBox2 = New PictureBox()
        PanelContainer = New Panel()
        Timer1 = New Timer(components)
        PanelLeft.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        PanelTop.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PanelLeft
        ' 
        PanelLeft.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        PanelLeft.Controls.Add(KryptonButton2_Thoat)
        PanelLeft.Controls.Add(KryptonButton1_CaiDat)
        PanelLeft.Controls.Add(KryptonLinkLabel1_PhienBanPhanMem)
        PanelLeft.Controls.Add(KryptonButton4_NhatKyPhanMem)
        PanelLeft.Controls.Add(KryptonButton3_CongVanDi)
        PanelLeft.Controls.Add(KryptonButton1_CongVanDen)
        PanelLeft.Controls.Add(KryptonButton1_TrangDauTien)
        PanelLeft.Controls.Add(PictureBox1)
        PanelLeft.Dock = DockStyle.Left
        PanelLeft.ForeColor = Color.White
        PanelLeft.Location = New Point(0, 0)
        PanelLeft.Name = "PanelLeft"
        PanelLeft.Size = New Size(174, 671)
        PanelLeft.TabIndex = 0
        ' 
        ' KryptonButton2_Thoat
        ' 
        KryptonButton2_Thoat.CornerRoundingRadius = -1F
        KryptonButton2_Thoat.Dock = DockStyle.Top
        KryptonButton2_Thoat.Location = New Point(0, 395)
        KryptonButton2_Thoat.Name = "KryptonButton2_Thoat"
        KryptonButton2_Thoat.Size = New Size(174, 50)
        KryptonButton2_Thoat.StateCommon.Back.Color1 = Color.Transparent
        KryptonButton2_Thoat.StateCommon.Back.Color2 = Color.Transparent
        KryptonButton2_Thoat.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid
        KryptonButton2_Thoat.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
        KryptonButton2_Thoat.StateCommon.Content.ShortText.Color1 = Color.White
        KryptonButton2_Thoat.StateCommon.Content.ShortText.Color2 = Color.White
        KryptonButton2_Thoat.StateCommon.Content.ShortText.Font = New Font("Segoe UI", 12.096F)
        KryptonButton2_Thoat.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near
        KryptonButton2_Thoat.StatePressed.Back.Color1 = Color.FromArgb(CByte(200), CByte(255), CByte(255), CByte(255))
        KryptonButton2_Thoat.StatePressed.Back.Color2 = Color.FromArgb(CByte(200), CByte(255), CByte(255), CByte(255))
        KryptonButton2_Thoat.StatePressed.Border.Color1 = Color.Transparent
        KryptonButton2_Thoat.StatePressed.Border.Color2 = Color.Transparent
        KryptonButton2_Thoat.StatePressed.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top Or Krypton.Toolkit.PaletteDrawBorders.Bottom Or Krypton.Toolkit.PaletteDrawBorders.Left Or Krypton.Toolkit.PaletteDrawBorders.Right
        KryptonButton2_Thoat.StateTracking.Back.Color1 = Color.Transparent
        KryptonButton2_Thoat.StateTracking.Back.Color2 = Color.Transparent
        KryptonButton2_Thoat.StateTracking.Border.Color1 = Color.Transparent
        KryptonButton2_Thoat.StateTracking.Border.Color2 = Color.Transparent
        KryptonButton2_Thoat.StateTracking.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
        KryptonButton2_Thoat.StateTracking.Content.ShortText.Color1 = Color.Transparent
        KryptonButton2_Thoat.TabIndex = 20
        KryptonButton2_Thoat.Values.Text = "Thoát"
        ' 
        ' KryptonButton1_CaiDat
        ' 
        KryptonButton1_CaiDat.CornerRoundingRadius = -1F
        KryptonButton1_CaiDat.Dock = DockStyle.Top
        KryptonButton1_CaiDat.Location = New Point(0, 345)
        KryptonButton1_CaiDat.Name = "KryptonButton1_CaiDat"
        KryptonButton1_CaiDat.Size = New Size(174, 50)
        KryptonButton1_CaiDat.StateCommon.Back.Color1 = Color.Transparent
        KryptonButton1_CaiDat.StateCommon.Back.Color2 = Color.Transparent
        KryptonButton1_CaiDat.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid
        KryptonButton1_CaiDat.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
        KryptonButton1_CaiDat.StateCommon.Content.ShortText.Color1 = Color.White
        KryptonButton1_CaiDat.StateCommon.Content.ShortText.Color2 = Color.White
        KryptonButton1_CaiDat.StateCommon.Content.ShortText.Font = New Font("Segoe UI", 12.096F)
        KryptonButton1_CaiDat.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near
        KryptonButton1_CaiDat.StatePressed.Back.Color1 = Color.FromArgb(CByte(200), CByte(255), CByte(255), CByte(255))
        KryptonButton1_CaiDat.StatePressed.Back.Color2 = Color.FromArgb(CByte(200), CByte(255), CByte(255), CByte(255))
        KryptonButton1_CaiDat.StatePressed.Border.Color1 = Color.Transparent
        KryptonButton1_CaiDat.StatePressed.Border.Color2 = Color.Transparent
        KryptonButton1_CaiDat.StatePressed.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top Or Krypton.Toolkit.PaletteDrawBorders.Bottom Or Krypton.Toolkit.PaletteDrawBorders.Left Or Krypton.Toolkit.PaletteDrawBorders.Right
        KryptonButton1_CaiDat.StateTracking.Back.Color1 = Color.Transparent
        KryptonButton1_CaiDat.StateTracking.Back.Color2 = Color.Transparent
        KryptonButton1_CaiDat.StateTracking.Border.Color1 = Color.Transparent
        KryptonButton1_CaiDat.StateTracking.Border.Color2 = Color.Transparent
        KryptonButton1_CaiDat.StateTracking.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
        KryptonButton1_CaiDat.StateTracking.Content.ShortText.Color1 = Color.Transparent
        KryptonButton1_CaiDat.TabIndex = 19
        KryptonButton1_CaiDat.Values.Text = "Cài đặt"
        ' 
        ' KryptonLinkLabel1_PhienBanPhanMem
        ' 
        KryptonLinkLabel1_PhienBanPhanMem.ActiveLinkColor = Color.White
        KryptonLinkLabel1_PhienBanPhanMem.AutoSize = True
        KryptonLinkLabel1_PhienBanPhanMem.DisabledLinkColor = Color.White
        KryptonLinkLabel1_PhienBanPhanMem.Dock = DockStyle.Bottom
        KryptonLinkLabel1_PhienBanPhanMem.Font = New Font("Segoe UI", 8.064F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        KryptonLinkLabel1_PhienBanPhanMem.ForeColor = Color.FromArgb(CByte(192), CByte(0), CByte(192))
        KryptonLinkLabel1_PhienBanPhanMem.LinkColor = Color.White
        KryptonLinkLabel1_PhienBanPhanMem.Location = New Point(0, 652)
        KryptonLinkLabel1_PhienBanPhanMem.Name = "KryptonLinkLabel1_PhienBanPhanMem"
        KryptonLinkLabel1_PhienBanPhanMem.Size = New Size(163, 19)
        KryptonLinkLabel1_PhienBanPhanMem.TabIndex = 18
        KryptonLinkLabel1_PhienBanPhanMem.TabStop = True
        KryptonLinkLabel1_PhienBanPhanMem.Text = "Version 2024.2025.195.0"
        ' 
        ' KryptonButton4_NhatKyPhanMem
        ' 
        KryptonButton4_NhatKyPhanMem.CornerRoundingRadius = -1F
        KryptonButton4_NhatKyPhanMem.Dock = DockStyle.Top
        KryptonButton4_NhatKyPhanMem.Location = New Point(0, 295)
        KryptonButton4_NhatKyPhanMem.Name = "KryptonButton4_NhatKyPhanMem"
        KryptonButton4_NhatKyPhanMem.Size = New Size(174, 50)
        KryptonButton4_NhatKyPhanMem.StateCommon.Back.Color1 = Color.Transparent
        KryptonButton4_NhatKyPhanMem.StateCommon.Back.Color2 = Color.Transparent
        KryptonButton4_NhatKyPhanMem.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid
        KryptonButton4_NhatKyPhanMem.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
        KryptonButton4_NhatKyPhanMem.StateCommon.Content.ShortText.Color1 = Color.White
        KryptonButton4_NhatKyPhanMem.StateCommon.Content.ShortText.Color2 = Color.White
        KryptonButton4_NhatKyPhanMem.StateCommon.Content.ShortText.Font = New Font("Segoe UI", 12.096F)
        KryptonButton4_NhatKyPhanMem.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near
        KryptonButton4_NhatKyPhanMem.StatePressed.Back.Color1 = Color.FromArgb(CByte(200), CByte(255), CByte(255), CByte(255))
        KryptonButton4_NhatKyPhanMem.StatePressed.Back.Color2 = Color.FromArgb(CByte(200), CByte(255), CByte(255), CByte(255))
        KryptonButton4_NhatKyPhanMem.StatePressed.Border.Color1 = Color.Transparent
        KryptonButton4_NhatKyPhanMem.StatePressed.Border.Color2 = Color.Transparent
        KryptonButton4_NhatKyPhanMem.StatePressed.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top Or Krypton.Toolkit.PaletteDrawBorders.Bottom Or Krypton.Toolkit.PaletteDrawBorders.Left Or Krypton.Toolkit.PaletteDrawBorders.Right
        KryptonButton4_NhatKyPhanMem.StateTracking.Back.Color1 = Color.Transparent
        KryptonButton4_NhatKyPhanMem.StateTracking.Back.Color2 = Color.Transparent
        KryptonButton4_NhatKyPhanMem.StateTracking.Border.Color1 = Color.Transparent
        KryptonButton4_NhatKyPhanMem.StateTracking.Border.Color2 = Color.Transparent
        KryptonButton4_NhatKyPhanMem.StateTracking.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
        KryptonButton4_NhatKyPhanMem.StateTracking.Content.ShortText.Color1 = Color.Transparent
        KryptonButton4_NhatKyPhanMem.TabIndex = 17
        KryptonButton4_NhatKyPhanMem.Values.Text = "Nhật ký"
        ' 
        ' KryptonButton3_CongVanDi
        ' 
        KryptonButton3_CongVanDi.CornerRoundingRadius = -1F
        KryptonButton3_CongVanDi.Dock = DockStyle.Top
        KryptonButton3_CongVanDi.Location = New Point(0, 245)
        KryptonButton3_CongVanDi.Name = "KryptonButton3_CongVanDi"
        KryptonButton3_CongVanDi.Size = New Size(174, 50)
        KryptonButton3_CongVanDi.StateCommon.Back.Color1 = Color.Transparent
        KryptonButton3_CongVanDi.StateCommon.Back.Color2 = Color.Transparent
        KryptonButton3_CongVanDi.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid
        KryptonButton3_CongVanDi.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
        KryptonButton3_CongVanDi.StateCommon.Content.ShortText.Color1 = Color.White
        KryptonButton3_CongVanDi.StateCommon.Content.ShortText.Color2 = Color.White
        KryptonButton3_CongVanDi.StateCommon.Content.ShortText.Font = New Font("Segoe UI", 12.096F)
        KryptonButton3_CongVanDi.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near
        KryptonButton3_CongVanDi.StateCommon.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center
        KryptonButton3_CongVanDi.StatePressed.Back.Color1 = Color.FromArgb(CByte(200), CByte(255), CByte(255), CByte(255))
        KryptonButton3_CongVanDi.StatePressed.Back.Color2 = Color.FromArgb(CByte(200), CByte(255), CByte(255), CByte(255))
        KryptonButton3_CongVanDi.StatePressed.Border.Color1 = Color.Transparent
        KryptonButton3_CongVanDi.StatePressed.Border.Color2 = Color.Transparent
        KryptonButton3_CongVanDi.StatePressed.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top Or Krypton.Toolkit.PaletteDrawBorders.Bottom Or Krypton.Toolkit.PaletteDrawBorders.Left Or Krypton.Toolkit.PaletteDrawBorders.Right
        KryptonButton3_CongVanDi.StateTracking.Back.Color1 = Color.Transparent
        KryptonButton3_CongVanDi.StateTracking.Back.Color2 = Color.Transparent
        KryptonButton3_CongVanDi.StateTracking.Border.Color1 = Color.Transparent
        KryptonButton3_CongVanDi.StateTracking.Border.Color2 = Color.Transparent
        KryptonButton3_CongVanDi.StateTracking.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
        KryptonButton3_CongVanDi.StateTracking.Content.ShortText.Color1 = Color.Transparent
        KryptonButton3_CongVanDi.TabIndex = 13
        KryptonButton3_CongVanDi.Values.Text = "Công văn đi"
        ' 
        ' KryptonButton1_CongVanDen
        ' 
        KryptonButton1_CongVanDen.CornerRoundingRadius = -1F
        KryptonButton1_CongVanDen.Dock = DockStyle.Top
        KryptonButton1_CongVanDen.Location = New Point(0, 195)
        KryptonButton1_CongVanDen.Name = "KryptonButton1_CongVanDen"
        KryptonButton1_CongVanDen.Size = New Size(174, 50)
        KryptonButton1_CongVanDen.StateCommon.Back.Color1 = Color.Transparent
        KryptonButton1_CongVanDen.StateCommon.Back.Color2 = Color.Transparent
        KryptonButton1_CongVanDen.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
        KryptonButton1_CongVanDen.StateCommon.Content.ShortText.Color1 = Color.White
        KryptonButton1_CongVanDen.StateCommon.Content.ShortText.Font = New Font("Segoe UI", 12.096F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        KryptonButton1_CongVanDen.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near
        KryptonButton1_CongVanDen.StateCommon.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center
        KryptonButton1_CongVanDen.StateDisabled.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
        KryptonButton1_CongVanDen.StatePressed.Back.Color1 = Color.FromArgb(CByte(200), CByte(255), CByte(255), CByte(255))
        KryptonButton1_CongVanDen.StatePressed.Back.Color2 = Color.FromArgb(CByte(200), CByte(255), CByte(255), CByte(255))
        KryptonButton1_CongVanDen.StatePressed.Border.Color1 = Color.Transparent
        KryptonButton1_CongVanDen.StatePressed.Border.Color2 = Color.Transparent
        KryptonButton1_CongVanDen.StatePressed.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top Or Krypton.Toolkit.PaletteDrawBorders.Bottom Or Krypton.Toolkit.PaletteDrawBorders.Left Or Krypton.Toolkit.PaletteDrawBorders.Right
        KryptonButton1_CongVanDen.StateTracking.Back.Color1 = Color.Transparent
        KryptonButton1_CongVanDen.StateTracking.Back.Color2 = Color.Transparent
        KryptonButton1_CongVanDen.StateTracking.Border.Color1 = Color.Transparent
        KryptonButton1_CongVanDen.StateTracking.Border.Color2 = Color.Transparent
        KryptonButton1_CongVanDen.StateTracking.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
        KryptonButton1_CongVanDen.StateTracking.Content.ShortText.Color1 = Color.Transparent
        KryptonButton1_CongVanDen.TabIndex = 12
        KryptonButton1_CongVanDen.Values.Text = "Công văn đến"
        ' 
        ' KryptonButton1_TrangDauTien
        ' 
        KryptonButton1_TrangDauTien.CornerRoundingRadius = -1F
        KryptonButton1_TrangDauTien.Dock = DockStyle.Top
        KryptonButton1_TrangDauTien.Location = New Point(0, 145)
        KryptonButton1_TrangDauTien.Name = "KryptonButton1_TrangDauTien"
        KryptonButton1_TrangDauTien.Size = New Size(174, 50)
        KryptonButton1_TrangDauTien.StateCommon.Back.Color1 = Color.Transparent
        KryptonButton1_TrangDauTien.StateCommon.Back.Color2 = Color.Transparent
        KryptonButton1_TrangDauTien.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
        KryptonButton1_TrangDauTien.StateCommon.Content.ShortText.Color1 = Color.White
        KryptonButton1_TrangDauTien.StateCommon.Content.ShortText.Color2 = Color.Transparent
        KryptonButton1_TrangDauTien.StateCommon.Content.ShortText.Font = New Font("Segoe UI", 12.096F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        KryptonButton1_TrangDauTien.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near
        KryptonButton1_TrangDauTien.StateCommon.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center
        KryptonButton1_TrangDauTien.StateDisabled.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
        KryptonButton1_TrangDauTien.StatePressed.Back.Color1 = Color.FromArgb(CByte(200), CByte(255), CByte(255), CByte(255))
        KryptonButton1_TrangDauTien.StatePressed.Back.Color2 = Color.FromArgb(CByte(200), CByte(255), CByte(255), CByte(255))
        KryptonButton1_TrangDauTien.StatePressed.Border.Color1 = Color.Transparent
        KryptonButton1_TrangDauTien.StatePressed.Border.Color2 = Color.Transparent
        KryptonButton1_TrangDauTien.StatePressed.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Top Or Krypton.Toolkit.PaletteDrawBorders.Bottom Or Krypton.Toolkit.PaletteDrawBorders.Left Or Krypton.Toolkit.PaletteDrawBorders.Right
        KryptonButton1_TrangDauTien.StateTracking.Back.Color1 = Color.Transparent
        KryptonButton1_TrangDauTien.StateTracking.Back.Color2 = Color.Transparent
        KryptonButton1_TrangDauTien.StateTracking.Border.Color1 = Color.Transparent
        KryptonButton1_TrangDauTien.StateTracking.Border.Color2 = Color.Transparent
        KryptonButton1_TrangDauTien.StateTracking.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
        KryptonButton1_TrangDauTien.StateTracking.Content.ShortText.Color1 = Color.Transparent
        KryptonButton1_TrangDauTien.TabIndex = 11
        KryptonButton1_TrangDauTien.Values.Text = "Trang chủ"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Dock = DockStyle.Top
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(0, 0)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(174, 145)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 6
        PictureBox1.TabStop = False
        ' 
        ' PanelTop
        ' 
        PanelTop.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        PanelTop.Controls.Add(TableLayoutPanel1)
        PanelTop.Dock = DockStyle.Top
        PanelTop.Location = New Point(174, 0)
        PanelTop.Name = "PanelTop"
        PanelTop.Size = New Size(856, 52)
        PanelTop.TabIndex = 1
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 3
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 12.3164568F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 59.1224022F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 28.637413F))
        TableLayoutPanel1.Controls.Add(Label2, 2, 0)
        TableLayoutPanel1.Controls.Add(Label1, 1, 0)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 0, 0)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 1
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Size = New Size(856, 52)
        TableLayoutPanel1.TabIndex = 0
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Left
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9.216F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Blue
        Label2.Location = New Point(613, 15)
        Label2.Name = "Label2"
        Label2.Size = New Size(17, 21)
        Label2.TabIndex = 5
        Label2.Text = "*"
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.None
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Blue
        Label1.Location = New Point(230, 13)
        Label1.Name = "Label1"
        Label1.Size = New Size(254, 25)
        Label1.TabIndex = 4
        Label1.Text = "TÊN PHẦN MỀM MÈO CAM"
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 2
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 16.666666F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 83.3333359F))
        TableLayoutPanel2.Controls.Add(MoMenuPhanMem, 1, 0)
        TableLayoutPanel2.Controls.Add(PictureBox2, 0, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(3, 3)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 1
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.Size = New Size(99, 46)
        TableLayoutPanel2.TabIndex = 6
        ' 
        ' MoMenuPhanMem
        ' 
        MoMenuPhanMem.Anchor = AnchorStyles.Left
        MoMenuPhanMem.CornerRoundingRadius = -1F
        MoMenuPhanMem.Location = New Point(19, 7)
        MoMenuPhanMem.Name = "MoMenuPhanMem"
        MoMenuPhanMem.Size = New Size(74, 31)
        MoMenuPhanMem.StateCommon.Content.ShortText.Font = New Font("Segoe UI", 6.9119997F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        MoMenuPhanMem.TabIndex = 6
        MoMenuPhanMem.Values.Text = "Ẩn menu"
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Dock = DockStyle.Fill
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(3, 3)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(10, 40)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 7
        PictureBox2.TabStop = False
        ' 
        ' PanelContainer
        ' 
        PanelContainer.Dock = DockStyle.Fill
        PanelContainer.Location = New Point(174, 52)
        PanelContainer.Name = "PanelContainer"
        PanelContainer.Size = New Size(856, 619)
        PanelContainer.TabIndex = 2
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1030, 671)
        Controls.Add(PanelContainer)
        Controls.Add(PanelTop)
        Controls.Add(PanelLeft)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form3"
        Text = "Phần mềm quản lý văn bản"
        PanelLeft.ResumeLayout(False)
        PanelLeft.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        PanelTop.ResumeLayout(False)
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        TableLayoutPanel2.ResumeLayout(False)
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PanelLeft As Panel
    Friend WithEvents PanelTop As Panel
    Friend WithEvents PanelContainer As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents KryptonButton4_NhatKyPhanMem As Krypton.Toolkit.KryptonButton
    Friend WithEvents KryptonButton3_CongVanDi As Krypton.Toolkit.KryptonButton
    Friend WithEvents KryptonButton1_CongVanDen As Krypton.Toolkit.KryptonButton
    Friend WithEvents KryptonButton1_TrangDauTien As Krypton.Toolkit.KryptonButton
    Friend WithEvents Label2 As Label
    Friend WithEvents KryptonLinkLabel1_PhienBanPhanMem As LinkLabel
    Friend WithEvents Timer1 As Timer
    Friend WithEvents MoMenuPhanMem As Krypton.Toolkit.KryptonButton
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents KryptonButton2_Thoat As Krypton.Toolkit.KryptonButton
    Friend WithEvents KryptonButton1_CaiDat As Krypton.Toolkit.KryptonButton
End Class
