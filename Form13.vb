Imports System.Data.SQLite
Imports System.Diagnostics
Imports System.IO
Imports System.Threading.Tasks
Imports ClosedXML.Excel
Public Class Form13
    Private dtNhatKy As DataTable
    Private currentPage As Integer = 1
    Private pageSize As Integer = 35 ' tăng kích thước trang để tối ưu với dữ liệu lớn
    Private totalPage As Integer = 1
    Private totalRows As Integer = 0
    Private ReadOnly connectionString4 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL4 & ";Version=3;"
    Private WithEvents timerClock As New Timer With {.Interval = 1000}
    Private Sub Form17_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        With Me
            .WindowState = FormWindowState.Maximized
            .DoubleBuffered = True
            .AcceptButton = btn_TrangTiepTheo
        End With
        TaoBangNhatKy()                        ' Tạo bảng nếu chưa có
        AddHandler timerClock.Tick, AddressOf TimerClock_Tick
        timerClock.Start()
        DongBoChieuCaoPictureBox()
        lblUser.Text = "👤 Người dùng: " & My.Settings.TenTaiKhoanDangNhap
        Me.KeyPreview = True
        KichHoatESC(Me)
    End Sub
    Private Async Sub Form17_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Await LoadNhatKyTrangAsync(True)
        DatLaiTenCotChoMeoCam(DataGridView1)
        UpdateLblTrang()
        Me.ContextMenuStrip = ContextMenuStrip1
        ' Gán cho tất cả control con (đệ quy) — đơn giản và hiệu quả
        AssignContextMenuToAllControls(Me, ContextMenuStrip1)
    End Sub

    Private Sub AssignContextMenuToAllControls(parent As Control, cms As ContextMenuStrip)
        For Each c As Control In parent.Controls
            c.ContextMenuStrip = cms
            If c.HasChildren Then
                AssignContextMenuToAllControls(c, cms)
            End If
        Next
    End Sub
    Private Sub DatLaiTenCotChoMeoCam(dgv As DataGridView)
        Dim headerMap As New Dictionary(Of String, String) From {
        {"ThoiGian", "⏰ Thời gian"},
        {"TenMay", "💻 Tên máy"},
        {"ID_CPU", "Serial CPU"},
        {"TaiKhoan", "👤 Tài khoản"},
        {"HanhDong", "📌 Hành động"},
        {"GhiChu", "📝 Ghi chú"}
    }
        For Each col As DataGridViewColumn In dgv.Columns
            If headerMap.ContainsKey(col.Name) Then
                col.HeaderText = headerMap(col.Name)
            End If
        Next
    End Sub
    Private Sub DongBoChieuCaoPictureBox()
        Dim h = btn_TroLai.Height
        For Each pb As Control In {PictureBox2, PictureBox3}
            If pb IsNot Nothing Then pb.Height = h
        Next
    End Sub
    ' 🔹 Bắt Ctrl + phím trên toàn bộ Form (cả DataGridView, TextBox, Button…)
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If (keyData And Keys.Control) = Keys.Control Then
            Dim key = keyData And Not Keys.Control
            HandleCtrlKeys(key)
            Return True ' Ngăn phím tiếp tục tới control
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function
    Private Sub TimerClock_Tick(sender As Object, e As EventArgs) Handles timerClock.Tick
        Try
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy")
        Catch ex As Exception
            ' Nếu có lỗi thì log ra để timer không bị ngưng
            Debug.WriteLine("Lỗi TimerClock: " & ex.Message)
        End Try
    End Sub
    Private Sub UpdateLblTrang()
        With lblTrang
            .Spring = True
            .TextAlign = ContentAlignment.MiddleCenter
            .Text = $"📄 Trang {currentPage}/{totalPage} ({totalRows} dòng)"
        End With
    End Sub
    Private Async Function LoadNhatKyTrangAsync(Optional alwaysGoLast As Boolean = False) As Task
        Try
            Dim dt As DataTable = Nothing
            Dim rowsCount As Integer = 0
            Await Task.Run(Sub()
                               Using conn As New SQLiteConnection(connectionString4)
                                   conn.Open()
                                   Using cmdCount As New SQLiteCommand("SELECT COUNT(*) FROM NhatKyUngDung", conn)
                                       rowsCount = Convert.ToInt32(cmdCount.ExecuteScalar())
                                   End Using
                                   ' Tính tổng số trang
                                   Dim tmpTotalPage As Integer = CInt(Math.Ceiling(rowsCount / pageSize))
                                   If alwaysGoLast AndAlso tmpTotalPage > 0 Then currentPage = tmpTotalPage
                                   totalRows = rowsCount
                                   totalPage = tmpTotalPage
                                   ' Lấy dữ liệu phân trang
                                   Dim offset As Integer = (currentPage - 1) * pageSize
                                   Dim sql As String =
    $"SELECT ThoiGian, TenMay, ID_CPU, TaiKhoan, HanhDong, GhiChu " &
    $"FROM NhatKyUngDung " &
    $"ORDER BY ID ASC LIMIT {pageSize} OFFSET {offset}"
                                   Dim localDt As New DataTable()
                                   Using adapter As New SQLiteDataAdapter(sql, conn)
                                       adapter.Fill(localDt)
                                   End Using
                                   ' Giải mã dữ liệu
                                   Dim columnsToDecrypt As String() = {"ThoiGian", "TenMay", "ID_CPU", "TaiKhoan", "HanhDong", "GhiChu"}
                                   For Each row As DataRow In localDt.Rows
                                       For Each col As String In columnsToDecrypt
                                           row(col) = GiaiMa(row(col).ToString())
                                       Next
                                   Next
                                   dt = localDt
                               End Using
                           End Sub)
            ' --- Cập nhật UI trên UI thread ---
            If dt IsNot Nothing Then
                With DataGridView1
                    .SuspendLayout()
                    .DataSource = Nothing
                    .DataSource = dt
                    ' --- Áp dụng FillWeight cố định ---
                    Dim tyLeCot As New Dictionary(Of String, Integer) From {
                    {"ThoiGian", 10},
                    {"TenMay", 10},
                    {"ID_CPU", 10},
                    {"TaiKhoan", 20},
                    {"HanhDong", 30},
                    {"GhiChu", 20}
                }
                    For Each kvp In tyLeCot
                        If .Columns.Contains(kvp.Key) Then
                            .Columns(kvp.Key).FillWeight = kvp.Value
                        End If
                    Next
                    .ResumeLayout()
                End With
                ' Định dạng DataGridView lần đầu
                If DataGridView1.Columns.Count > 0 AndAlso DataGridView1.Tag Is Nothing Then
                    DinhDangDataGridView(DataGridView1)
                    DataGridView1.Tag = True
                End If
                ' Cập nhật nhãn trang
                UpdateLblTrang()
            End If
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi load nhật ký: " & ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Private Async Function TaiLaiNhatKyAsync(Optional alwaysGoLast As Boolean = False) As Task
        Await LoadNhatKyTrangAsync(alwaysGoLast)
        DatLaiTenCotChoMeoCam(DataGridView1)
        UpdateLblTrang()
    End Function
    ' --- Nút trở lại ---
    Private Async Sub btn_TroLai_Click(sender As Object, e As EventArgs) Handles btn_TroLai.Click
        If currentPage > 1 Then
            currentPage -= 1
            Await TaiLaiNhatKyAsync(False)
        Else
            ' Đã ở trang đầu → phát âm thanh cảnh báo
            Module_AmThanh.PhatAmThanh()
        End If
    End Sub
    ' --- Nút trang tiếp theo ---
    Private Async Sub btn_TrangTiepTheo_Click(sender As Object, e As EventArgs) Handles btn_TrangTiepTheo.Click
        If currentPage < totalPage Then
            currentPage += 1
            Await TaiLaiNhatKyAsync(False)
        Else
            ' Đã ở trang cuối → phát âm thanh cảnh báo
            Module_AmThanh.PhatAmThanh()
        End If
    End Sub
    ' 🔹 Nút làm mới (có Label thông báo riêng)
    Private Sub DinhDangDataGridView(dgv As DataGridView)
        With dgv
            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .RowHeadersVisible = False
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .Font = New Font("Segoe UI", 9, FontStyle.Regular)
        End With
        DatLaiTenCotChoMeoCam(DataGridView1)
        Dim tyLeCot As New Dictionary(Of String, Integer) From {
    {"ThoiGian", 10},
    {"TenMay", 10},
    {"ID_CPU", 10},
    {"TaiKhoan", 20},
    {"HanhDong", 30},
    {"GhiChu", 20}
}
        For Each kvp In tyLeCot
            If dgv.Columns.Contains(kvp.Key) Then
                dgv.Columns(kvp.Key).FillWeight = kvp.Value
            End If
        Next
        RemoveHandler dgv.CellPainting, AddressOf Dgv_CellPainting_Gradient
        AddHandler dgv.CellPainting, AddressOf Dgv_CellPainting_Gradient
    End Sub
    Private Sub Dgv_CellPainting_Gradient(sender As Object, e As DataGridViewCellPaintingEventArgs)
        Dim dgv = DirectCast(sender, DataGridView)
        If e.RowIndex = -1 AndAlso e.ColumnIndex >= 0 Then
            Using b As New Drawing2D.LinearGradientBrush(e.CellBounds,
                                                     Color.FromArgb(245, 245, 255), ' sáng trên
                                                     Color.FromArgb(200, 200, 240), ' đậm dưới
                                                     Drawing2D.LinearGradientMode.Vertical)
                e.Graphics.FillRectangle(b, e.CellBounds)
            End Using
            e.Graphics.DrawRectangle(Pens.LightGray, e.CellBounds)
            TextRenderer.DrawText(e.Graphics,
                              e.FormattedValue.ToString(),
                              dgv.ColumnHeadersDefaultCellStyle.Font,
                              e.CellBounds,
                              dgv.ColumnHeadersDefaultCellStyle.ForeColor,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
            e.Handled = True
        End If
    End Sub


    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Dim message As String = "📌 Nhật ký hệ thống (System Log) giúp theo dõi và bảo vệ phần mềm với các mục tiêu chính:" & vbCrLf & vbCrLf &
                            "1. Theo dõi lỗi phần mềm: Ghi nhận và xử lý các lỗi phát sinh trong quá trình sử dụng." & vbCrLf &
                            "2. Giám sát hoạt động người dùng: Ghi lại các hành động quan trọng, đảm bảo minh bạch." & vbCrLf &
                            "3. Ngăn chặn hành vi phá hoại: Phát hiện thao tác trái phép, truy cập không hợp lệ hoặc thay đổi nguy hại." & vbCrLf &
                            "4. Lưu log sửa đổi và cập nhật phần mềm: Giúp admin theo dõi các bản vá lỗi chạy trên nhiều thế hệ máy." & vbCrLf & vbCrLf &
                            "💡 Mục đích tổng thể: Giúp Admin và người dùng nắm được tình trạng hệ thống, bảo mật và duy trì hoạt động ổn định."

        MessageBox.Show(message, "Thông tin Nhật ký phần mềm", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' 🔹 Hàm dùng chung để xóa nhật ký


    Private mainForm As Form3
    ' Constructor nhận tham chiếu Form23
    Public Sub New(owner As Form3)
        InitializeComponent()
        mainForm = owner
    End Sub

    Private Sub ChiaSeNhatKy_ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChiaSeNhatKy_ToolStripMenuItem.Click
        Chiasenhatkyphnamem()
    End Sub
    Private Sub Chiasenhatkyphnamem()
        Try
            Dim colsToExport As String() = {"ThoiGian", "TenMay", "ID_CPU", "TaiKhoan", "HanhDong", "GhiChu"}
            Dim headerMap As New Dictionary(Of String, String) From {
            {"ThoiGian", "⏰ Thời gian"},
            {"TenMay", "💻 Tên máy"},
            {"ID_CPU", "Serial CPU"},
            {"TaiKhoan", "👤 Tài khoản"},
            {"HanhDong", "📌 Hành động"},
            {"GhiChu", "📝 Ghi chú"}
        }
            Dim dt As New DataTable
            Using conn As New SQLiteConnection(connectionString4)
                conn.Open()
                ' Truy vấn chỉ lấy các cột cần thiết
                Dim sql As String = "SELECT ThoiGian, TenMay, ID_CPU, TaiKhoan, HanhDong, GhiChu FROM NhatKyUngDung ORDER BY ID ASC"
                Using da As New SQLiteDataAdapter(sql, conn)
                    da.Fill(dt)
                End Using
            End Using
            If dt.Rows.Count = 0 Then
                MessageBox.Show("❌ Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            ' ===== Giải mã dữ liệu trước khi xuất =====
            For Each row As DataRow In dt.Rows
                For Each colName As String In colsToExport
                    If dt.Columns.Contains(colName) AndAlso row(colName) IsNot DBNull.Value Then
                        row(colName) = GiaiMa(row(colName).ToString())
                    End If
                Next
            Next
            ' ===== Hộp thoại lưu =====
            Dim defaultName As String = $"Xuat_NhatKyPhanMem_{Date.Now:HH-mm-ss_dd-MM-yyyy}.xlsx"
            Dim saveDlg As New SaveFileDialog With {
    .Filter = "Excel Workbook|*.xlsx",
    .Title = "Chọn nơi lưu toàn bộ nhật ký",
    .FileName = defaultName,
    .InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
}
            If saveDlg.ShowDialog() <> DialogResult.OK Then Return
            Dim filePath As String = saveDlg.FileName
            ' ===== Đưa dữ liệu vào mảng 2 chiều =====
            Dim rowCount As Integer = dt.Rows.Count
            Dim colCount As Integer = colsToExport.Length
            Dim data(rowCount, colCount - 1) As Object
            ' Ghi header từ headerMap
            For c As Integer = 0 To colCount - 1
                Dim colName = colsToExport(c)
                data(0, c) = If(headerMap.ContainsKey(colName), headerMap(colName), colName)
            Next
            ' Ghi dữ liệu
            For r As Integer = 0 To rowCount - 1
                For c As Integer = 0 To colCount - 1
                    data(r + 1, c) = If(dt.Rows(r)(colsToExport(c)) IsNot DBNull.Value, dt.Rows(r)(colsToExport(c)).ToString(), "")
                Next
            Next
            ' ===== Xuất Excel bằng ClosedXML =====
            Using wb As New ClosedXML.Excel.XLWorkbook()
                Dim ws = wb.Worksheets.Add("PhanMemQuanLyVanBan")
                ' Ghi header
                For c As Integer = 0 To colCount - 1
                    ws.Cell(1, c + 1).Value = If(headerMap.ContainsKey(colsToExport(c)),
                                     headerMap(colsToExport(c)),
                                     colsToExport(c))
                    ws.Cell(1, c + 1).Style.Font.Bold = True
                Next
                ' Ghi dữ liệu (InsertData từ DataTable để nhanh hơn)
                Dim exportRows = dt.AsEnumerable().Select(Function(r) colsToExport.Select(Function(col) r(col).ToString()).ToArray())
                ws.Cell(2, 1).InsertData(exportRows)
                ws.Columns().AdjustToContents()
                wb.SaveAs(filePath)
            End Using
            ' ===== Hỏi mở file ngay =====
            If MessageBox.Show($"Xuất nhật ký phần mềm thành công!" & vbCrLf &
                           "Bạn có muốn mở ngay không?",
                           "Hoàn tất", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Try
                    Process.Start(New ProcessStartInfo(filePath) With {.UseShellExecute = True})
                Catch ex As Exception
                    MessageBox.Show("Không thể mở file: " & ex.Message,
                                "Lỗi mở file", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
            End If
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi xuất Excel: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Async Sub LamMoi_ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LamMoi_ToolStripMenuItem.Click
        ' Chỉ hiển thị label trong nút này
        Label2.Text = "Đang làm mới cơ sở dữ liệu!"
        Module_TuongThich.LamMoiLabel(Label2, 500)
        Await TaiLaiNhatKyAsync()
    End Sub

    Private Sub GoiY_ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GoiY_ToolStripMenuItem.Click
        Dim phimTat As String = "💡 Chào bạn! Đây là các phím tắt Ctrl giúp bạn thao tác nhanh trên nhật ký phần mềm:" & vbCrLf & vbCrLf &
                                 "Ctrl + R (Làm mới trang nhật ký)" & vbCrLf &
                                 "Ctrl + S (Xuất toàn bộ nhật ký ra Excel)" & vbCrLf &
                                 "Ctrl + D (Xóa toàn bộ nhật ký)" & vbCrLf &
                                 "Ctrl + → (Chuyển sang trang tiếp theo)" & vbCrLf &
                                 "Ctrl + ← (Quay lại trang trước)" & vbCrLf &
                                 "Ctrl + Q (Trở về màn hình chính)" & vbCrLf & vbCrLf &
                                 "🌟 Mẹo: Sử dụng các phím tắt này sẽ giúp bạn tiết kiệm thời gian và thao tác mượt mà hơn."
        MessageBox.Show(phimTat, "🎯 Gợi ý phím tắt", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
    Private Sub TroLaiTrangTruoc_ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TroLaiTrangTruoc_ToolStripMenuItem.Click
        btn_TroLai.PerformClick()
    End Sub
    Private Sub DiToiTrangTiepTheo_ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DiToiTrangTiepTheo_ToolStripMenuItem.Click
        btn_TrangTiepTheo.PerformClick()
    End Sub

    Private Async Sub Xoa_ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Xoa_ToolStripMenuItem.Click
        Await ThucHienXoaTatCaAsync()
    End Sub

    ' 🔹 Hàm xử lý Ctrl + phím
    ' Đặt ngoài cùng trong class Form (Form17 chẳng hạn)
    Private ctrlActions As Dictionary(Of Keys, Func(Of Task))
    Private Async Sub HandleCtrlKeys(key As Keys)
        ' Khởi tạo 1 lần duy nhất
        If ctrlActions Is Nothing Then
            ctrlActions = New Dictionary(Of Keys, Func(Of Task)) From {
            {Keys.S, Function()
                         Chiasenhatkyphnamem()
                         Return Task.CompletedTask
                     End Function},
            {Keys.D, Function() ThucHienXoaTatCaAsync()},
            {Keys.Right, Function()
                             btn_TrangTiepTheo_Click(Me, EventArgs.Empty)
                             Return Task.CompletedTask
                         End Function},
            {Keys.Left, Function()
                            btn_TroLai_Click(Me, EventArgs.Empty)
                            Return Task.CompletedTask
                        End Function},
            {Keys.Q, Function()
                         Return Task.CompletedTask
                     End Function}
        }
        End If
        ' Gọi hành động nếu tồn tại
        If ctrlActions.ContainsKey(key) Then
            Await ctrlActions(key).Invoke()
        End If
    End Sub

    ' Hàm dùng chung để trở về trang chủ

    Private Async Function ThucHienXoaTatCaAsync() As Task
        Using frm As New Form16()
            frm.StartPosition = FormStartPosition.CenterParent
            Dim result = frm.ShowDialog()

            If result = DialogResult.OK Then
                Try
                    Using conn As New SQLiteConnection(connectionString4)
                        conn.Open()
                        Using cmd As New SQLiteCommand(conn)
                            ' Xóa bảng nếu tồn tại
                            cmd.CommandText = "DROP TABLE IF EXISTS NhatKyUngDung;"
                            cmd.ExecuteNonQuery()

                            ' Tạo lại bảng với cấu trúc nguyên vẹn
                            cmd.CommandText = "
                           CREATE TABLE ""NhatKyUngDung"" (
                               ""ID"" INTEGER NOT NULL,
                               ""ThoiGian"" TEXT,
                               ""TenMay"" TEXT,
                               ""ID_CPU"" TEXT,
                               ""TaiKhoan"" TEXT,
                               ""HanhDong"" TEXT,
                               ""GhiChu"" TEXT,
                               PRIMARY KEY(""ID"" AUTOINCREMENT)
                           );
                       "
                            cmd.ExecuteNonQuery()
                        End Using
                    End Using

                    ' Ghi nhật ký thao tác
                    GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Xóa toàn bộ nhật ký", "Thành công")
                    currentPage = 1
                    Await LoadNhatKyTrangAsync()

                    Label2.Text = "Đã xóa toàn bộ nhật ký và tạo lại bảng!"
                    Module_TuongThich.LamMoiLabel(Label2, 1000)
                Catch ex As Exception
                    Label2.Text = "Lỗi khi xóa và tạo lại bảng"
                    Module_TuongThich.LamMoiLabel(Label2, 1000)
                End Try
            End If
        End Using
    End Function
    ' --- Sự kiện nhấp đúp chuột trên DataGridView ---
    ' --- Sự kiện nhấp đúp chuột trên DataGridView ---
    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        ' Chỉ xử lý khi click vào dòng dữ liệu thật
        If e.RowIndex < 0 OrElse e.RowIndex >= DataGridView1.Rows.Count Then Exit Sub
        Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
        ' Hàm phụ an toàn lấy giá trị ô
        Dim GetValue As Func(Of String, String) =
        Function(colName As String)
            If DataGridView1.Columns.Contains(colName) AndAlso
               row.Cells(colName).Value IsNot Nothing Then
                Return row.Cells(colName).Value.ToString().Trim()
            End If
            Return "(Không có dữ liệu)"
        End Function
        ' Gom tất cả thông tin vào mảng
        Dim info() As String = {
        $"⏰ Thời gian:   {GetValue("ThoiGian")}",
        $"💻 Tên máy:     {GetValue("TenMay")}",
        $"🔢 Serial CPU:  {GetValue("ID_CPU")}",
        $"👤 Tài khoản:   {GetValue("TaiKhoan")}",
        $"📌 Hành động:   {GetValue("HanhDong")}",
        $"📝 Ghi chú:     {GetValue("GhiChu")}",
        "",
        $"📅 Ngày giờ khai thác: {DateTime.Now:dd/MM/yyyy HH:mm:ss}"
    }
        ' Hiển thị thông tin chi tiết
        MessageBox.Show(String.Join(Environment.NewLine, info),
                    "📋 Thông tin chi tiết nhật ký",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)
    End Sub

End Class
' 🔹 Extension để bật DoubleBuffered cho DataGridView
Module DataGridViewHelper
    <Runtime.CompilerServices.Extension>
    Public Sub DoubleBuffered(dgv As DataGridView, setting As Boolean)
        Dim dgvType As Type = dgv.GetType()
        Dim pi As Reflection.PropertyInfo = dgvType.GetProperty("DoubleBuffered", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        pi.SetValue(dgv, setting, Nothing)
    End Sub

End Module
