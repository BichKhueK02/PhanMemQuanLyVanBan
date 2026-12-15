Imports System.Data.SQLite
Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Reflection
Imports System.Runtime.InteropServices
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.DataVisualization.Charting
Imports ClosedXML.Excel
Imports DocumentFormat.OpenXml.Drawing
Imports DocumentFormat.OpenXml.Office2016.Drawing
Imports DocumentFormat.OpenXml.Packaging
Imports DocumentFormat.OpenXml.Spreadsheet
Imports DocumentFormat.OpenXml.Wordprocessing
Imports OpenXmlPowerTools
Imports Krypton.Toolkit
Imports Word = DocumentFormat.OpenXml.Wordprocessing

Public Class Form2
    Private ReadOnly connectionString1 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL1 & ";Version=3;"
    Private ReadOnly connectionString2 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL2 & ";Version=3;"
    Private ReadOnly connectionString3 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL3 & ";Version=3;"
    Private ReadOnly connectionString4 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL4 & ";Version=3;"

    Dim DuongDanThuMucCanLoad As String = ""
    Private colorTimer As New Timer()
    Private chieuCaoChuan As Integer
    Private Split1Ori As Orientation
    Private Split1Distance As Integer
    Private Split1P1Collapsed As Boolean
    Private Split1P2Collapsed As Boolean

    Private Split2Ori As Orientation
    Private Split2Distance As Integer
    Private Split2P1Collapsed As Boolean
    Private Split2P2Collapsed As Boolean
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or ControlStyles.OptimizedDoubleBuffer, True)
        Me.UpdateStyles()
        Me.KeyPreview = True
        With Timer1
            .Interval = 5000
            .Enabled = True
        End With
        KichHoatESC(Me)
        LoadThongTinTaiKhoan()
        If My.Settings.AutoVeBieuDoBar Then
            LoadChart_CongVanDen()
        End If        '' Text_TenHoSo.Focus()
    End Sub

    Private isClosingHandled As Boolean = False
    Private Sub MenuItem_MouseEnter(sender As Object, e As EventArgs)
        Dim menuItem As ToolStripMenuItem = DirectCast(sender, ToolStripMenuItem)
        If menuItem.HasDropDownItems Then
            menuItem.ShowDropDown()
        End If
    End Sub
    Public Sub ApDungAotuAnHienMenu(bat As Boolean)
        ' Gỡ tất cả handler cũ để tránh bị add nhiều lần
        For Each item As ToolStripMenuItem In MenuStrip1.Items
            RemoveHandler item.MouseEnter, AddressOf MenuItem_MouseEnter
        Next
        If bat Then
            For Each item As ToolStripMenuItem In MenuStrip1.Items
                AddHandler item.MouseEnter, AddressOf MenuItem_MouseEnter
            Next
        End If
    End Sub

    Private chartToolTip As New System.Windows.Forms.ToolTip()
    Private lastPointIndex As Integer = -1
    Private lastSeriesName As String = ""
    ' 🔹 Trả về tên thứ chính xác theo Việt Nam

    Public Sub OpenOrFocusForm(Of T As {Form, New})(ownerForm As Form, Optional modal As Boolean = False)
        ' Nếu form đã mở thì focus lại
        For Each frm As Form In Application.OpenForms
            If TypeOf frm Is T Then
                frm.BringToFront()
                frm.WindowState = FormWindowState.Normal
                frm.Activate()
                Return
            End If
        Next
        ' Nếu chưa có thì tạo mới
        Dim newForm As New T()
        newForm.ShowInTaskbar = False
        newForm.Owner = ownerForm
        newForm.StartPosition = FormStartPosition.CenterParent

        If modal Then
            newForm.ShowDialog(ownerForm)
        Else
            newForm.Show()
        End If
    End Sub
    Private Sub LoadThongTinTaiKhoan()
        Try
            ' --- Xóa dữ liệu cũ
            KryptonDataGridView1.DataSource = Nothing
            KryptonDataGridView1.Rows.Clear()

            ' --- Tạo DataTable hiển thị theo chiều dọc
            Dim dtDisplay As New DataTable()
            dtDisplay.Columns.Add("Thuộc tính", GetType(String))
            dtDisplay.Columns.Add("Giá trị", GetType(String))

            ' --- Lấy tổng số công văn 1 lần
            Dim soLuongDen As Integer = 0
            Dim soLuongDi As Integer = 0
            Using conn2 As New SQLiteConnection(connectionString2)
                conn2.Open()
                soLuongDen = Convert.ToInt32(New SQLiteCommand("SELECT COUNT(*) FROM CongVanDen", conn2).ExecuteScalar())
            End Using
            Using conn3 As New SQLiteConnection(connectionString3)
                conn3.Open()
                soLuongDi = Convert.ToInt32(New SQLiteCommand("SELECT COUNT(*) FROM CongVanDi", conn3).ExecuteScalar())
            End Using

            ' --- Lấy thông tin tài khoản
            Using conn As New SQLiteConnection(connectionString4)
                conn.Open()
                Dim sql As String = "SELECT DISTINCT TenTaiKhoan, ThoiGianDangNhapLanCuoi FROM Thongtin ORDER BY ID ASC"
                Using cmd As New SQLiteCommand(sql, conn)
                    Dim da As New SQLiteDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)

                    For Each row As DataRow In dt.Rows
                        dtDisplay.Rows.Add("Tên tài khoản", row("TenTaiKhoan").ToString())
                        dtDisplay.Rows.Add("Thời gian đăng nhập cuối", row("ThoiGianDangNhapLanCuoi").ToString())
                        dtDisplay.Rows.Add("Số lượng công văn đến", soLuongDen.ToString())
                        dtDisplay.Rows.Add("Số lượng công văn đi", soLuongDi.ToString())
                        dtDisplay.Rows.Add("", "") ' Dòng trống phân cách tài khoản
                    Next
                End Using
            End Using
            ' --- Gán dữ liệu vào DataGridView
            ' --- Gán dữ liệu vào DataGridView
            KryptonDataGridView1.DataSource = dtDisplay

            ' --- Cấu hình hiển thị
            With KryptonDataGridView1
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                .ReadOnly = True
                .AllowUserToAddRows = False
                .AllowUserToDeleteRows = False
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect
                .MultiSelect = False
                .RowHeadersVisible = False
                .BackgroundColor = System.Drawing.Color.WhiteSmoke
                .AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.AliceBlue
                .ColumnHeadersDefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
                .DefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9)

                ' --- Chia độ rộng 2 cột
                If .Columns.Count = 2 Then
                    .Columns(0).FillWeight = 20    ' Cột Thuộc tính ~10%
                    .Columns(1).FillWeight = 80    ' Cột Giá trị ~90%
                End If
            End With


        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi load dữ liệu Thông tin: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub ThongTinUngDung_Click(sender As Object, e As EventArgs) Handles ThongTinUngDung.Click
        Module_TuongThich.ThongTinPhanMem()
    End Sub
    Private Sub ThongTinNguoiTrien_Click(sender As Object, e As EventArgs) Handles ThongTinNguoiTrien.Click
        OpenOrFocusForm(Of Form7)(Me)
    End Sub
    Public Sub LoadChart_CongVanDen()
        Try
            ' --- Reset chart ---
            Chart1.Series.Clear()
            Chart1.Titles.Clear()
            Chart1.Legends.Clear()
            Chart1.Titles.Add("Thống kê Công văn đến theo thể loại")

            Dim ca As System.Windows.Forms.DataVisualization.Charting.ChartArea = Chart1.ChartAreas(0)
            With ca
                .AxisX.Title = "Thể loại văn bản"
                .AxisY.Title = "Số lượng"
                .AxisX.Interval = 1
                .AxisX.LabelStyle.Angle = -45
                .AxisX.LabelStyle.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
                .AxisY.LabelStyle.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Regular)
                .AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray
                .AxisX.MajorGrid.Enabled = False
                .AxisX.LabelStyle.IsStaggered = False
                .AxisX.LabelStyle.Interval = 1
            End With

            ' --- B1. Lấy dữ liệu thô từ SQLite và giải mã ---
            Dim dsLoai As New List(Of String)
            Using conn As New SQLiteConnection(connectionString2)
                conn.Open()
                Dim sql As String = "SELECT TheLoaiVanBan FROM CongVanDen WHERE TheLoaiVanBan IS NOT NULL AND TRIM(TheLoaiVanBan) <> ''"
                Using cmd As New SQLiteCommand(sql, conn)
                    Using reader As SQLiteDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim loaiRaw As String = reader("TheLoaiVanBan").ToString()
                            Dim loaiGiaiMa As String = GiaiMa(loaiRaw) ' gọi hàm giải mã của bạn
                            If Not String.IsNullOrWhiteSpace(loaiGiaiMa) Then
                                dsLoai.Add(loaiGiaiMa.Trim())
                            End If
                        End While
                    End Using
                End Using
            End Using

            ' --- B2. Nhóm và đếm (chắc chắn distinct by exact string) ---
            Dim thongKe = From l In dsLoai
                          Group l By Key = l Into Count()
                          Order By Count Descending
                          Select New With {.Loai = Key, .SoLuong = Count}

            ' Debug: in ra console để kiểm tra (bỏ nếu ổn)
            For Each it In thongKe
                Debug.Print($"Loai='{it.Loai}'  SoLuong={it.SoLuong}")
            Next

            ' --- Nếu không có dữ liệu thì thông báo và thoát ---
            If thongKe Is Nothing OrElse Not thongKe.Any() Then
                System.Windows.Forms.MessageBox.Show("Không có dữ liệu Công văn đến để vẽ biểu đồ.", "Thông báo",
                                                 System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information)
                Return
            End If

            ' --- B3. Tạo 1 series (mỗi thể loại -> 1 điểm trên series, hiển thị như nhiều cột) ---
            Dim series As New Series("Công văn đến")
            series.ChartType = SeriesChartType.Column
            series.IsValueShownAsLabel = True
            series.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
            series.CustomProperties = "PointWidth=0.55"
            series.IsXValueIndexed = True ' quan trọng: index theo vị trí để mỗi điểm thành 1 cột

            ' Thêm dữ liệu: Mỗi 'item' là 1 cột (1 point)
            For Each item In thongKe
                ' AddXY(XLabel, YValue)
                series.Points.AddXY(item.Loai, item.SoLuong)
            Next

            Chart1.Series.Add(series)

            ' --- B4. Set màu cho từng cột (mỗi point) ---
            Dim colors As System.Drawing.Color() = {
            System.Drawing.Color.CornflowerBlue,
            System.Drawing.Color.MediumSeaGreen,
            System.Drawing.Color.SkyBlue,
            System.Drawing.Color.Goldenrod,
            System.Drawing.Color.IndianRed,
            System.Drawing.Color.MediumPurple,
            System.Drawing.Color.DarkCyan,
            System.Drawing.Color.SteelBlue,
            System.Drawing.Color.DarkOrange
        }
            Dim idx As Integer = 0
            For Each p As DataPoint In series.Points
                p.Color = colors(idx Mod colors.Length)
                idx += 1
            Next

            ' Đảm bảo trục X hiển thị tất cả nhãn
            ca.AxisX.LabelStyle.Enabled = True
            ca.RecalculateAxesScale()

        Catch ex As Exception
            System.Windows.Forms.MessageBox.Show("Lỗi khi load Chart Công văn đến: " & ex.Message, "Lỗi",
                                            System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error)
        End Try
    End Sub

End Class