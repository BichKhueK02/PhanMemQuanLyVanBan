Imports System.Data.SQLite
Imports System.IO
Imports System.Runtime.InteropServices
Imports ClosedXML.Excel
Imports DocumentFormat.OpenXml.Office2010.Excel

Public Class Form21
    <DllImport("kernel32.dll", SetLastError:=True, CharSet:=CharSet.Unicode)>
    Private Shared Function MoveFileEx(lpExistingFileName As String, lpNewFileName As String, dwFlags As UInteger) As Boolean
    End Function
    Private Const MOVEFILE_DELAY_UNTIL_REBOOT As UInteger = &H4

    ' Sử dụng cùng connection string như Form4
    Private ReadOnly connectionString3 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL3 & ";Version=3;"
    Private selectedID As Integer = -1
    Private selectedPdfPath As String = String.Empty

    ' Phân trang
    Private currentPage As Integer = 1
    Private pageSize As Integer = 50 ' số bản ghi mỗi trang
    Private totalRows As Integer = 0
    Private totalPages As Integer = 0

    ' Quản lý PDF mở (đóng khi thoát)
    Private openedPdfProcesses As New List(Of Process)
    Private openedPdfPaths As New List(Of String)

    Private Sub Form21_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.MinimumSize = New Size(800, 600)
        lblUser.Text = "👤 Người dùng: " & My.Settings.TenTaiKhoanDangNhap & "                                "
        lblStatus.Text = "🔔 Trạng thái:  Đang kết nối với cơ sở dữ liệu 3"
        ' Tính tổng và load trang 1
        DemTongSoDong()
        LoadData(1)
        KichHoatESC(Me)
        KryptonDataGridView1.ContextMenuStrip = ContextMenuStrip1
    End Sub

    ' --- Đếm tổng số dòng để phân trang --- 
    Private Sub DemTongSoDong()
        Try
            Using conn As New SQLiteConnection(connectionString3)
                conn.Open()
                Dim sqlCount As String = "SELECT COUNT(*) FROM CongVanDi"
                Using cmd As New SQLiteCommand(sqlCount, conn)
                    totalRows = Convert.ToInt32(cmd.ExecuteScalar())
                End Using
            End Using
            totalPages = Math.Ceiling(totalRows / pageSize)
            If totalPages = 0 Then totalPages = 1
        Catch ex As Exception
            totalRows = 0
            totalPages = 1
            CapNhatTrangThai("⚠️ Lỗi khi đếm tổng dòng: " & ex.Message, True)
        End Try
    End Sub

    ' --- Hàm load dữ liệu chính form21 Công văn đi
    Public Sub LoadData(Optional page As Integer = 1)
        Try
            currentPage = Math.Max(1, Math.Min(page, totalPages))
            Dim offset As Integer = (currentPage - 1) * pageSize

            Using conn As New SQLiteConnection(connectionString3)
                conn.Open()

                ' Lấy dữ liệu từ bảng CongVanDi
                Dim sql As String = "
                SELECT ID, SoVaKyHieuVanBan, NgayThangVanBan, TheLoaiVanBan_TrichYeuNoiDung,
                       NguoiKy, NoiNhanVanBan,
                       DonViChuTriSoanThao, SoBanDongDau, NgayChuyen,
                       GhiChu
                FROM CongVanDi
                ORDER BY ID ASC
                LIMIT @Limit OFFSET @Offset"
                Dim cmd As New SQLiteCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Limit", pageSize)
                cmd.Parameters.AddWithValue("@Offset", offset)

                Dim da As New SQLiteDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)

                ' --- Giải mã dữ liệu ---
                Dim colsToDecode = {
                "SoVaKyHieuVanBan", "NgayThangVanBan", "TheLoaiVanBan_TrichYeuNoiDung",
                "NguoiKy", "NoiNhanVanBan", "DonViChuTriSoanThao",
                "SoBanDongDau", "NgayChuyen", "GhiChu"
            }

                For Each row As DataRow In dt.Rows
                    For Each colName In colsToDecode
                        Try
                            If dt.Columns.Contains(colName) Then
                                Dim val = row(colName)
                                If val IsNot DBNull.Value AndAlso val IsNot Nothing AndAlso val.ToString() <> "" Then
                                    row(colName) = GiaiMa(val.ToString())
                                End If
                            End If
                        Catch
                            ' Bỏ qua lỗi từng ô
                        End Try
                    Next
                Next

                ' Ngừng cập nhật giao diện để tăng tốc
                KryptonDataGridView1.SuspendLayout()
                KryptonDataGridView1.DataSource = Nothing

                ' Xóa cột nút cũ (nếu tồn tại)
                For i As Integer = KryptonDataGridView1.Columns.Count - 1 To 0 Step -1
                    If {"Sua", "Xoa"}.Contains(KryptonDataGridView1.Columns(i).Name, StringComparer.OrdinalIgnoreCase) Then
                        KryptonDataGridView1.Columns.RemoveAt(i)
                    End If
                Next

                ' Gán dữ liệu
                KryptonDataGridView1.DataSource = dt

                ' Ẩn cột ID
                If KryptonDataGridView1.Columns.Contains("ID") Then
                    KryptonDataGridView1.Columns("ID").Visible = False
                End If

                ' Thêm 2 nút Sửa / Xóa
                Dim nutMap As New Dictionary(Of String, String) From {
                {"Sua", "Sửa"}, {"Xoa", "Xóa"}
            }
                For Each kvp In nutMap
                    If Not KryptonDataGridView1.Columns.Contains(kvp.Key) Then
                        Dim btn As New DataGridViewButtonColumn With {
                        .Name = kvp.Key,
                        .HeaderText = kvp.Value,
                        .Text = kvp.Value,
                        .UseColumnTextForButtonValue = True,
                        .Width = 60
                    }
                        KryptonDataGridView1.Columns.Add(btn)
                    End If
                Next

                ' Cấu hình DataGridView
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

                    ' Thiết lập tỉ lệ chiều rộng cột
                    Dim percentMap As New Dictionary(Of String, Single) From {
    {"SoVaKyHieuVanBan", 15},              ' Số & ký hiệu VB
    {"NgayThangVanBan", 8},                ' Ngày VB
    {"TheLoaiVanBan_TrichYeuNoiDung", 35}, ' Thể loại - Trích yếu
    {"NguoiKy", 10},                        ' Người ký
    {"NoiNhanVanBan", 10},                  ' Nơi nhận
    {"DonViChuTriSoanThao", 10},            ' Đơn vị chủ trì/soạn thảo
    {"SoBanDongDau", 5},                    ' Số bản đóng dấu
    {"NgayChuyen", 5},                       ' Ngày chuyển
    {"GhiChu", 7}                            ' Ghi chú
}

                    For Each col As DataGridViewColumn In .Columns
                        If {"Sua", "Xoa"}.Contains(col.Name, StringComparer.OrdinalIgnoreCase) Then
                            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                            col.Width = 60
                            col.FillWeight = 3
                        ElseIf col.Visible Then
                            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                            If percentMap.ContainsKey(col.Name) Then
                                col.FillWeight = percentMap(col.Name)
                            Else
                                col.FillWeight = 8
                            End If
                        End If
                    Next
                End With

                ' Tiêu đề thân thiện
                Dim headerMap As New Dictionary(Of String, String) From {
                {"SoVaKyHieuVanBan", "Số, ký hiệu VB"},
                {"NgayThangVanBan", "Ngày, tháng VB"},
                {"TheLoaiVanBan_TrichYeuNoiDung", "Tên loại và nội dung trích yếu"},
                {"NguoiKy", "Người ký"},
                {"NoiNhanVanBan", "Nơi nhận VB"},
                {"DonViChuTriSoanThao", "Đơn vị soạn thảo"},
                {"SoBanDongDau", "Số bản đóng dấu"},
                {"NgayChuyen", "Ngày chuyển"},
                {"GhiChu", "Ghi chú"},
                {"Sua", "Sửa"},
                {"Xoa", "Xóa"}}
                For Each col As DataGridViewColumn In KryptonDataGridView1.Columns
                    If headerMap.ContainsKey(col.Name) Then
                        col.HeaderText = headerMap(col.Name)
                    End If
                Next
                ' Cập nhật label trạng thái
                lblCount.Text = $"📄 Trang {currentPage}/{totalPages} | Tổng: {totalRows} công văn đi"
                KryptonDataGridView1.ResumeLayout()
            End Using

        Catch ex As Exception
            MessageBox.Show($"❌ Lỗi khi LoadData (Form21): {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    ' --- Xử lý Click nút Sửa / Xóa trên DataGridView ---
    Private Sub KryptonDataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles KryptonDataGridView1.CellContentClick
        If e.RowIndex < 0 Then Exit Sub

        ' Lấy ID bản ghi (nếu có)
        Dim id As Integer = -1
        Try
            id = Convert.ToInt32(KryptonDataGridView1.Rows(e.RowIndex).Cells("ID").Value)
        Catch
            ' nếu không có ID thì bỏ qua
            Return
        End Try

        Select Case KryptonDataGridView1.Columns(e.ColumnIndex).Name
            Case "Xoa"
                If MessageBox.Show("Bạn có chắc muốn xóa công văn này không?",
                                   "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    Using conn As New SQLiteConnection(connectionString3)
                        conn.Open()
                        Dim sql As String = "DELETE FROM CongVanDi WHERE ID=@ID"
                        Using cmd As New SQLiteCommand(sql, conn)
                            cmd.Parameters.AddWithValue("@ID", id)
                            cmd.ExecuteNonQuery()
                        End Using
                    End Using
                    DemTongSoDong()
                    LoadData(currentPage)
                End If

            Case "Sua"
                Using f As New Form17(id) ' Truyền ID vào constructor
                    f.ShowDialog(Me)
                    ' Sau khi sửa xong → reload dữ liệu
                    LoadData(currentPage)
                End Using
        End Select
    End Sub

    ' --- Cập nhật trạng thái gọn ---
    Private Sub CapNhatTrangThai(thongBao As String, Optional isError As Boolean = False)
        If isError Then
            lblStatus.Text = "❌ " & thongBao
            lblStatus.ForeColor = System.Drawing.Color.Red
        Else
            lblStatus.Text = thongBao
            lblStatus.ForeColor = System.Drawing.Color.Green
        End If
    End Sub

    ' --- Quản lý đóng các PDF đã mở ---
    Private Sub CloseOpenedPdfs()
        Try
            If openedPdfProcesses IsNot Nothing AndAlso openedPdfProcesses.Count > 0 Then
                Dim procs = openedPdfProcesses.ToArray()
                For Each p In procs
                    Try
                        If p Is Nothing Then Continue For
                        If p.HasExited Then
                            Try : p.Dispose() : Catch : End Try
                            Continue For
                        End If

                        Try
                            If p.CloseMainWindow() Then
                                If Not p.WaitForExit(2000) Then
                                    Try
                                        p.Kill()
                                        p.WaitForExit(1000)
                                    Catch
                                    End Try
                                End If
                            Else
                                Try
                                    p.Kill()
                                    p.WaitForExit(1000)
                                Catch
                                End Try
                            End If
                        Catch
                            Try
                                If Not p.HasExited Then p.Kill()
                            Catch
                            End Try
                        End Try
                    Catch
                    Finally
                        Try : p.Dispose() : Catch : End Try
                    End Try
                Next
                openedPdfProcesses.Clear()
            End If
        Catch
        End Try

        ' Fallback: tìm theo title window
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
                Dim allProcs = Process.GetProcesses()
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
                    Finally
                        Try : pr.Dispose() : Catch : End Try
                    End Try
                Next
            End If
        Catch
        End Try

        Try
            If openedPdfPaths IsNot Nothing Then openedPdfPaths.Clear()
        Catch
        End Try
    End Sub

    Private Sub Form21_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        CloseOpenedPdfs()
    End Sub

    ' --- Helper: lấy ID từ dòng --- 
    Private Function GetRowId(row As DataGridViewRow) As Integer
        Dim id As Integer = -1
        If row.DataGridView.Columns.Contains("ID") Then
            Integer.TryParse(Convert.ToString(row.Cells("ID").Value), id)
        End If
        Return id
    End Function

    ' --- Helper: lấy giá trị cell --- 
    Private Function GetCellString(row As DataGridViewRow, colName As String) As String
        If row.DataGridView.Columns.Contains(colName) Then
            Dim val = row.Cells(colName).Value
            If val IsNot Nothing AndAlso Not IsDBNull(val) Then Return val.ToString().Trim()
        End If
        Return String.Empty
    End Function

    ' --- Tìm file PDF trong folder --- 
    Private Function FindPdfFile(folder As String, fileName As String, id As Integer) As String
        Try
            Dim fullPath = Path.Combine(folder, fileName)
            If File.Exists(fullPath) Then Return fullPath

            Dim files() = Directory.GetFiles(folder, "*.pdf", SearchOption.TopDirectoryOnly)
            Dim found = files.FirstOrDefault(Function(f) String.Equals(Path.GetFileName(f), fileName, StringComparison.OrdinalIgnoreCase))
            If found IsNot Nothing Then Return found

            If id > 0 Then
                found = files.FirstOrDefault(Function(f) Path.GetFileNameWithoutExtension(f).Contains(id.ToString()))
                If found IsNot Nothing Then Return found
            End If
        Catch
        End Try
        Return String.Empty
    End Function

    ' --- Double click hiển thị chi tiết (giống Form4 nhưng với cột của CongVanDi) ---
    Private Sub KryptonDataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles KryptonDataGridView1.CellDoubleClick
        If e.RowIndex < 0 Then Return

        Try
            Dim row As DataGridViewRow = KryptonDataGridView1.Rows(e.RowIndex)

            Dim values = New Dictionary(Of String, String) From {
                {"Số & ký hiệu", GetCellString(row, "SoVaKyHieuVanBan")},
                {"Ngày văn bản", GetCellString(row, "NgayThangVanBan")},
                {"Thể loại", GetCellString(row, "TheLoaiVanBan")},
                {"Trích yếu", GetCellString(row, "TrichYeuNoiDung")},
                {"Người ký", GetCellString(row, "NguoiKy")},
                {"Nơi nhận", GetCellString(row, "NoiNhanVanBan")},
                {"Đơn vị chủ trì/soạn thảo", GetCellString(row, "DonViChuTriSoanThao")},
                {"Số bản đóng dấu", GetCellString(row, "SoBanDongDau")},
                {"Ngày chuyển", GetCellString(row, "NgayChuyen")},
                {"Ghi chú", GetCellString(row, "GhiChu")}
            }

            Dim sb As New System.Text.StringBuilder()
            Dim addIfNotEmpty = Sub(label As String, val As String)
                                    If Not String.IsNullOrWhiteSpace(val) Then
                                        sb.AppendLine($"{label}: {val}")
                                    End If
                                End Sub
            addIfNotEmpty("Số & ký hiệu", values("Số & ký hiệu"))
            addIfNotEmpty("Ngày văn bản", values("Ngày văn bản"))
            addIfNotEmpty("Thể loại", values("Thể loại"))
            sb.AppendLine()
            sb.AppendLine("Trích yếu:")
            sb.AppendLine(If(String.IsNullOrWhiteSpace(values("Trích yếu")), "(không có)", values("Trích yếu")))
            sb.AppendLine()
            addIfNotEmpty("Người ký", values("Người ký"))
            addIfNotEmpty("Nơi nhận", values("Nơi nhận"))
            addIfNotEmpty("Đơn vị chủ trì/soạn thảo", values("Đơn vị chủ trì/soạn thảo"))
            addIfNotEmpty("Số bản đóng dấu", values("Số bản đóng dấu"))
            addIfNotEmpty("Ngày chuyển", values("Ngày chuyển"))
            addIfNotEmpty("Ghi chú", values("Ghi chú"))

            Dim title = values("Số & ký hiệu")
            If String.IsNullOrWhiteSpace(title) Then title = $"ID {GetRowId(row)}"

            MessageBox.Show(sb.ToString().Trim(), $"📄 {title}", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            Try
                CapNhatTrangThai("❌ Lỗi hiển thị thông tin: " & ex.Message, True)
            Catch
                MessageBox.Show("❌ Lỗi hiển thị thông tin: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Try
    End Sub

    ' --- Hàm tính độ tương đồng (Levenshtein) giữ nguyên ---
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
        Return 1.0 - (distance / Math.Max(n, m))
    End Function

    ' --- Nút tìm kiếm (Tương tự Form4 nhưng search trên CongVanDi) ---
    Private Sub ToolStripButton1_TimKiemVanBan_Click(sender As Object, e As EventArgs) Handles ToolStripButton1_TimKiemVanBan.Click
        Dim keyword As String = ToolStripTextBox1_TimKiem.Text.Trim()
        If String.IsNullOrWhiteSpace(keyword) Then
            CapNhatTrangThai("⚠️ Vui lòng nhập từ khóa tìm kiếm.", True)
            Return
        End If

        Try
            Using conn As New SQLiteConnection(connectionString3)
                conn.Open()

                ' Lấy toàn bộ bảng CongVanDi để tìm (vì có giải mã + fuzzy)
                Dim sql As String = "SELECT * FROM CongVanDi"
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

                ' Các cột cần giải mã để tìm & hiển thị
                Dim colsToDecode() As String = {
                    "TrichYeuNoiDung", "SoVaKyHieuVanBan",
                    "NgayThangVanBan", "NoiNhanVanBan",
                    "DonViChuTriSoanThao", "GhiChu"
                }

                Dim lowerKey = keyword.ToLowerInvariant()
                Dim dtKetQua As DataTable = dt.Clone()

                ' 1) Tìm contains trên TrichYeuNoiDung sau giải mã
                For Each r As DataRow In dt.Rows
                    Dim decodedTrich As String = ""
                    Try
                        If dt.Columns.Contains("TrichYeuNoiDung") AndAlso r("TrichYeuNoiDung") IsNot DBNull.Value Then
                            decodedTrich = GiaiMa(Convert.ToString(r("TrichYeuNoiDung")))
                        End If
                    Catch
                        decodedTrich = Convert.ToString(r("TrichYeuNoiDung"))
                    End Try

                    If Not String.IsNullOrWhiteSpace(decodedTrich) AndAlso decodedTrich.ToLowerInvariant().Contains(lowerKey) Then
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
                    End If
                Next

                ' Nếu có kết quả contains thì hiển thị
                If dtKetQua.Rows.Count > 0 Then
                    KryptonDataGridView1.DataSource = dtKetQua
                    lblCount.Text = $"Kết quả chứa từ khóa '{keyword}' ({dtKetQua.Rows.Count} bản ghi)"
                    CapNhatTrangThai($"Tìm thấy {dtKetQua.Rows.Count} kết quả chứa '{keyword}'.")
                    Return
                End If

                ' 2) Nếu không có contains, thực hiện fuzzy (TrichYeu + SoVaKyHieu)
                Dim fuzzyList As New List(Of (Row As DataRow, Score As Double))()
                For Each r As DataRow In dt.Rows
                    Dim trichText As String = ""
                    Dim soHieuText As String = ""

                    Try
                        If dt.Columns.Contains("TrichYeuNoiDung") AndAlso r("TrichYeuNoiDung") IsNot DBNull.Value Then
                            trichText = GiaiMa(Convert.ToString(r("TrichYeuNoiDung")))
                        End If
                    Catch
                        trichText = Convert.ToString(r("TrichYeuNoiDung"))
                    End Try

                    Try
                        If dt.Columns.Contains("SoVaKyHieuVanBan") AndAlso r("SoVaKyHieuVanBan") IsNot DBNull.Value Then
                            soHieuText = GiaiMa(Convert.ToString(r("SoVaKyHieuVanBan")))
                        End If
                    Catch
                        soHieuText = Convert.ToString(r("SoVaKyHieuVanBan"))
                    End Try

                    Dim combined = (trichText & " " & soHieuText).Trim()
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

                KryptonDataGridView1.DataSource = dtKetQua
                lblCount.Text = $"🔎 Kết quả tìm kiếm gần đúng '{keyword}' ({dtKetQua.Rows.Count} bản ghi)"
                CapNhatTrangThai($"Tìm thấy {dtKetQua.Rows.Count} kết quả gần đúng cho '{keyword}'.")
                GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Tìm kiếm công văn đi", "Thành công!")
            End Using
        Catch ex As Exception
            CapNhatTrangThai("❌ Lỗi tìm kiếm: " & ex.Message, True)
        End Try
    End Sub

    ' Gắn sự kiện Enter cho ô tìm kiếm
    Private Sub ToolStripTextBox1_TimKiem_KeyDown(sender As Object, e As KeyEventArgs) Handles ToolStripTextBox1_TimKiem.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            ToolStripButton1_TimKiemVanBan.PerformClick()
        End If
    End Sub

    ' Nút xóa tìm kiếm / làm mới
    Private Sub ToolStripButton1_XoaTimKiem_Click(sender As Object, e As EventArgs) Handles ToolStripButton1_XoaTimKiem.Click
        Try
            ToolStripTextBox1_TimKiem.Text = String.Empty
            KryptonDataGridView1.DataSource = Nothing
            KryptonDataGridView1.Rows.Clear()

            lblCount.Text = "📋 Đã làm mới toàn bộ dữ liệu."
            lblCount.ForeColor = System.Drawing.Color.FromArgb(0, 100, 0)
            DemTongSoDong()
            LoadData()
            GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Xóa tìm kiếm công văn đi", "Thành công!")
        Catch ex As Exception
            MessageBox.Show($"❌ Lỗi khi làm mới dữ liệu: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Nút phân trang Next
    Private Sub ToolStripButton3_BtnNext_Click(sender As Object, e As EventArgs) Handles ToolStripButton3_BtnNext.Click
        If currentPage < totalPages Then
            currentPage += 1
            LoadData(currentPage)
        Else
            Module_AmThanh.PhatAmThanh()
        End If
    End Sub

    ' Nút phân trang Prev
    Private Sub ToolStripButton2_BtnPrev_Click(sender As Object, e As EventArgs) Handles ToolStripButton2_BtnPrev.Click
        If currentPage > 1 Then
            currentPage -= 1
            LoadData(currentPage)
        Else
            Module_AmThanh.PhatAmThanh()
        End If
    End Sub

    Private Sub ToolStripButton1_ThemVanBan_Click(sender As Object, e As EventArgs) Handles ToolStripButton1_ThemVanBan.Click
        ' 🔎 Kiểm tra xem Form22 đã mở chưa
        Dim f = Application.OpenForms.OfType(Of Form22).FirstOrDefault()

        If f Is Nothing OrElse f.IsDisposed Then
            ' ❌ Chưa có hoặc đã đóng → tạo mới
            f = New Form22 With {
            .ShowInTaskbar = False,                 ' không hiện icon dưới taskbar
            .StartPosition = FormStartPosition.CenterParent
        }

            ' 🧩 Gắn sự kiện sau khi lưu
            AddHandler f.DaLuuThanhCong, AddressOf XuLySauKhiLuu

            ' 🔗 Đặt form cha là form hiện tại
            f.Owner = Me

            ' 🚀 Hiển thị (non-modal)
            f.Show()
        Else
            ' ✅ Nếu đã có → đưa lên trước
            f.ShowInTaskbar = False
            If f.Owner Is Nothing Then f.Owner = Me
            If f.WindowState = FormWindowState.Minimized Then
                f.WindowState = FormWindowState.Normal
            End If
            f.BringToFront()
            f.Activate()
        End If
    End Sub

    Private Sub XuLySauKhiLuu(idMoi As Integer, fileName As String)
        ' Load trang cuối để thấy bản ghi mới
        DemTongSoDong()
        LoadData(totalPages)
        CapNhatTrangThai($"Đã thêm mới văn bản ID {idMoi}")
        GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Thêm công văn đi", "Thành công!")
    End Sub

    Private Sub KryptonDataGridView1_MouseDown(sender As Object, e As MouseEventArgs) Handles KryptonDataGridView1.MouseDown
        If e.Button = MouseButtons.Right Then
            Dim hit As DataGridView.HitTestInfo = KryptonDataGridView1.HitTest(e.X, e.Y)
            If hit.Type = DataGridViewHitTestType.Cell Then
                KryptonDataGridView1.ClearSelection()
                KryptonDataGridView1.Rows(hit.RowIndex).Selected = True
                KryptonDataGridView1.CurrentCell = KryptonDataGridView1.Rows(hit.RowIndex).Cells(hit.ColumnIndex)
            End If
        End If
    End Sub

    Private Sub ToolStripMenuItem_XuatCongVanDi_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem_XuatCongVanDi.Click
        Try
            Using sfd As New SaveFileDialog()
                sfd.Title = "Chọn nơi lưu tệp Excel"
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx"
                sfd.FileName = "CongVanDi_" & DateTime.Now.ToString("yyyyMMdd_HHmm") & ".xlsx"

                If sfd.ShowDialog() <> DialogResult.OK Then Exit Sub
                Dim filePath As String = sfd.FileName

                ' --- Tải dữ liệu từ SQLite ---
                Dim dt As New DataTable()
                Using conn As New SQLiteConnection(connectionString3)
                    conn.Open()
                    Using cmd As New SQLiteCommand("SELECT * FROM CongVanDi ORDER BY ID ASC", conn)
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
                    Dim ws = wb.Worksheets.Add("CongVanDi_TK25")

                    ' --- Danh sách cột theo đúng thứ tự trong CSDL ---
                    Dim columnsToExport As String() = {
                        "ID",
                        "SoVaKyHieuVanBan",
                        "NgayThangVanBan",
                        "TheLoaiVanBan_TrichYeuNoiDung",
                        "NguoiKy",
                        "NoiNhanVanBan",
                        "DonViChuTriSoanThao",
                        "SoBanDongDau",
                        "NgayChuyen",
                        "KyNhan",
                        "GhiChu"
                    }

                    ' --- Đặt tên tiêu đề hiển thị ---
                    Dim columnMap As New Dictionary(Of String, String) From {
                        {"ID", "ID"},
                        {"SoVaKyHieuVanBan", "Số, ký hiệu văn bản"},
                        {"NgayThangVanBan", "Ngày, tháng văn bản"},
                        {"TheLoaiVanBan_TrichYeuNoiDung", "Tên loại và nội dung trích yếu"},
                        {"NguoiKy", "Người ký"},
                        {"NoiNhanVanBan", "Nơi nhận văn bản"},
                        {"DonViChuTriSoanThao", "Đơn vị chủ trì soạn thảo"},
                        {"SoBanDongDau", "Số bản đóng dấu"},
                        {"NgayChuyen", "Ngày chuyển"},
                        {"KyNhan", "Ký nhận"},
                        {"GhiChu", "Ghi chú"}
                    }

                    ' --- Ghi tiêu đề ---
                    Dim colIndex As Integer = 1
                    For Each colName In columnsToExport
                        ws.Cell(1, colIndex).Value = columnMap(colName)
                        colIndex += 1
                    Next

                    ' --- Tạo mảng dữ liệu 2 chiều ---
                    Dim dataList As New List(Of List(Of Object))()
                    For Each row As DataRow In dt.Rows
                        Dim rowList As New List(Of Object)
                        For Each colName In columnsToExport
                            rowList.Add(If(row(colName) Is DBNull.Value, "", row(colName)))
                        Next
                        dataList.Add(rowList)
                    Next

                    ' --- Ghi dữ liệu ra Excel ---
                    ws.Cell(2, 1).InsertData(dataList)

                    ' --- Định dạng ---
                    Dim lastRow = dt.Rows.Count + 1
                    Dim lastCol = columnsToExport.Length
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

    Private Sub ThemVanBan_ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ThemVanBan_ToolStripMenuItem.Click
        ToolStripButton1_ThemVanBan.PerformClick()
    End Sub

    Private Sub TroLaiTrangTruoc_ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TroLaiTrangTruoc_ToolStripMenuItem.Click
        ToolStripButton2_BtnPrev.PerformClick()
    End Sub

    Private Sub TrangTiepTheo_ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TrangTiepTheo_ToolStripMenuItem.Click
        ToolStripButton3_BtnNext.PerformClick()
    End Sub

    Private Sub TroVeTrangChu_ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TroVeTrangChu_ToolStripMenuItem.Click
        ' Lấy instance Form3 đang mở
        Dim frm As Form3 = TryCast(Application.OpenForms("Form3"), Form3)
        If frm IsNot Nothing Then
            frm.KryptonButton1_TrangDauTien.PerformClick()
        End If
    End Sub
End Class
