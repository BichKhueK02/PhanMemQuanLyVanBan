Imports System.IO
Imports System.Windows.Forms
Imports System.Data.SQLite
Module Module_DuongDanGPS
    ' 📄 Tệp sao lưu gốc đi kèm exe meo meo meo meo meo meo meo
    Public ReadOnly TenUngDung As String = "PhanMemQuanLyVanBan"
    Public ReadOnly ThuMucChayEXE As String = Application.StartupPath
    Public ReadOnly TepBackup_cs1 As String = Path.Combine(ThuMucChayEXE, "cs1") 'Admin
    Public ReadOnly TepBackup_cs2 As String = Path.Combine(ThuMucChayEXE, "cs2") 'Cong văn đến
    Public ReadOnly TepBackup_cs3 As String = Path.Combine(ThuMucChayEXE, "cs3") 'Công văn đi
    Public ReadOnly TepBackup_cs4 As String = Path.Combine(ThuMucChayEXE, "cs4") 'Hỗ trợ
    Public ReadOnly TepBackup_hd As String = Path.Combine(ThuMucChayEXE, "chd1")
    Public ReadOnly TepBackup_Icon As String = Path.Combine(ThuMucChayEXE, "App.DataBackupFiles", "IconThuMuc.ico")
    Public ReadOnly ThuMucBackupGoc_CongCu As String = Path.Combine(ThuMucChayEXE, "CongCuQuanLyCSDL")
    Public ReadOnly ThuMucDataQuyDinh_Goc As String = Path.Combine(ThuMucChayEXE, "DataQuyDinh")

    Public ReadOnly ThuMucAppData As String = LayThuMucGoc()
    Public ReadOnly ThuMucDataNguoiDung As String = System.IO.Path.Combine(ThuMucAppData, "TempDir_10")
    Public ReadOnly ThuMucDataBackup As String = System.IO.Path.Combine(ThuMucDataNguoiDung, "App.DataBackupFiles")
    Public ReadOnly ThuMucBackup_CongCu As String = System.IO.Path.Combine(ThuMucDataBackup, "CongCuQuanLyCSDL")
    Public ReadOnly ThuMucDataQuyDinh As String = System.IO.Path.Combine(ThuMucDataNguoiDung, "DataQuyDinh")
    Public ReadOnly ThuMucChinh As String = System.IO.Path.Combine(ThuMucDataNguoiDung, "CongCuQuanLyCSDL")
    Public ReadOnly ThuMucDataKhach As String = System.IO.Path.Combine(ThuMucDataNguoiDung, "DataKhach")
    Public ReadOnly DuongDanCSDL1 As String = System.IO.Path.Combine(ThuMucDataNguoiDung, "csdl1.db")
    Public ReadOnly DuongDanCSDL2 As String = System.IO.Path.Combine(ThuMucDataNguoiDung, "csdl2.db")
    Public ReadOnly DuongDanCSDL3 As String = System.IO.Path.Combine(ThuMucDataNguoiDung, "csdl3.db")
    Public ReadOnly DuongDanCSDL4 As String = System.IO.Path.Combine(ThuMucDataNguoiDung, "csdl4.db")
    Public ReadOnly DuongDanHuongDan As String = System.IO.Path.Combine(ThuMucDataNguoiDung, "HuongDan.docx")

    ' 📁 Thư mục backup nằm trong AppData (sẽ được tạo khi khôi phục lần đầu)
    Public ReadOnly ThuMucBackupTrongAppData As String = System.IO.Path.Combine(ThuMucAppData, "App.DataBackupFiles")
    ' 🔄 Biến toàn cục chứa đường dẫn từ ID = 4 trong bảng Thongtin (csdl1.db)
    Public DuongDanID4 As String = ""
    Public Function LayThuMucGoc() As String
        Dim cacThuMucUuTien As Environment.SpecialFolder() = {
            Environment.SpecialFolder.LocalApplicationData,
            Environment.SpecialFolder.ApplicationData,
            Environment.SpecialFolder.MyDocuments
        }
        For Each thuMuc In cacThuMucUuTien
            Try
                Dim duongDan As String = System.IO.Path.Combine(Environment.GetFolderPath(thuMuc), TenUngDung)
                If Not Directory.Exists(duongDan) Then Directory.CreateDirectory(duongDan)
                ' Test quyền ghi
                Dim tepTest As String = System.IO.Path.Combine(duongDan, "MeoCamTestQuyenDocGhi.tmp")
                File.WriteAllText(tepTest, "test")
                File.Delete(tepTest)
                Return duongDan
            Catch
            End Try
        Next
        MsgBox("Không thể tạo thư mục dữ liệu ứng dụng!", MsgBoxStyle.Critical)
        End
        Return ""
    End Function
    ' 📌 Hàm này sẽ chạy đầu tiên , khi ứng dụng được kích hoạt
    Sub New()
        KiemTraTienTrinhTheoDuongDan()
    End Sub
    Public Sub KiemTraTienTrinhTheoDuongDan()
        Try
            Dim exePathHienTai As String = Application.ExecutablePath
            Dim tenProcessHienTai As String = Process.GetCurrentProcess().ProcessName
            For Each p In Process.GetProcessesByName(tenProcessHienTai)
                Try
                    If p.Id <> Process.GetCurrentProcess().Id Then
                        If String.Equals(p.MainModule.FileName, exePathHienTai, StringComparison.OrdinalIgnoreCase) Then
                            'MessageBox.Show("⚠ Ứng dụng đã được mở: " & exePathHienTai,
                            '                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Console.Beep(2100, 200)
                            End
                        End If
                    End If
                Catch
                    ' Có thể bị Access Denied khi đọc MainModule của tiến trình khác
                End Try
            Next
        Catch
        End Try
    End Sub
    Public Sub KhoiPhucDuLieuLanDau()
        Try
            Dim thuMucNguon As String = System.IO.Path.Combine(Application.StartupPath, "App.DataBackupFiles")
            Dim thuMucDich As String = System.IO.Path.Combine(
          Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
          "PhanMemQuanLyVanBan",
          "App.DataBackupFiles"
      )

            ' Nếu thư mục đích đã tồn tại và có file rồi thì thoát hàm ngay
            If Directory.Exists(thuMucDich) AndAlso Directory.GetFiles(thuMucDich).Length > 0 Then
                Return
            End If

            If Directory.Exists(thuMucDich) Then
                Directory.Delete(thuMucDich, True)
            End If
            Directory.CreateDirectory(thuMucDich)

            Dim danhSachDoiTen As New Dictionary(Of String, String) From {
          {"cs1", "csdl1.db"},
          {"cs2", "csdl2.db"},
          {"cs3", "csdl3.db"},
          {"cs4", "csdl4.db"},
          {"chd1", "Hướng dẫn.docx"}}
            '{"m5", "Mẫu B5.docx"}, THÊM 2 tệp word và excel (nếu có) hoặc dùng code tạo
            '{"m3", "Mẫu B38.docx"},

            For Each tep In Directory.GetFiles(thuMucNguon)
                Dim tenGoc As String = System.IO.Path.GetFileName(tep).ToLower()
                Dim tenMoi As String = If(danhSachDoiTen.ContainsKey(tenGoc), danhSachDoiTen(tenGoc), tenGoc)
                File.Copy(tep, System.IO.Path.Combine(thuMucDich, tenMoi), True)
            Next
            Dim thuMucConNguon As String = System.IO.Path.Combine(thuMucNguon, "CongCuQuanLyCSDL")
            Dim thuMucConDich As String = System.IO.Path.Combine(thuMucDich, "CongCuQuanLyCSDL")
            If Directory.Exists(thuMucConNguon) Then
                DirectoryCopy(thuMucConNguon, thuMucConDich, True)
            End If

            ' =================== CODE BỔ SUNG ===================
            Dim thuMucDataKhach As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DataKhach")
            If Directory.Exists(thuMucDataKhach) Then
                ' Tạo thư mục đích DataKhach bên trong TempDir_10
                Dim thuMucDichDataKhach As String = Path.Combine(ThuMucDataNguoiDung, "DataKhach")
                If Directory.Exists(thuMucDichDataKhach) Then
                    Directory.Delete(thuMucDichDataKhach, True)
                End If
                Directory.CreateDirectory(thuMucDichDataKhach)

                ' ✅ Chỉ copy file có đuôi .database
                For Each tep In Directory.GetFiles(thuMucDataKhach, "*.database", SearchOption.TopDirectoryOnly)
                    Dim tenFile As String = Path.GetFileName(tep)
                    File.Copy(tep, Path.Combine(thuMucDichDataKhach, tenFile), True)
                Next

                ' Sau khi copy xong thì xóa thư mục gốc
                Try
                    Directory.Delete(thuMucDataKhach, True)
                Catch
                    ' Bỏ qua nếu không xóa được
                End Try
            End If
            ' =================== HẾT BỔ SUNG ===================
        Catch ex As Exception
            ' Bỏ qua lỗi
        End Try
    End Sub

    Public Sub KiemTraVaKhoiTaoCSDL()
        Try
            TaoThuMucRongBoSung()
            Directory.CreateDirectory(ThuMucDataNguoiDung)
            ' Nếu thư mục chính đã tồn tại và đủ file rồi thì thoát luôn
            Dim tepPhucHoi = {
            (TepBackup_cs1, DuongDanCSDL1, "csdl1.db"),
            (TepBackup_cs2, DuongDanCSDL2, "csdl2.db"),
            (TepBackup_cs3, DuongDanCSDL3, "csdl3.db"),
            (TepBackup_cs4, DuongDanCSDL3, "csdl4.db"),
            (TepBackup_hd, DuongDanHuongDan, "Hướng dẫn.docx")}
            '(TepBackup_m5, DuongDanMauB5, "Mẫu B5.docx"),
            '(TepBackup_m3, DuongDanMauB38, "Mẫu B38.docx"),
            Dim thieuNoiDung As Boolean = tepPhucHoi.Any(Function(tep) Not File.Exists(tep.Item2)) _
                          OrElse Not Directory.Exists(ThuMucChinh)
            If Not thieuNoiDung Then
                ' Đủ dữ liệu rồi, thoát hàm
                Return
            End If
            ' ✅ Copy các tệp cơ bản
            For Each tep In tepPhucHoi
                KiemTraVaCopyTep(tep.Item1, tep.Item2, tep.Item3)
            Next
            ' ✅ Copy thư mục Công Cụ
            If Directory.Exists(ThuMucBackupGoc_CongCu) Then
                DirectoryCopy(ThuMucBackupGoc_CongCu, ThuMucChinh, True)
            End If
            ' ✅ Copy DataQuyDinh vào TempDir_10
            If Directory.Exists(ThuMucDataQuyDinh_Goc) Then
                DirectoryCopy(ThuMucDataQuyDinh_Goc, ThuMucDataQuyDinh, True)
            End If
            ' ✅ Copy toàn bộ dữ liệu trong ThuMucAppData\TempDir_10 vào ThuMucAppData\App.DataBackupFiles
            Try
                ' Tạo thư mục đích nếu chưa tồn tại
                If Not Directory.Exists(ThuMucBackupTrongAppData) Then
                    Directory.CreateDirectory(ThuMucBackupTrongAppData)
                End If

                ' Copy toàn bộ dữ liệu từ TempDir_10 vào App.DataBackupFiles
                DirectoryCopy(ThuMucDataNguoiDung, ThuMucBackupTrongAppData, True)
            Catch ex As Exception
                MessageBox.Show("❌ Lỗi khi copy dữ liệu vào App.DataBackupFiles: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Catch ex As Exception
            Return
        End Try
    End Sub
    Public Sub TaoThuMucRongBoSung()
        Dim basePath As String = ThuMucAppData, rnd As New Random()
        Dim fileExt = {".mdf", ".xml", ".cfg", ".log", ".bak"}
        Dim fakeContents = {"# File generated by background task", "<!-- Cached config -->", "[note]\nstatus=ok", "[Admin]\TrungKien=ok", "{ 'done': true }", "Temporary data, do not open"}
        ' Chỉ tạo nếu chưa có đủ 10 thư mục
        If Directory.GetDirectories(basePath).Length >= 7 Then Exit Sub
        For i As Integer = 1 To 7
            Dim dir = Path.Combine(basePath, Convert.ToBase64String(Guid.NewGuid().ToByteArray()).Replace("=", "").Replace("+", "").Replace("/", ""))
            Directory.CreateDirectory(dir)
            For j As Integer = 1 To 2
                Try
                    File.WriteAllText(Path.Combine(dir, $"tmp_{Path.GetRandomFileName().Replace(".", "")}{fileExt(rnd.Next(fileExt.Length))}"), fakeContents(rnd.Next(fakeContents.Length)))
                Catch : End Try
            Next
        Next
    End Sub
    ' 🛠️ Copy tệp nếu thiếu hoặc 0 KB
    Private Sub KiemTraVaCopyTep(tepNguon As String, tepDich As String, tenHienThi As String)
        Try
            Dim canCopy As Boolean = Not File.Exists(tepDich) OrElse (New FileInfo(tepDich).Length = 0)
            If canCopy Then
                If Not File.Exists(tepNguon) Then Throw New FileNotFoundException("Không tìm thấy tệp sao lưu: " & tepNguon)
                Dim tepTam As String = tepDich & ".tmp"
                File.Copy(tepNguon, tepTam, True)
                If New FileInfo(tepTam).Length = 0 Then
                    Throw New IOException("Tệp " & tenHienThi & " lỗi sau khi sao chép (0KB).")
                End If
                If File.Exists(tepDich) Then File.Delete(tepDich)
                File.Move(tepTam, tepDich)
            End If
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi tệp " & tenHienThi & ":" & vbCrLf & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub DirectoryCopy(sourceDir As String, destDir As String, copySubDirs As Boolean)
        Dim dir As New DirectoryInfo(sourceDir)
        If Not dir.Exists Then Exit Sub

        If Not Directory.Exists(destDir) Then Directory.CreateDirectory(destDir)

        For Each file As FileInfo In dir.GetFiles()
            Dim destPath As String = System.IO.Path.Combine(destDir, file.Name)
            file.CopyTo(destPath, True)
        Next

        If copySubDirs Then
            For Each subdir As DirectoryInfo In dir.GetDirectories()
                Dim destPath As String = System.IO.Path.Combine(destDir, subdir.Name)
                DirectoryCopy(subdir.FullName, destPath, True)
            Next
        End If
    End Sub
    Public Sub XoaThuMucHuongDanSuDungPhanMem()
        Try
            Dim documentsFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            Dim phanMemFolder = Path.Combine(documentsFolder, "PhanMemQuanLyVanBan")

            If Directory.Exists(phanMemFolder) Then
                ' Xóa tất cả file (kể cả ẩn và readonly)
                For Each filePath In Directory.GetFiles(phanMemFolder, "*", SearchOption.AllDirectories)
                    Try
                        Dim fi As New FileInfo(filePath)
                        fi.Attributes = FileAttributes.Normal ' Bỏ thuộc tính ẩn/readonly
                        fi.Delete()
                    Catch
                    End Try
                Next
                For Each subDir In Directory.GetDirectories(phanMemFolder, "*", SearchOption.AllDirectories)
                    Try
                        Directory.Delete(subDir, True)
                    Catch
                    End Try
                Next
                Directory.Delete(phanMemFolder, True)
            End If
        Catch ex As Exception
        End Try
    End Sub
End Module

