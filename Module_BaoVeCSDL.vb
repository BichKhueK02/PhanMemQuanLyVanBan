Imports System.Data.SQLite
Imports System.Globalization
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Security.Cryptography
Imports System.Text
Imports System.Threading
Imports System.Windows.Forms
Imports ClosedXML.Excel
Imports Microsoft.Office.Interop
Imports OpenXmlPowerTools
Imports System.Threading.Tasks
Module Module_BaoVeCSDL
    Private ReadOnly connectionString As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL1 & ";Version=3;"
    Private ReadOnly connectionString4 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL4 & ";Version=3;"
    ' ✅ Cấu trúc chuẩn bảng HoSoCanBo
    Public ReadOnly CotChuan_HoSoCanBo As String() = {
        "ID", "QuanHeGiaDinh", "KinhGui", "DePhucVuCongTac", "HoVaTenCaNhan", "GioiTinh", "SinhNgay",
        "QueQuanTinh", "QueQuanXa", "SoCCCD", "NgayCapCCCD", "NoiCapCCCD", "QuocTich", "DanToc", "TonGiao", "NgheNghiep",
        "NoiDKTTTinh", "NoiDKTTXa", "ChoOHienNayTinh", "ChoOHienNayXa", "ChoOHienNayAp",
        "HoTenCha", "NamSinhCha", "HoTenMe", "NamSinhMe", "HoTenVC", "NamSinhVC",
        "GuiKetQuaVeDongChi", "DonVi", "DienThoai", "GhiChu"
    }
    ' ⚠️ Gọi khi phần mềm khởi động
    Public Async Sub KiemTraBaoVeCSDL()
        Try
            ' 🔍 Kiểm tra cấu trúc bảng HoSoCanBo
            If Not KiemTraCauTrucHoSo(Module_DuongDanGPS.DuongDanCSDL1) Then
                MessageBox.Show("⚠️ Cấu trúc bảng HoSoCanBo trong CSDL bị thay đổi. Sẽ phục hồi lại từ bản gốc!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                If File.Exists(Module_DuongDanGPS.DuongDanCSDL1) Then File.Delete(Module_DuongDanGPS.DuongDanCSDL1)
                KiemTraVaKhoiTaoCSDL1()
            End If
            ' Đợi UI ổn định
            Await Task.Delay(300)
        Catch ex As Exception
            ' Nếu có lỗi nghiêm trọng thì thoát hàm ngay, không thông báo
            Return
        End Try
    End Sub
    Private Sub XuLyPhucHoi()
        MessageBox.Show("⚠️ Hệ thống phát hiện cơ sở dữ liệu đã bị thay đổi hoặc chưa được xác thực. " & vbCrLf &
                    "Vì lý do an toàn, dữ liệu hiện tại trong bảng HoSoCanBo sẽ bị xóa và hệ thống sẽ khởi tạo lại mã xác thực.",
                    "Cảnh báo bảo mật", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        XoaBangHoSoCanBo(Module_DuongDanGPS.DuongDanCSDL1)
    End Sub

    ' ❌ Xóa toàn bộ bảng HoSoCanBo
    Public Sub XoaBangHoSoCanBo(duongDan As String)
        Try
            Using ketNoi As New SQLiteConnection($"Data Source={duongDan};Version=3;")
                ketNoi.Open()
                Dim lenh As New SQLiteCommand("DELETE FROM HoSoCanBo", ketNoi)
                lenh.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            Debug.WriteLine("❌ Lỗi khi xóa bảng HoSoCanBo: " & ex.Message)
        End Try
    End Sub
    ' 🔍 Kiểm tra cấu trúc bảng HoSoCanBo
    Public Function KiemTraCauTrucHoSo(duongDan As String) As Boolean
        Try
            Dim cotTrongDB As New List(Of String)
            Using ketNoi As New SQLiteConnection($"Data Source={duongDan};Version=3;")
                ketNoi.Open()
                Dim lenh As New SQLiteCommand("PRAGMA table_info(HoSoCanBo)", ketNoi)
                Using doc = lenh.ExecuteReader()
                    While doc.Read()
                        cotTrongDB.Add(doc("name").ToString().Trim())
                    End While
                End Using
            End Using
            Dim cotChuan_Sach = CotChuan_HoSoCanBo.Select(Function(c) c.Trim()).ToList()
            ' Optional: Debug output
            Debug.WriteLine("Cột trong DB:")
            For Each c In cotTrongDB
                Debug.WriteLine($"'{c}'")
            Next
            Debug.WriteLine("Cột chuẩn:")
            For Each c In cotChuan_Sach
                Debug.WriteLine($"'{c}'")
            Next
            Return cotTrongDB.SequenceEqual(cotChuan_Sach)
        Catch ex As Exception
            Debug.WriteLine("Lỗi kiểm tra cấu trúc: " & ex.Message)
            Return False
        End Try
    End Function

    ' 📦 Hàm phục hồi file CSDL gốc
    Public Sub KiemTraVaKhoiTaoCSDL1()
        Try
            Dim fileGoc As String = Path.Combine(Application.StartupPath, "cs1")
            If File.Exists(fileGoc) Then
                File.Copy(fileGoc, Module_DuongDanGPS.DuongDanCSDL1, overwrite:=True)
            Else
                MessageBox.Show("❌ Không tìm thấy file gốc cs1 để phục hồi!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi phục hồi CSDL1: " & ex.Message)
        End Try
    End Sub

    Private matKhauCoDinh As String = "MatKhauManh123!" ' 🔐 Mật khẩu mặc định
    Public Function SaoLuuDuLieuAnToanNguoidung(idsDaChon As List(Of Integer)) As Boolean
        Try
            ' --- Kiểm tra danh sách chọn ---
            If idsDaChon Is Nothing OrElse idsDaChon.Count = 0 Then
                MessageBox.Show("❗ Không có dữ liệu nào được chọn để xuất.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return False
            End If
            ' --- Hộp thoại chọn nơi lưu ---
            Dim sfd As New SaveFileDialog With {
            .Title = "Chọn nơi lưu file sao lưu",
            .Filter = "Tệp cơ sở dữ liệu bảo mật (*.database)|*.database",
            .FileName = "Export_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".database"
        }
            If sfd.ShowDialog() <> DialogResult.OK Then Return False

            Dim duongDanFileExcel As String = Path.Combine(Path.GetTempPath(), "Export_" & Guid.NewGuid().ToString() & ".xlsx")
            Dim duongDanFileBaoMat As String = sfd.FileName

            ' --- Lấy dữ liệu từ SQLite ---
            Dim dt As New DataTable()
            Using conn As New SQLiteConnection(connectionString)
                conn.Open()

                ' 1. Tạo bảng tạm chứa ID
                Using cmd As New SQLiteCommand("CREATE TEMP TABLE TempIDs (ID INTEGER);", conn)
                    cmd.ExecuteNonQuery()
                End Using

                ' 2. Insert ID vào bảng tạm (theo transaction để nhanh hơn nhiều)
                Using tran = conn.BeginTransaction()
                    Using cmd As New SQLiteCommand("INSERT INTO TempIDs (ID) VALUES (@id);", conn, tran)
                        Dim p = cmd.Parameters.Add("@id", DbType.Int32)
                        For Each id In idsDaChon
                            p.Value = id
                            cmd.ExecuteNonQuery()
                        Next
                    End Using
                    tran.Commit()
                End Using

                ' 3. Lấy dữ liệu bằng JOIN
                Using cmd As New SQLiteCommand("
                SELECT h.* 
                FROM HoSoCanBo h 
                JOIN TempIDs t ON h.ID = t.ID;
            ", conn)
                    Using da As New SQLiteDataAdapter(cmd)
                        da.Fill(dt)
                    End Using
                End Using
            End Using

            ' --- Kiểm tra dữ liệu ---
            If dt.Rows.Count = 0 Then
                MessageBox.Show("❌ Không có dữ liệu trong cơ sở dữ liệu.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If

            ' --- Xuất Excel bằng ClosedXML ---
            Using wb As New XLWorkbook()
                ' Tạo tên sheet an toàn
                Dim safeSheetName As String = "PhanMemTaoMauB5B35LTK"
                safeSheetName = New String(safeSheetName.Where(Function(c) Char.IsLetterOrDigit(c) OrElse " _-".Contains(c)).ToArray())
                If safeSheetName.Length > 31 Then safeSheetName = safeSheetName.Substring(0, 31)

                Dim ws = wb.Worksheets.Add(safeSheetName)

                ' Ghi tiêu đề cột
                For c = 0 To dt.Columns.Count - 1
                    ws.Cell(1, c + 1).Value = dt.Columns(c).ColumnName
                Next

                ' Các cột cần giữ nguyên định dạng text
                Dim textCols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
                "SinhNgay", "SoCCCD", "NgayCapCCCD",
                "NamSinhCha", "NamSinhMe", "NamSinhVC", "DienThoai"
            }

                ' Sử dụng InsertData để nhanh hơn thay vì ghi từng cell
                Dim data = dt.AsEnumerable().Select(
                Function(r) dt.Columns.Cast(Of DataColumn)().Select(
                    Function(c)
                        Dim val = r(c)
                        If val Is Nothing OrElse Convert.IsDBNull(val) Then
                            Return ""
                        ElseIf textCols.Contains(c.ColumnName) Then
                            Return "'" & val.ToString()
                        Else
                            Return val.ToString()
                        End If
                    End Function).ToArray()
            )

                ws.Cell(2, 1).InsertData(data)
                ws.Columns().AdjustToContents()
                wb.SaveAs(duongDanFileExcel)
            End Using

            ' --- Mã hóa file Excel thành file bảo mật ---
            EncryptFile(duongDanFileExcel, duongDanFileBaoMat, matKhauCoDinh)

            ' --- Xóa file Excel gốc ---
            If File.Exists(duongDanFileExcel) Then File.Delete(duongDanFileExcel)

            Return True

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi sao lưu dữ liệu: " & ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    ' ===== Hàm mã hóa AES =====
    Public Sub EncryptFile(inputPath As String, outputPath As String, password As String)
        Dim key As Byte()
        Using derive As New Rfc2898DeriveBytes(password, Encoding.UTF8.GetBytes("DOI_SALT_TRUOC_KHI_DUNG"), 100000, HashAlgorithmName.SHA256)
            key = derive.GetBytes(32)
        End Using
        Dim iv As Byte() = New Byte(15) {}
        Using aes As Aes = Aes.Create()
            aes.Key = key
            aes.IV = iv
            Using fsInput As New FileStream(inputPath, FileMode.Open, FileAccess.Read)
                Using fsEncrypted As New FileStream(outputPath, FileMode.Create, FileAccess.Write)
                    Using cs As New CryptoStream(fsEncrypted, aes.CreateEncryptor(), CryptoStreamMode.Write)
                        fsInput.CopyTo(cs)
                    End Using
                End Using
            End Using
        End Using
    End Sub

    ' ===== Hàm giải mã AES =====
    Public Sub DecryptFile(inputPath As String, outputPath As String, password As String)
        Dim key As Byte()
        Using derive As New Rfc2898DeriveBytes(password, Encoding.UTF8.GetBytes("DOI_SALT_TRUOC_KHI_DUNG"), 100000, HashAlgorithmName.SHA256)
            key = derive.GetBytes(32)
        End Using
        Dim iv As Byte() = New Byte(15) {}
        Using aes As Aes = Aes.Create()
            aes.Key = key
            aes.IV = iv
            Using fsInput As New FileStream(inputPath, FileMode.Open, FileAccess.Read)
                Using fsDecrypted As New FileStream(outputPath, FileMode.Create, FileAccess.Write)
                    Using cs As New CryptoStream(fsInput, aes.CreateDecryptor(), CryptoStreamMode.Read)
                        cs.CopyTo(fsDecrypted)
                    End Using
                End Using
            End Using
        End Using
    End Sub

    ' Hàm giải mã file và đọc dữ liệu Excel vào danh sách
    Public Function DocFileExcelBaoMat(ByRef danhSach As List(Of Object()), ByRef xoaDuLieuTruoc As Boolean) As Boolean
        danhSach = New List(Of Object())()
        xoaDuLieuTruoc = False

        ' Hộp thoại chọn file
        Dim ofd As New OpenFileDialog With {
            .Title = "Chọn tệp sao lưu bảo mật",
            .Filter = "Tệp sao lưu (*.database)|*.database",
            .InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
        }
        If ofd.ShowDialog() <> DialogResult.OK Then Return False

        Dim fileBaoMat As String = ofd.FileName
        Dim fileExcelTam As String = Path.Combine(Path.GetTempPath(), "Restore_" & Guid.NewGuid().ToString() & ".xlsx")

        Try
            ' Giải mã file .database thành file Excel tạm
            DecryptFile(fileBaoMat, fileExcelTam, matKhauCoDinh)

            ' ===== Kiểm tra dữ liệu cũ =====
            Using conn As New SQLiteConnection(connectionString)
                conn.Open()
                Using cmd As New SQLiteCommand("SELECT EXISTS(SELECT 1 FROM HoSoCanBo LIMIT 1)", conn)
                    If Convert.ToBoolean(cmd.ExecuteScalar()) Then
                        Dim ketQuaHoi = MessageBox.Show(
                            "❓ Bạn có muốn xóa dữ liệu cũ trong bảng trước khi khôi phục không?" & vbCrLf &
                            "Chọn [OK] để xóa sạch và nạp lại." & vbCrLf &
                            "Chọn [Hủy] để giữ dữ liệu cũ và nạp thêm.",
                            "Xác nhận khôi phục dữ liệu",
                            MessageBoxButtons.OKCancel,
                            MessageBoxIcon.Question)
                        xoaDuLieuTruoc = (ketQuaHoi = DialogResult.OK)
                    End If
                End Using
            End Using

            ' ===== Danh sách cột =====
            Dim dsCotPhaiCoAT = {
                "ID", "QuanHeGiaDinh", "KinhGui", "DePhucVuCongTac", "HoVaTenCaNhan", "GioiTinh", "SinhNgay",
                "QueQuanTinh", "QueQuanXa", "SoCCCD", "NgayCapCCCD", "NoiCapCCCD", "QuocTich", "DanToc",
                "TonGiao", "NgheNghiep", "NoiDKTTTinh", "NoiDKTTXa", "ChoOHienNayTinh", "ChoOHienNayXa",
                "ChoOHienNayAp", "HoTenCha", "NamSinhCha", "HoTenMe", "NamSinhMe", "HoTenVC",
                "NamSinhVC", "GuiKetQuaVeDongChi", "DonVi", "DienThoai", "GhiChu"
            }
            Dim dsCotCanNhapsql = dsCotPhaiCoAT.Where(Function(c) c <> "ID").ToArray()
            ' ===== Đọc dữ liệu Excel =====
            Dim xlApp As Object = Nothing, xlBook As Object = Nothing, xlSheet As Object = Nothing
            Try
                xlApp = CreateObject("Excel.Application")
                xlBook = xlApp.Workbooks.Open(fileExcelTam, [ReadOnly]:=True)
                xlSheet = xlBook.Sheets(1)

                ' Kiểm tra tên sheet
                If Not String.Equals(xlSheet.Name.Trim(), "PhanMemTaoMauB5B35LTK", StringComparison.OrdinalIgnoreCase) Then
                    MessageBox.Show("⚠ File sao lưu không hợp lệ (Tên sheet sai)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                End If

                ' Kiểm tra tiêu đề cột
                For i = 0 To dsCotPhaiCoAT.Length - 1
                    Dim tenCot = If(xlSheet.Cells(1, i + 1).Value2, "").ToString().Trim()
                    If Not String.Equals(tenCot, dsCotPhaiCoAT(i), StringComparison.OrdinalIgnoreCase) Then
                        MessageBox.Show("⚠ File sao lưu không hợp lệ (Sai tiêu đề cột)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return False
                    End If
                Next

                ' Đọc dữ liệu
                Dim soDong = xlSheet.UsedRange.Rows.Count - 1
                If soDong <= 0 Then
                    MessageBox.Show("⚠ File không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                End If

                Dim data = xlSheet.Range(xlSheet.Cells(2, 1), xlSheet.Cells(soDong + 1, dsCotPhaiCoAT.Length)).Value2
                For i = 1 To UBound(data, 1)
                    If String.IsNullOrWhiteSpace(If(data(i, 5), "")) Then Continue For ' Bỏ nếu HoVaTenCaNhan rỗng
                    Dim dong(dsCotCanNhapsql.Length - 1) As Object
                    For j = 0 To dsCotCanNhapsql.Length - 1
                        dong(j) = If(data(i, j + 2), "").ToString().Trim()
                    Next
                    danhSach.Add(dong)
                Next
                If danhSach.Count = 0 Then
                    MessageBox.Show("⚠ Không có dòng hợp lệ nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                End If

                Return True
            Catch ex As Exception
                MessageBox.Show("Lỗi khi đọc Excel: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                If xlBook IsNot Nothing Then xlBook.Close(False)
                If xlApp IsNot Nothing Then xlApp.Quit()
                If xlSheet IsNot Nothing Then Marshal.ReleaseComObject(xlSheet)
                If xlBook IsNot Nothing Then Marshal.ReleaseComObject(xlBook)
                If xlApp IsNot Nothing Then Marshal.ReleaseComObject(xlApp)
                GC.Collect() : GC.WaitForPendingFinalizers()
                If File.Exists(fileExcelTam) Then File.Delete(fileExcelTam)
            End Try

            Return True
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi đọc file bảo mật: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            If File.Exists(fileExcelTam) Then File.Delete(fileExcelTam)
            Return False
        End Try
    End Function

    ' Hàm ghi dữ liệu vào SQLite
    Public Sub GhiVaoSQLite(danhSach As List(Of Object()), xoaDuLieuTruoc As Boolean)
        Dim dsCotCanNhapsql = {
        "QuanHeGiaDinh", "KinhGui", "DePhucVuCongTac", "HoVaTenCaNhan", "GioiTinh", "SinhNgay",
        "QueQuanTinh", "QueQuanXa", "SoCCCD", "NgayCapCCCD", "NoiCapCCCD", "QuocTich", "DanToc",
        "TonGiao", "NgheNghiep", "NoiDKTTTinh", "NoiDKTTXa", "ChoOHienNayTinh", "ChoOHienNayXa",
        "ChoOHienNayAp", "HoTenCha", "NamSinhCha", "HoTenMe", "NamSinhMe", "HoTenVC",
        "NamSinhVC", "GuiKetQuaVeDongChi", "DonVi", "DienThoai", "GhiChu"
    }

        Using conn As New SQLiteConnection(connectionString)
            conn.Open()

            If xoaDuLieuTruoc Then
                Using cmdXoa As New SQLiteCommand("DELETE FROM HoSoCanBo", conn)
                    cmdXoa.ExecuteNonQuery()
                End Using
            End If
            Using tran = conn.BeginTransaction()
                Dim insertSql = $"INSERT INTO HoSoCanBo ({String.Join(",", dsCotCanNhapsql)}) VALUES ({String.Join(",", dsCotCanNhapsql.Select(Function(c) "@" & c))})"
                Using cmd As New SQLiteCommand(insertSql, conn, tran)
                    For Each tenCot In dsCotCanNhapsql
                        cmd.Parameters.Add("@" & tenCot, DbType.String)
                    Next

                    For Each dong In danhSach
                        For k = 0 To dsCotCanNhapsql.Length - 1
                            cmd.Parameters(k).Value = dong(k)
                        Next
                        cmd.ExecuteNonQuery()
                    Next
                End Using
                tran.Commit()
            End Using
        End Using
    End Sub
    Private Sub XoaHoSoCanBo(csdlConnectionString As String)
        Try
            Using conn As New SQLiteConnection(csdlConnectionString)
                conn.Open()
                Using tran = conn.BeginTransaction()
                    Dim sql As String = "DELETE FROM HoSoCanBo"
                    Using cmd As New SQLiteCommand(sql, conn, tran)
                        cmd.ExecuteNonQuery()
                    End Using
                    tran.Commit()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi xóa HoSoCanBo: " & ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    'Hàm mã hóa khi xuất dữ liệu cho form2 Trang chủ > Sao lưu - Dữ liệu người dùng
    Public Async Function SaoLuuDuLieuNguoidung_AnToan() As Task(Of Boolean)
        Try
            ' 📁 Thư mục lưu trữ
            Dim thuMucGoc As String = Path.Combine(LayThuMucGoc(), ThuMucDataKhach)
            If Not Directory.Exists(thuMucGoc) Then Directory.CreateDirectory(thuMucGoc)

            ' 🔹 Lấy ThongTinData từ bảng Thongtin
            Dim thongTinData As String = "Thongtin"
            Using conn As New SQLiteConnection(connectionString)
                conn.Open()
                Using cmd As New SQLiteCommand("SELECT ThongTinData FROM Thongtin WHERE ID = 1", conn)
                    Dim val = cmd.ExecuteScalar()
                    If val IsNot Nothing AndAlso Not IsDBNull(val) Then
                        thongTinData = val.ToString()
                    End If
                End Using
            End Using

            Dim tenNguoiDung As String = "User"
            Dim dt As New DataTable()
            Using conn As New SQLiteConnection(connectionString)
                conn.Open()
                Using cmd As New SQLiteCommand("SELECT * FROM HoSoCanBo", conn)
                    Using da As New SQLiteDataAdapter(cmd)
                        da.Fill(dt)
                    End Using
                End Using
            End Using

            If dt.Rows.Count = 0 Then
                MessageBox.Show("❌ Không có dữ liệu trong cơ sở dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If

            ' Hàm bỏ dấu & làm sạch tên file
            Dim RemoveDiacritics = Function(txt As String) As String
                                       Dim norm = txt.Normalize(NormalizationForm.FormD)
                                       Dim sb As New StringBuilder()
                                       For Each c As Char In norm
                                           If CharUnicodeInfo.GetUnicodeCategory(c) <> UnicodeCategory.NonSpacingMark Then sb.Append(c)
                                       Next
                                       Return sb.ToString().Normalize(NormalizationForm.FormC)
                                   End Function

            Dim CleanText = Function(s As String) As String
                                Return New String(s.Where(Function(c) Char.IsLetterOrDigit(c)).ToArray())
                            End Function

            ' 🔎 Tạo tên file an toàn
            Dim idBatDau As String = dt.Rows(0)("ID").ToString()
            Dim tenThanNhan As String = If(String.IsNullOrWhiteSpace(thongTinData),
                            If(dt.Columns.Contains("HoVaTenCaNhan"), dt.Rows(0)("HoVaTenCaNhan").ToString(), "CanBo"),
                            thongTinData)
            Dim safeThanNhan As String = CleanText(RemoveDiacritics(tenThanNhan))
            Dim safeTen As String = CleanText(RemoveDiacritics(tenNguoiDung))
            Dim ngay As String = DateTime.Now.ToString("HH-mm-ss-dd-MM-yyyy")
            Dim baseFileName As String = $"Export-User-ID{idBatDau}-{safeThanNhan}-{ngay}"
            If baseFileName.Length > 100 Then baseFileName = baseFileName.Substring(0, 100)

            ' ✅ Đếm tất cả file .database trong thư mục DataKhach rồi +1
            Dim allFiles = Directory.GetFiles(thuMucGoc, "*.database").Length
            Dim index As Integer = allFiles + 1

            Dim tenFileMacDinh As String = $"{index}. {baseFileName}.database"
            Dim duongDanFile As String = Path.Combine(thuMucGoc, tenFileMacDinh)
            While File.Exists(duongDanFile)
                index += 1
                tenFileMacDinh = $"{index}. {baseFileName}.database"
                duongDanFile = Path.Combine(thuMucGoc, tenFileMacDinh)
            End While

            ' ===== Xuất dữ liệu ra Excel (ClosedXML) =====
            Dim specialCols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
            "SinhNgay", "SoCCCD", "NgayCapCCCD", "NamSinhCha", "NamSinhMe", "NamSinhVC", "DienThoai"
        }

            Dim baseSheetName As String = "PhanMemTaoMauB5B35LTK"
            baseSheetName = New String(baseSheetName.Where(Function(ch) Char.IsLetterOrDigit(ch) OrElse " _-".Contains(ch)).ToArray())
            If String.IsNullOrWhiteSpace(baseSheetName) Then baseSheetName = "Sheet1"
            If baseSheetName.Length > 31 Then baseSheetName = baseSheetName.Substring(0, 31)

            Dim tempPath As String = Path.ChangeExtension(duongDanFile, ".xlsx")
            Await Task.Run(Sub()
                               Using wb As New XLWorkbook()
                                   Dim ws = wb.Worksheets.Add(baseSheetName)

                                   ' Header
                                   For c As Integer = 0 To dt.Columns.Count - 1
                                       ws.Cell(1, c + 1).Value = dt.Columns(c).ColumnName
                                   Next

                                   ' Chuyển DataTable -> IEnumerable(Of Object()) để InsertData
                                   Dim rowsEnum As IEnumerable(Of Object()) =
                                   dt.AsEnumerable().Select(Function(r)
                                                                Return dt.Columns.Cast(Of DataColumn).Select(Function(c)
                                                                                                                 Dim val = r(c)
                                                                                                                 If specialCols.Contains(c.ColumnName) Then
                                                                                                                     Return "'" & val.ToString()
                                                                                                                 Else
                                                                                                                     Return val
                                                                                                                 End If
                                                                                                             End Function).ToArray()
                                                            End Function)

                                   ws.Cell(2, 1).InsertData(rowsEnum)
                                   wb.SaveAs(tempPath)
                               End Using
                           End Sub)

            ' ===== Mã hóa tệp =====
            Dim encryptedPath As String = duongDanFile
            Module_BaoVeCSDL.EncryptFile(tempPath, encryptedPath, "MatKhauBaoVe123")
            If File.Exists(tempPath) Then File.Delete(tempPath)

            Return True

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi sao lưu dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Public Sub TaoBangNhatKy()
        Try
            Using conn As New SQLiteConnection(connectionString4)
                'connectionString3 CSDL CỦA NHẬT KÝ PHẦN MỀM
                conn.Open()
                ' Kiểm tra xem bảng NhatKyUngDung đã tồn tại chưa
                Using cmdCheck As New SQLiteCommand("SELECT name FROM sqlite_master WHERE type='table' AND name='NhatKyUngDung';", conn)
                    Dim result = cmdCheck.ExecuteScalar()
                    If result IsNot Nothing AndAlso result.ToString() = "NhatKyUngDung" Then
                        Return
                    End If
                End Using
                ' Nếu chưa tồn tại, tạo bảng
                Dim sqlCreate As String = "
                CREATE TABLE ""NhatKyUngDung"" (
	                ""ID""	INTEGER NOT NULL,
	                ""ThoiGian""	TEXT,
	                ""TenMay""	TEXT,
	                ""ID_CPU""	TEXT,
	                ""TaiKhoan""	TEXT,
	                ""HanhDong""	TEXT,
	                ""GhiChu""	TEXT,
	                PRIMARY KEY(""ID"" AUTOINCREMENT)
                );"
                Using cmdCreate As New SQLiteCommand(sqlCreate, conn)
                    cmdCreate.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            ' Tránh crash nếu lỗi DB
            Debug.WriteLine("Lỗi TaoBangNhatKy: " & ex.Message)
        End Try
    End Sub

    Private Function GetCpuId() As String
        Try
            Dim wmi = GetObject("winmgmts:\\.\root\cimv2")
            Dim cpus = wmi.ExecQuery("SELECT ProcessorId FROM Win32_Processor")
            For Each cpu In cpus
                Return cpu.ProcessorId.ToString()
            Next
        Catch
        End Try
        Return "UNKNOWN_CPU"
    End Function
    Public Sub GhiNhatKy(taiKhoan As String, hanhDong As String, Optional ghiChu As String = "")
        Try
            Using conn As New SQLiteConnection(connectionString4)
                conn.Open()
                Dim sql As String = "INSERT INTO NhatKyUngDung (ThoiGian, TenMay, ID_CPU, TaiKhoan, HanhDong, GhiChu)
                                     VALUES (@t, @tm, @cpu, @tk, @hd, @gc)"
                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@t", MaHoa(DateTime.Now.ToString("HH:mm:ss dd-MM-yyyy")))
                    cmd.Parameters.AddWithValue("@tm", MaHoa(Environment.MachineName)) ' 🔹 Tên máy
                    cmd.Parameters.AddWithValue("@cpu", MaHoa(GetCpuId()))              ' 🔹 Serial CPU
                    cmd.Parameters.AddWithValue("@tk", taiKhoan)
                    cmd.Parameters.AddWithValue("@hd", MaHoa(hanhDong))          ' 🔹 Mã hóa hành động
                    cmd.Parameters.AddWithValue("@gc", MaHoa(ghiChu))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            ' Nếu DB bị khóa → ghi ra file txt dự phòng
            Try
                Dim logPath As String = Path.Combine(ThuMucDataNguoiDung, "log_duphong.txt")
                If Not Directory.Exists(ThuMucDataNguoiDung) Then
                    Directory.CreateDirectory(ThuMucDataNguoiDung)
                End If
                Dim dong As String = $"{DateTime.Now:HH:mm:ss - dd/MM/yyyy} | {Environment.MachineName} | {GetCpuId()} | {taiKhoan} | {hanhDong} | {ghiChu}"
                File.AppendAllText(logPath, dong & Environment.NewLine, System.Text.Encoding.UTF8)
            Catch
            End Try
        End Try
    End Sub

    ' ===================== HÀM SAO LƯU =====================
    Public Sub SaoLuuDataQuyDinh()
        Try
            ' 0. Xóa thư mục DataQuyDinh ngoài AppData nếu đã tồn tại
            Dim destDir As String = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DataQuyDinh"
        )
            If Directory.Exists(destDir) Then
                Directory.Delete(destDir, True)
            End If
            Directory.CreateDirectory(destDir)

            ' 1. Copy toàn bộ *.pdf từ TempDir_10\DataQuyDinh -> AppData\DataQuyDinh (không ghi đè)
            Directory.CreateDirectory(Module_DuongDanGPS.ThuMucDataQuyDinh)
            Dim sourceDir As String = Module_DuongDanGPS.ThuMucDataQuyDinh

            For Each f In Directory.GetFiles(sourceDir, "*.pdf", SearchOption.TopDirectoryOnly)
                Dim destFile = Path.Combine(destDir, Path.GetFileName(f))
                If Not File.Exists(destFile) Then
                    File.Copy(f, destFile, False)
                End If
            Next

            ' 2. Xuất dữ liệu bảng ThongTuHuongDan -> Excel
            Dim savePath As String = Path.Combine(destDir, "ThongTuHuongDan.xlsx")

            Using conn As New SQLiteConnection("Data Source=" & Module_DuongDanGPS.DuongDanCSDL3 & ";Version=3;")
                conn.Open()
                Dim cmd As New SQLiteCommand("SELECT * FROM ThongTuHuongDan", conn)
                Dim reader As SQLiteDataReader = cmd.ExecuteReader()

                ' Đọc dữ liệu vào List(Of Object())
                Dim rows As New List(Of Object())
                Dim colCount As Integer = reader.FieldCount
                rows.Add(Enumerable.Range(0, colCount).Select(Function(i) reader.GetName(i)).ToArray()) ' header

                While reader.Read()
                    Dim vals(colCount - 1) As Object
                    reader.GetValues(vals)
                    rows.Add(vals)
                End While

                ' Ghi ra Excel bằng ClosedXML
                Using wb As New XLWorkbook()
                    Dim ws = wb.Worksheets.Add("ThongTuHuongDan")

                    ' Ghi header
                    Dim header = CType(rows(0), Object())
                    For j = 0 To colCount - 1
                        ws.Cell(1, j + 1).Value = header(j).ToString()
                    Next

                    ' Ghi dữ liệu
                    For i = 1 To rows.Count - 1
                        Dim arr = CType(rows(i), Object())
                        For j = 0 To colCount - 1
                            Dim val As String = ""
                            If arr(j) IsNot Nothing Then
                                val = arr(j).ToString().Trim()
                                ' Thêm dấu ' cho ngày tháng/năm hoặc dữ liệu số
                                If IsDate(val) OrElse IsNumeric(val) Then
                                    val = "'" & val
                                End If
                            End If
                            ws.Cell(i + 1, j + 1).Value = val
                        Next
                    Next

                    wb.SaveAs(savePath)
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi sao lưu DataQuyDinh: " & ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Module
