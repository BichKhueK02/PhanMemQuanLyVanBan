Imports System.Data.SQLite
Imports System.IO
Imports System.Runtime.InteropServices
Imports ClosedXML.Excel
Imports DocumentFormat.OpenXml.Office2010.Excel
Imports System.Diagnostics

Public Class Form4
    <DllImport("kernel32.dll", SetLastError:=True, CharSet:=CharSet.Unicode)>
    Private Shared Function MoveFileEx(lpExistingFileName As String, lpNewFileName As String, dwFlags As UInteger) As Boolean
    End Function
    Private Const MOVEFILE_DELAY_UNTIL_REBOOT As UInteger = &H4
    Private ReadOnly connectionString2 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL2 & ";Version=3;"
    Private selectedID As Integer = -1
    Private selectedPdfPath As String = String.Empty
    Private currentPage As Integer = 1
    Private pageSize As Integer = 50 ' số bản ghi mỗi trang
    Private totalRows As Integer = 0
    Private totalPages As Integer = 0
    Private openedPdfProcesses As New List(Of Process)
    Private openedPdfPaths As New List(Of String)
    Private Sub Form25_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.MinimumSize = New Size(800, 600)
        lblUser.Text = "👤 Người dùng: " & My.Settings.TenTaiKhoanDangNhap & "                                "
        lblStatus.Text = "🔔 Trạng thái:  Đang kết nối với cơ sở dữ liệu số 2"
        LoadData(1)
        KichHoatESC(Me)
        ' --- Biến toàn cục ---
        Me.ContextMenuStrip = ContextMenuStrip1
        ' Gán cho tất cả control con (đệ quy) — đơn giản và hiệu quả
        '       AssignContextMenuToAllControls(Me, ContextMenuStrip1)
        DemTongSoDong()
        LoadData()
    End Sub

    Private Sub AssignContextMenuToAllControls(parent As Control, cms As ContextMenuStrip)
        For Each c As Control In parent.Controls
            c.ContextMenuStrip = cms
            If c.HasChildren Then
                AssignContextMenuToAllControls(c, cms)
            End If
        Next
    End Sub

    ' --- Đếm tổng số dòng để phân trang ---
    Private Sub DemTongSoDong()
        Try
            Using conn As New SQLiteConnection(connectionString2)
                conn.Open()
                Dim sqlCount As String = "SELECT COUNT(*) FROM CongVanDen"
                Using cmd As New SQLiteCommand(sqlCount, conn)
                    totalRows = Convert.ToInt32(cmd.ExecuteScalar())
                End Using
            End Using
            totalPages = Math.Ceiling(totalRows / pageSize)
            If totalPages = 0 Then totalPages = 1
        Catch ex As Exception
            totalRows = 0
            totalPages = 1
        End Try
    End Sub

    ' --- Hàm load dữ liệu chính ---
    Public Sub LoadData(Optional page As Integer = 1)
        Try
            currentPage = Math.Max(1, Math.Min(page, totalPages))
            Dim offset As Integer = (currentPage - 1) * pageSize

            Using conn As New SQLiteConnection(connectionString2)
                conn.Open()

                ' Chọn danh sách cột rõ ràng, loại bỏ KyNhan
                Dim sql As String =
                $"SELECT ID, NgayDen, SoDen, SoVaKyHieuVanBan, NgayThangVanBan, NoiGuiVanBan, TheLoaiVanBan, TrichYeuNoiDung, YKienChiDaoCuaLanhDao, DonViNhanHoacNguoiNhan, NgayNhan, GhiChu FROM CongVanDen ORDER BY ID ASC LIMIT {pageSize} OFFSET {offset}"
                Dim da As New SQLiteDataAdapter(sql, conn)
                Dim dt As New DataTable()
                da.Fill(dt)

                ' --- GIAI MA (gọi hàm GiaiMa có sẵn trong project) ---
                Try
                    Dim colsToDecode = New String() {
                    "NgayDen", "SoDen", "SoVaKyHieuVanBan", "NgayThangVanBan",
                    "NoiGuiVanBan", "TheLoaiVanBan", "TrichYeuNoiDung",
                    "YKienChiDaoCuaLanhDao", "DonViNhanHoacNguoiNhan",
                    "NgayNhan", "GhiChu"
                }

                    For Each row As DataRow In dt.Rows
                        For Each colName In colsToDecode
                            If dt.Columns.Contains(colName) Then
                                Try
                                    Dim v = row(colName)
                                    If v IsNot Nothing AndAlso v IsNot DBNull.Value Then
                                        Dim s = v.ToString()
                                        If s <> "" Then
                                            row(colName) = GiaiMa(s)
                                        End If
                                    End If
                                Catch
                                    ' bỏ qua lỗi 1 ô để không làm hỏng toàn bộ bảng
                                End Try
                            End If
                        Next
                    Next
                Catch exDecode As Exception
                    CapNhatTrangThai("⚠️ Lỗi khi giải mã dữ liệu: " & exDecode.Message, True)
                End Try

                KryptonDataGridView1.SuspendLayout()
                KryptonDataGridView1.DataSource = Nothing

                ' --- Xóa các cột nút cũ nếu tồn tại ---
                For i As Integer = KryptonDataGridView1.Columns.Count - 1 To 0 Step -1
                    If {"Sua", "Xoa"}.Contains(KryptonDataGridView1.Columns(i).Name, StringComparer.OrdinalIgnoreCase) Then
                        KryptonDataGridView1.Columns.RemoveAt(i)
                    End If
                Next

                ' --- Gán data ---
                KryptonDataGridView1.DataSource = dt

                ' --- Ẩn cột ID ---
                If KryptonDataGridView1.Columns.Contains("ID") Then
                    KryptonDataGridView1.Columns("ID").Visible = False
                End If

                ' --- Thêm 2 nút Sửa và Xóa (giữ width cố định) ---
                Dim buttonCols = New Dictionary(Of String, String) From {
                {"Sua", "Sửa"}, {"Xoa", "Xóa"}
            }
                For Each kvp In buttonCols
                    If Not KryptonDataGridView1.Columns.Contains(kvp.Key) Then
                        Dim btn = New DataGridViewButtonColumn With {
                        .Name = kvp.Key,
                        .HeaderText = kvp.Value,
                        .Text = kvp.Value,
                        .UseColumnTextForButtonValue = True,
                        .Width = 60
                    }
                        KryptonDataGridView1.Columns.Add(btn)
                    End If
                Next

                ' --- Cấu hình chung và chia cột theo tỉ lệ phần trăm ---
                With KryptonDataGridView1
                    .RowHeadersVisible = False
                    .Dock = DockStyle.Fill
                    .ReadOnly = True
                    .AllowUserToAddRows = False
                    .AllowUserToDeleteRows = False
                    .AllowUserToResizeColumns = True
                    .AllowUserToResizeRows = False
                    .SelectionMode = DataGridViewSelectionMode.FullRowSelect
                    .MultiSelect = False
                    .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                    ' --- Thiết lập tỷ lệ phần trăm tổng chiều rộng (FillWeight) ---
                    Dim percentMap As New Dictionary(Of String, Single) From {
        {"NgayDen", 8},                ' 8%
        {"SoDen", 6},                  ' 6%
        {"SoVaKyHieuVanBan", 10},      ' 10%
        {"NgayThangVanBan", 7},        ' 7%
        {"NoiGuiVanBan", 10},          ' 10%
        {"TheLoaiVanBan", 7},          ' 7%
        {"TrichYeuNoiDung", 27},       ' 20% - cột dài nhất
        {"YKienChiDaoCuaLanhDao", 5}, ' 12%
        {"DonViNhanHoacNguoiNhan", 10},' 10%
        {"NgayNhan", 5},               ' 5%
        {"GhiChu", 5}}

                    ' --- Áp dụng tỷ lệ ---
                    For Each col As DataGridViewColumn In .Columns
                        If {"Sua", "Xoa"}.Contains(col.Name, StringComparer.OrdinalIgnoreCase) Then
                            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                            col.Width = 60
                            col.FillWeight = 3 ' rất nhỏ, không ảnh hưởng tổng thể
                        ElseIf col.Visible Then
                            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                            If percentMap.ContainsKey(col.Name) Then
                                col.FillWeight = percentMap(col.Name)
                            Else
                                col.FillWeight = 8 ' mặc định 8% nếu chưa có
                            End If
                        End If
                    Next
                End With
                ' --- Đặt header thân thiện ---
                Dim headerMap = New Dictionary(Of String, String) From {
                {"NgayDen", "Ngày đến"},
                {"SoDen", "Số đến"},
                {"SoVaKyHieuVanBan", "Số và ký hiệu"},
                {"NgayThangVanBan", "Ngày VB"},
                {"NoiGuiVanBan", "Nơi gửi"},
                {"TheLoaiVanBan", "Thể loại"},
                {"TrichYeuNoiDung", "Trích yếu"},
                {"YKienChiDaoCuaLanhDao", "Ý kiến chỉ đạo"},
                {"DonViNhanHoacNguoiNhan", "Đơn vị/Người nhận"},
                {"NgayNhan", "Ngày nhận"},
                {"GhiChu", "Ghi chú"},
                {"Sua", "Sửa"},
                {"Xoa", "Xóa"}
            }
                For Each col As DataGridViewColumn In KryptonDataGridView1.Columns
                    If headerMap.ContainsKey(col.Name) Then col.HeaderText = headerMap(col.Name)
                Next

                ' --- Cập nhật label ---
                lblCount.Text = $"📄 Trang {currentPage}/{totalPages} | Tổng: {totalRows} công văn"

                KryptonDataGridView1.ResumeLayout()
            End Using

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi LoadData: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- Nút Xóa ---
    Private Sub KryptonDataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles KryptonDataGridView1.CellContentClick
        If e.RowIndex < 0 Then Exit Sub

        ' Lấy ID của bản ghi
        Dim id As Integer = Convert.ToInt32(KryptonDataGridView1.Rows(e.RowIndex).Cells("ID").Value)

        Select Case KryptonDataGridView1.Columns(e.ColumnIndex).Name
            Case "Xoa"
                If MessageBox.Show("Bạn có chắc muốn xóa công văn này không?",
                               "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    Using conn As New SQLiteConnection(connectionString2)
                        conn.Open()
                        Dim sql As String = "DELETE FROM CongVanDen WHERE ID=@ID"
                        Using cmd As New SQLiteCommand(sql, conn)
                            cmd.Parameters.AddWithValue("@ID", id)
                            cmd.ExecuteNonQuery()
                        End Using
                    End Using
                    DemTongSoDong()
                    LoadData(currentPage)
                End If

            Case "Sua"
                ' Mở Form19 (sửa) với ID truyền vào
                Using f As New Form19(id)
                    If f.ShowDialog() = DialogResult.OK Then
                        ' Làm mới DataGridView sau khi sửa
                        LoadData(currentPage)
                    End If
                End Using
        End Select
    End Sub


    Private Sub CapNhatTrangThai(thongBao As String, Optional isError As Boolean = False)
        If isError Then
            lblStatus.Text = "❌ " & thongBao
            lblStatus.ForeColor = System.Drawing.Color.Red
        Else
            lblStatus.Text = thongBao
            lblStatus.ForeColor = System.Drawing.Color.Green
        End If
    End Sub


    ' --- Phương thức tách riêng để đóng/clean các PDF đã mở ---
    Private Sub CloseOpenedPdfs()
        ' 1) Đóng những Process mà ta đã lưu (nếu Process.Start trả về Process)
        Try
            If openedPdfProcesses IsNot Nothing AndAlso openedPdfProcesses.Count > 0 Then
                Dim procs = openedPdfProcesses.ToArray() ' snapshot an toàn
                For Each p In procs
                    Try
                        If p Is Nothing Then Continue For

                        If p.HasExited Then
                            Try : p.Dispose() : Catch : End Try
                            Continue For
                        End If

                        ' Thử đóng cửa sổ chính trước
                        Try
                            If p.CloseMainWindow() Then
                                If Not p.WaitForExit(2000) Then
                                    Try
                                        p.Kill()
                                        p.WaitForExit(1000)
                                    Catch
                                        ' ignore
                                    End Try
                                End If
                            Else
                                Try
                                    p.Kill()
                                    p.WaitForExit(1000)
                                Catch
                                    ' ignore
                                End Try
                            End If
                        Catch
                            ' fallback cố kill
                            Try
                                If Not p.HasExited Then p.Kill()
                            Catch
                            End Try
                        End Try
                    Catch
                        ' ignore per-process errors
                    Finally
                        Try : p.Dispose() : Catch : End Try
                    End Try
                Next
                openedPdfProcesses.Clear()
            End If
        Catch
            ' ignore whole-step errors
        End Try

        ' 2) Fallback heuristic: tìm các tiến trình có MainWindowTitle chứa tên file (duyệt processes 1 lần)
        Try
            Dim fileKeys As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            If openedPdfPaths IsNot Nothing Then
                For Each fp In openedPdfPaths
                    Try
                        If String.IsNullOrWhiteSpace(fp) Then Continue For
                        Dim fk = Path.GetFileNameWithoutExtension(fp)
                        If Not String.IsNullOrWhiteSpace(fk) Then fileKeys.Add(fk)
                    Catch
                    End Try
                Next
            End If

            If fileKeys.Count > 0 Then
                Dim currentPid As Integer = Process.GetCurrentProcess().Id
                Dim allProcs = Process.GetProcesses() ' snapshot
                For Each pr In allProcs
                    Try
                        If pr.Id = currentPid Then Continue For

                        Dim title As String = String.Empty
                        Try
                            title = pr.MainWindowTitle
                        Catch
                            title = String.Empty
                        End Try
                        If String.IsNullOrWhiteSpace(title) Then Continue For

                        Dim matchFound As Boolean = False
                        For Each fk In fileKeys
                            If title.IndexOf(fk, StringComparison.OrdinalIgnoreCase) >= 0 Then
                                matchFound = True
                                Exit For
                            End If
                        Next

                        If matchFound Then
                            Try
                                If Not pr.HasExited Then
                                    If pr.CloseMainWindow() Then
                                        If Not pr.WaitForExit(1000) Then
                                            Try
                                                pr.Kill()
                                                pr.WaitForExit(500)
                                            Catch
                                            End Try
                                        End If
                                    Else
                                        Try
                                            pr.Kill()
                                            pr.WaitForExit(500)
                                        Catch
                                        End Try
                                    End If
                                End If
                            Catch
                                Try
                                    If Not pr.HasExited Then pr.Kill()
                                Catch
                                End Try
                            End Try
                        End If
                    Catch
                        ' ignore enumerating-process errors
                    Finally
                        ' dispose optional
                        Try : pr.Dispose() : Catch : End Try
                    End Try
                Next
            End If
        Catch
            ' ignore fallback errors
        End Try

        ' 3) Clear danh sách đường dẫn
        Try
            If openedPdfPaths IsNot Nothing Then openedPdfPaths.Clear()
        Catch
        End Try
    End Sub

    ' --- Handler FormClosing đặt tên rõ ràng cho Form25 ---
    Private Sub Form25_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        ' Gọi method đã tách riêng
        CloseOpenedPdfs()
    End Sub

    ' --- Helper: lấy ID ---
    Private Function GetRowId(row As DataGridViewRow) As Integer
        Dim id As Integer = -1
        If row.DataGridView.Columns.Contains("ID") Then
            Integer.TryParse(Convert.ToString(row.Cells("ID").Value), id)
        End If
        Return id
    End Function

    ' --- Helper: lấy cell string ---
    Private Function GetCellString(row As DataGridViewRow, colName As String) As String
        If row.DataGridView.Columns.Contains(colName) Then
            Dim val = row.Cells(colName).Value
            If val IsNot Nothing AndAlso Not IsDBNull(val) Then Return val.ToString().Trim()
        End If
        Return String.Empty
    End Function

    ' --- Helper: tìm file PDF ---
    Private Function FindPdfFile(folder As String, fileName As String, id As Integer) As String
        Dim fullPath = Path.Combine(folder, fileName)
        If File.Exists(fullPath) Then Return fullPath

        ' Tìm theo tên file case-insensitive
        Dim files() = Directory.GetFiles(folder, "*.pdf", SearchOption.TopDirectoryOnly)
        Dim found = files.FirstOrDefault(Function(f) String.Equals(Path.GetFileName(f), fileName, StringComparison.OrdinalIgnoreCase))
        If found IsNot Nothing Then Return found

        ' Tìm theo ID nếu cần
        If id > 0 Then
            found = files.FirstOrDefault(Function(f) Path.GetFileNameWithoutExtension(f).Contains(id.ToString()))
            If found IsNot Nothing Then Return found
        End If

        Return String.Empty
    End Function

    Private Sub KryptonDataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles KryptonDataGridView1.CellDoubleClick
        If e.RowIndex < 0 Then Return

        Try
            Dim row As DataGridViewRow = KryptonDataGridView1.Rows(e.RowIndex)

            ' Lấy các giá trị (lấy đúng 1 lần mỗi cột)
            Dim values = New Dictionary(Of String, String) From {
            {"Số đến", GetCellString(row, "SoDen")},
            {"Số & ký hiệu", GetCellString(row, "SoVaKyHieuVanBan")},
            {"Ngày đến", GetCellString(row, "NgayDen")},
            {"Ngày văn bản", GetCellString(row, "NgayThangVanBan")},
            {"Nơi gửi", GetCellString(row, "NoiGuiVanBan")},
            {"Thể loại", GetCellString(row, "TheLoaiVanBan")},
            {"Trích yếu", GetCellString(row, "TrichYeuNoiDung")},
            {"Đơn vị/Nhận", GetCellString(row, "DonViNhanHoacNguoiNhan")},
            {"Ý kiến chỉ đạo", GetCellString(row, "YKienChiDaoCuaLanhDao")},
            {"Ngày nhận", GetCellString(row, "NgayNhan")},
            {"Ghi chú", GetCellString(row, "GhiChu")}
        }

            Dim sb As New System.Text.StringBuilder()

            ' Helper: thêm dòng nếu giá trị không rỗng
            Dim addIfNotEmpty = Sub(label As String, val As String)
                                    If Not String.IsNullOrWhiteSpace(val) Then
                                        sb.AppendLine($"{label}: {val}")
                                    End If
                                End Sub

            ' Thêm các dòng ưu tiên (Số đến, Số&ký hiệu, Ngày)
            addIfNotEmpty("Số đến", values("Số đến"))
            addIfNotEmpty("Số & ký hiệu", values("Số & ký hiệu"))
            addIfNotEmpty("Ngày đến", values("Ngày đến"))
            addIfNotEmpty("Ngày văn bản", values("Ngày văn bản"))
            addIfNotEmpty("Nơi gửi", values("Nơi gửi"))
            addIfNotEmpty("Thể loại", values("Thể loại"))

            ' Trích yếu — đặt thành đoạn riêng, luôn hiển thị (hoặc ghi chú nếu trống)
            sb.AppendLine()
            sb.AppendLine("Trích yếu:")
            sb.AppendLine(If(String.IsNullOrWhiteSpace(values("Trích yếu")), "(không có)", values("Trích yếu")))

            ' Các thông tin bổ sung
            sb.AppendLine()
            addIfNotEmpty("Đơn vị/Nhận", values("Đơn vị/Nhận"))
            addIfNotEmpty("Ý kiến chỉ đạo", values("Ý kiến chỉ đạo"))
            addIfNotEmpty("Ngày nhận", values("Ngày nhận"))
            addIfNotEmpty("Ghi chú", values("Ghi chú"))

            ' Tiêu đề: ưu tiên Số & ký hiệu, fallback ID
            Dim title = values("Số & ký hiệu")
            If String.IsNullOrWhiteSpace(title) Then title = $"ID {GetRowId(row)}"

            MessageBox.Show(sb.ToString().Trim(), $"📄 {title}", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            ' Một chỗ bắt lỗi chung — gọn, rõ ràng
            Try
                CapNhatTrangThai("❌ Lỗi hiển thị thông tin: " & ex.Message, True)
            Catch
                MessageBox.Show("❌ Lỗi hiển thị thông tin: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Try
    End Sub

    Private Sub KryptonButton1_SuaThongTin_Click(sender As Object, e As EventArgs)
        Dim f24 As Form19 = Nothing

        ' --- Kiểm tra xem Form24 đã mở chưa ---
        For Each frm As Form In Application.OpenForms
            If TypeOf frm Is Form19 Then
                f24 = DirectCast(frm, Form19)
                Exit For
            End If
        Next

        If f24 Is Nothing Then
            ' Chưa mở thì mở mới
            f24 = New Form19
            f24.Show()
        Else
            ' Đã mở thì đưa lên trước
            f24.BringToFront()
            f24.Activate()
        End If
    End Sub

    Private Sub XuLySauKhiLuu(idMoi As Integer, fileName As String)
        ' Làm mới DataGridView
        LoadData(totalPages) ' show luôn trang cuối chứa bản ghi mới
        ' Thông báo
        CapNhatTrangThai($"Đã thêm mới văn bản ID {idMoi}")
        GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Thêm văn bản quy định công tác thẩm tra, xác minh lý lịch", "Thành công!")
    End Sub
    ' --- Đóng tạm kết nối CSDL3 để copy an toàn ---
    Public Sub DongKetNoiCSDL3()
        Try
            ' Nếu bạn đang dùng SQLiteConnection mở sẵn, đóng nó
            ' Ở đây chúng ta chỉ reset connection pool cho an toàn
            SQLiteConnection.ClearAllPools()
            CapNhatTrangThai("Đã đóng tạm kết nối CSDL3 để sao lưu.")
        Catch ex As Exception
            CapNhatTrangThai("❌ Lỗi đóng kết nối CSDL3: " & ex.Message, True)
        End Try
    End Sub

    ' --- Mở lại kết nối CSDL3 sau khi copy xong ---
    Public Sub MoLaiKetNoiCSDL2()
        Try
            ' Chỉ cần đảm bảo pool đã sẵn sàng để mở lại
            SQLiteConnection.ClearAllPools()
            CapNhatTrangThai("Đã mở lại kết nối CSDL2 sau sao lưu.")
            ' Reload data nếu cần
            LoadData(currentPage)
        Catch ex As Exception
            CapNhatTrangThai("❌ Lỗi mở lại kết nối CSDL3: " & ex.Message, True)
        End Try
    End Sub
    Private Sub ThemVanBan_ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ThemVanBan_ToolStripMenuItem.Click
        ' Gọi chức năng thêm văn bản
        ToolStripButton1_ThemVanBan_Click(Nothing, EventArgs.Empty)
    End Sub
    Private Sub TroLaiTrangTruoc_ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TroLaiTrangTruoc_ToolStripMenuItem.Click
        ToolStripButton2_BtnPrev.PerformClick()
    End Sub
    Private Sub TrangTiepTheo_ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TrangTiepTheo_ToolStripMenuItem.Click
        ToolStripButton3_BtnNext.PerformClick()
    End Sub
    Public Property MainForm As Form2

    Private Sub ToolStripButton1_ThemVanBan_Click(sender As Object, e As EventArgs) Handles ToolStripButton1_ThemVanBan.Click
        Using f26 As New Form20()
            ' Nếu muốn bắt sự kiện khi lưu xong
            AddHandler f26.DaLuuThanhCong, AddressOf XuLySauKhiLuu
            f26.ShowDialog(Me)
        End Using
    End Sub

    Private Sub ToolStripButton3_BtnNext_Click(sender As Object, e As EventArgs) Handles ToolStripButton3_BtnNext.Click
        If currentPage < totalPages Then
            currentPage += 1
            LoadData(currentPage)
        Else
            Module_AmThanh.PhatAmThanh()
        End If
    End Sub

    Private Sub ToolStripButton2_BtnPrev_Click(sender As Object, e As EventArgs) Handles ToolStripButton2_BtnPrev.Click
        If currentPage > 1 Then
            currentPage -= 1
            LoadData(currentPage)
        Else
            Module_AmThanh.PhatAmThanh()
        End If
    End Sub

    ''vectordatabase - cái này ứng dụng tìm kiếm gần giống
    ' --- Hàm tính độ giống nhau giữa 2 chuỗi (Levenshtein Distance) ---
    Private Function DoTuongDong(s1 As String, s2 As String) As Double
        If String.IsNullOrWhiteSpace(s1) OrElse String.IsNullOrWhiteSpace(s2) Then Return 0

        s1 = s1.ToLower().Trim()
        s2 = s2.ToLower().Trim()

        Dim n = s1.Length
        Dim m = s2.Length
        Dim dp(n, m) As Integer

        For i = 0 To n
            dp(i, 0) = i
        Next
        For j = 0 To m
            dp(0, j) = j
        Next

        For i = 1 To n
            For j = 1 To m
                Dim cost = If(s1(i - 1) = s2(j - 1), 0, 1)
                dp(i, j) = Math.Min(Math.Min(dp(i - 1, j) + 1, dp(i, j - 1) + 1), dp(i - 1, j - 1) + cost)
            Next
        Next

        Dim distance = dp(n, m)
        ' Độ tương đồng từ 0 → 1 (1 = giống hoàn toàn)
        Return 1.0 - (distance / Math.Max(n, m))
    End Function
    ' 🔍 Nút tìm kiếm chính
    Private Sub ToolStripButton1_TimKiemVanBan_Click(sender As Object, e As EventArgs) Handles ToolStripButton1_TimKiemVanBan.Click
        Dim keyword As String = ToolStripTextBox1_TimKiem.Text.Trim()
        If String.IsNullOrWhiteSpace(keyword) Then
            CapNhatTrangThai("⚠️ Vui lòng nhập từ khóa tìm kiếm.", True)
            Return
        End If

        Try
            Using conn As New SQLiteConnection(connectionString2)
                conn.Open()

                ' 1) Lấy dữ liệu từ bảng CongVanDen
                Dim sql As String = "SELECT * FROM CongVanDen"
                Dim da As New SQLiteDataAdapter(sql, conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                da.Dispose()

                If dt.Rows.Count = 0 Then
                    CapNhatTrangThai("❌ Bảng dữ liệu rỗng.", True)
                    KryptonDataGridView1.DataSource = Nothing
                    lblCount.Text = "Tổng: 0"
                    Return
                End If

                ' Các cột cần giải mã để tìm & hiển thị (chỉ gọi GiaiMa trên các cột này)
                Dim colsToDecode() As String = {
                "TrichYeuNoiDung", "SoVaKyHieuVanBan",
                "NgayThangVanBan", "NoiGuiVanBan",
                "DonViNhanHoacNguoiNhan", "GhiChu"
            }

                Dim lowerKey = keyword.ToLowerInvariant()

                ' Chuẩn bị DataTable kết quả (cấu trúc giống dt)
                Dim dtKetQua As DataTable = dt.Clone()

                ' --- 4) Tìm chính xác (contains) trên TrichYeuNoiDung (sau khi giải mã từng ô) ---
                For Each r As DataRow In dt.Rows
                    Dim decodedVeViec As String = ""
                    Try
                        If dt.Columns.Contains("TrichYeuNoiDung") AndAlso r("TrichYeuNoiDung") IsNot DBNull.Value Then
                            decodedVeViec = GiaiMa(Convert.ToString(r("TrichYeuNoiDung")))
                        End If
                    Catch
                        decodedVeViec = Convert.ToString(r("TrichYeuNoiDung"))
                    End Try

                    If Not String.IsNullOrWhiteSpace(decodedVeViec) AndAlso decodedVeViec.ToLowerInvariant().Contains(lowerKey) Then
                        ' Tạo row mới và gán (với các cột đã giải mã cho hiển thị)
                        Dim newR As DataRow = dtKetQua.NewRow()
                        For Each c As DataColumn In dt.Columns
                            Dim colName = c.ColumnName
                            Dim rawVal = If(r(colName) Is DBNull.Value, Nothing, r(colName))
                            If rawVal Is Nothing Then
                                newR(colName) = DBNull.Value
                            Else
                                ' Nếu cột nằm trong danh sách cần giải mã thì gán giá trị đã giải mã
                                If colsToDecode.Contains(colName) Then
                                    Try
                                        newR(colName) = GiaiMa(Convert.ToString(rawVal))
                                    Catch
                                        newR(colName) = rawVal ' fallback nguyên gốc
                                    End Try
                                Else
                                    newR(colName) = rawVal
                                End If
                            End If
                        Next
                        dtKetQua.Rows.Add(newR)
                    End If
                Next

                ' Nếu có kết quả chính xác thì hiển thị và thoát
                If dtKetQua.Rows.Count > 0 Then
                    KryptonDataGridView1.DataSource = dtKetQua
                    lblCount.Text = $"Kết quả chứa từ khóa '{keyword}' ({dtKetQua.Rows.Count} bản ghi)"
                    CapNhatTrangThai($"Tìm thấy {dtKetQua.Rows.Count} kết quả chứa '{keyword}'.")
                    Return
                End If

                ' --- 5) Nếu không có kết quả chứa, thực hiện fuzzy (tìm gần giống)
                ' Tính score trên TrichYeuNoiDung + SoVaKyHieuVanBan
                Dim fuzzyList As New List(Of (Row As DataRow, Score As Double))()

                For Each r As DataRow In dt.Rows
                    Dim veViecText As String = ""
                    Dim soHieuText As String = ""

                    Try
                        If dt.Columns.Contains("TrichYeuNoiDung") AndAlso r("TrichYeuNoiDung") IsNot DBNull.Value Then
                            veViecText = GiaiMa(Convert.ToString(r("TrichYeuNoiDung")))
                        End If
                    Catch
                        veViecText = Convert.ToString(r("TrichYeuNoiDung"))
                    End Try

                    Try
                        If dt.Columns.Contains("SoVaKyHieuVanBan") AndAlso r("SoVaKyHieuVanBan") IsNot DBNull.Value Then
                            soHieuText = GiaiMa(Convert.ToString(r("SoVaKyHieuVanBan")))
                        End If
                    Catch
                        soHieuText = Convert.ToString(r("SoVaKyHieuVanBan"))
                    End Try

                    Dim combined = (veViecText & " " & soHieuText).Trim()
                    Dim score As Double = 0
                    If Not String.IsNullOrWhiteSpace(combined) Then
                        score = DoTuongDong(keyword, combined)
                    End If

                    If score >= 0.4 Then
                        fuzzyList.Add((r, score))
                    End If
                Next

                If fuzzyList.Count = 0 Then
                    CapNhatTrangThai("❌ Không tìm thấy kết quả gần đúng nào.", True)
                    KryptonDataGridView1.DataSource = Nothing
                    lblCount.Text = "Tổng: 0"
                    Return
                End If

                ' Sắp xếp giảm dần theo score và thêm vào dtKetQua (kèm giải mã)
                For Each pair In fuzzyList.OrderByDescending(Function(x) x.Score)
                    Dim r As DataRow = pair.Row
                    Dim newR As DataRow = dtKetQua.NewRow()
                    For Each c As DataColumn In dt.Columns
                        Dim colName = c.ColumnName
                        Dim rawVal = If(r(colName) Is DBNull.Value, Nothing, r(colName))
                        If rawVal Is Nothing Then
                            newR(colName) = DBNull.Value
                        Else
                            If colsToDecode.Contains(colName) Then
                                Try
                                    newR(colName) = GiaiMa(Convert.ToString(rawVal))
                                Catch
                                    newR(colName) = rawVal
                                End Try
                            Else
                                newR(colName) = rawVal
                            End If
                        End If
                    Next
                    dtKetQua.Rows.Add(newR)
                Next

                ' Hiển thị kết quả fuzzy
                KryptonDataGridView1.DataSource = dtKetQua
                lblCount.Text = $"🔎 Kết quả tìm kiếm gần đúng '{keyword}' ({dtKetQua.Rows.Count} bản ghi)"
                CapNhatTrangThai($"Tìm thấy {dtKetQua.Rows.Count} kết quả gần đúng cho '{keyword}'.")
                GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Tìm kiếm công văn đến", "Thành công!")
            End Using
        Catch ex As Exception
            CapNhatTrangThai("❌ Lỗi tìm kiếm: " & ex.Message, True)
        End Try
    End Sub

    ' --- Gắn sự kiện nhấn Enter trong ô tìm kiếm ---
    Private Sub ToolStripTextBox1_TimKiem_KeyDown(sender As Object, e As KeyEventArgs) Handles ToolStripTextBox1_TimKiem.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True ' Ngăn tiếng beep
            ToolStripButton1_TimKiemVanBan.PerformClick() ' Giả lập bấm nút tìm kiếm
        End If
    End Sub
    Private Sub ToolStripButton1_XoaTimKiem_Click(sender As Object, e As EventArgs) Handles ToolStripButton1_XoaTimKiem.Click
        Try
            ToolStripTextBox1_TimKiem.Text = String.Empty
            ' Dọn DataGridView
            KryptonDataGridView1.DataSource = Nothing
            KryptonDataGridView1.Rows.Clear()

            ' Load lại dữ liệu một cách an toàn (không gọi các thao tác copy file)
            lblCount.Text = "📋 Đã làm mới toàn bộ dữ liệu."
            lblCount.ForeColor = System.Drawing.Color.FromArgb(0, 100, 0)
            DemTongSoDong()
            LoadData()
            GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Xóa tìm kiếm công văn đến", "Thành công!")
        Catch ex As Exception
            MessageBox.Show($"❌ Lỗi khi làm mới dữ liệu: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub ToolStripMenuItem1_XuatDuLieu_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1_XuatDuLieu.Click
        Try
            Using sfd As New SaveFileDialog()
                sfd.Title = "Chọn nơi lưu tệp Excel"
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx"
                sfd.FileName = "CongVanDen_" & DateTime.Now.ToString("yyyyMMdd_HHmm") & ".xlsx"

                If sfd.ShowDialog() <> DialogResult.OK Then Exit Sub
                Dim filePath As String = sfd.FileName

                ' --- Tải dữ liệu từ SQLite ---
                Dim dt As New DataTable()
                Using conn As New SQLiteConnection(connectionString2)
                    conn.Open()
                    Using cmd As New SQLiteCommand("SELECT * FROM CongVanDen ORDER BY ID ASC", conn)
                        Dim da As New SQLiteDataAdapter(cmd)
                        da.Fill(dt)
                    End Using
                End Using

                If dt.Rows.Count = 0 Then
                    MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                End If

                ' --- Giải mã dữ liệu chuỗi ---
                For Each row As DataRow In dt.Rows
                    For Each col As DataColumn In dt.Columns
                        If col.DataType Is GetType(String) Then
                            Dim val = If(row(col) Is DBNull.Value, "", row(col).ToString())
                            If val <> "" Then row(col) = GiaiMa(val)
                        End If
                    Next
                Next

                Using wb As New XLWorkbook()
                    Dim ws = wb.Worksheets.Add("CongVanDen_TK25")

                    ' --- Danh sách cột theo đúng thứ tự trong CSDL ---
                    Dim columnsToExport As String() = {
                    "ID",
                    "NgayDen",
                    "SoDen",
                    "SoVaKyHieuVanBan",
                    "NgayThangVanBan",
                    "NoiGuiVanBan",
                    "TheLoaiVanBan",
                    "TrichYeuNoiDung",
                    "YKienChiDaoCuaLanhDao",
                    "DonViNhanHoacNguoiNhan",
                    "NgayNhan",
                    "KyNhan",
                    "GhiChu"
                }

                    ' --- Đặt tên hiển thị ---
                    Dim columnMap As New Dictionary(Of String, String) From {
                    {"ID", "ID"},
                    {"NgayDen", "Ngày tháng đến"},
                    {"SoDen", "Số đến"},
                    {"SoVaKyHieuVanBan", "Số, ký hiệu văn bản"},
                    {"NgayThangVanBan", "Ngày tháng văn bản"},
                    {"NoiGuiVanBan", "Nơi gửi văn bản"},
                    {"TheLoaiVanBan", "Tên loại và nội dung trích yếu"},
                    {"TrichYeuNoiDung", ""},
                    {"YKienChiDaoCuaLanhDao", "Ý kiến chỉ đạo của lãnh đạo"},
                    {"DonViNhanHoacNguoiNhan", "Đơn vị nhận hoặc người nhận"},
                    {"NgayNhan", "Ngày nhận"},
                    {"KyNhan", "Ký nhận"},
                    {"GhiChu", "Ghi chú"}
                }

                    ' --- Ghi tiêu đề ---
                    Dim colIndex As Integer = 1
                    For Each colName In columnsToExport
                        If colName <> "TrichYeuNoiDung" Then
                            ws.Cell(1, colIndex).Value = columnMap(colName)
                            colIndex += 1
                        End If
                    Next

                    ' --- Tạo mảng dữ liệu 2 chiều ---
                    Dim dataList As New List(Of List(Of Object))()
                    For Each row As DataRow In dt.Rows
                        Dim rowList As New List(Of Object)
                        For Each colName In columnsToExport
                            Select Case colName
                                Case "TheLoaiVanBan"
                                    Dim theLoai = If(row("TheLoaiVanBan") Is DBNull.Value, "", row("TheLoaiVanBan").ToString())
                                    Dim trichYeu = If(row("TrichYeuNoiDung") Is DBNull.Value, "", row("TrichYeuNoiDung").ToString())
                                    Dim noiDungGhep = theLoai.Trim() &
                                    If(theLoai <> "" AndAlso trichYeu <> "", " - ", "") &
                                    trichYeu.Trim()
                                    rowList.Add(noiDungGhep)
                                Case "TrichYeuNoiDung"
                                    Continue For
                                Case Else
                                    rowList.Add(If(row(colName) Is DBNull.Value, "", row(colName)))
                            End Select
                        Next
                        dataList.Add(rowList)
                    Next

                    ' --- Ghi dữ liệu ra Excel ---
                    ws.Cell(2, 1).InsertData(dataList)

                    ' --- Định dạng ---
                    Dim lastRow = dt.Rows.Count + 1
                    Dim lastCol = columnsToExport.Length - 1 ' bỏ TrichYeuNoiDung
                    Dim dataRange = ws.Range(1, 1, lastRow, lastCol)

                    ' Viền ngoài & trong (nét liền ngoài, chấm chấm bên trong)
                    With dataRange.Style.Border
                        .OutsideBorder = XLBorderStyleValues.Thin
                        .InsideBorder = XLBorderStyleValues.Dotted
                    End With

                    ws.Row(1).Style.Font.Bold = True
                    ws.Row(1).Style.Fill.BackgroundColor = XLColor.LightBlue
                    ws.Row(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                    ws.Columns().AdjustToContents()
                    ws.SheetView.FreezeRows(1)
                    ' --- Lưu và hỏi mở ---
                    wb.SaveAs(filePath)
                    If MessageBox.Show("Xuất Excel thành công! Bạn có muốn mở tệp vừa tạo?", "Hoàn tất",
                                   MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                        Process.Start(New ProcessStartInfo() With {
                        .FileName = filePath,
                        .UseShellExecute = True
                    })
                    End If
                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi xuất Excel: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TroVeTrangChu_ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TroVeTrangChu_ToolStripMenuItem.Click
        ' Lấy instance Form3 đang mở
        Dim frm As Form3 = TryCast(Application.OpenForms("Form3"), Form3)
        If frm IsNot Nothing Then
            frm.KryptonButton1_TrangDauTien.PerformClick()
        End If
    End Sub

End Class
