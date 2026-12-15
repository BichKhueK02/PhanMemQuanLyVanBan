Imports System
Imports System.Data.SQLite
Imports System.Drawing
Imports System.IO
Imports System.Linq
Imports System.Reflection
Imports System.Runtime.InteropServices
Imports System.Security.Cryptography
Imports System.Text
Imports System.Threading
Imports System.Windows.Forms
Imports DocumentFormat.OpenXml.Drawing
Imports DocumentFormat.OpenXml.Packaging
Imports DocumentFormat.OpenXml.Wordprocessing
Imports Krypton.Toolkit
Imports Microsoft.Win32


Module Module_TuongThich
    Private ReadOnly connectionString2 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL2 & ";Version=3;"
    Private ReadOnly connectionString4 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL4 & ";Version=3;"
    Public taiKhoanHeThong As String = ""
    Public matKhauHeThong As String = ""
    Private ReadOnly KhoaBiMat As String = "DOI_KHOA_BI_MAT_TRUOC_KHI_DUNG" ' Khóa bí mật (bản công khai: đã thay khóa thật, hãy đặt khóa riêng)
    Public Function LayThongTinTuongThich() As String
        Dim ketQua As New StringBuilder()
        Dim isCompatible As Boolean = True
        With ketQua
            ' 1️⃣ Hệ điều hành & máy
            .AppendLine("1. Hệ điều hành / Máy")
            .AppendLine(String.Format("Phiên bản: {0,-25}  64-bit: {1}", Environment.OSVersion.VersionString, Environment.Is64BitOperatingSystem))
            .AppendLine(String.Format("Tên máy: {0,-20}  Người dùng: {1}", Environment.MachineName, Environment.UserName))
            If Not Environment.Is64BitOperatingSystem Then isCompatible = False
            .AppendLine("2. Phần cứng")
            .AppendLine($"CPU: {Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER")}")
            .AppendLine($"Số nhân CPU: {Environment.ProcessorCount} core")
            Try
                Dim ramGB As Double = Math.Round(My.Computer.Info.TotalPhysicalMemory / (1024 ^ 3), 2)
                .AppendLine($"RAM: {ramGB} GB")
                If ramGB < 2 Then
                    isCompatible = False
                    .AppendLine("⚠ Cảnh báo RAM: Dưới mức yêu cầu (≥ 2 GB)")
                End If
            Catch ex As Exception
                .AppendLine($"RAM: Không thể đọc ({ex.Message})")
            End Try
            ' 3️⃣ .NET Runtime
            .AppendLine("3. Thông tin .NET")
            .AppendLine($".NET Runtime: {RuntimeInformation.FrameworkDescription} - Phiên bản nội bộ: {Environment.Version}")
            If Not RuntimeInformation.FrameworkDescription.Contains("8.") Then isCompatible = False

            ' 4️⃣ Microsoft Office
            Dim officeVersion As String = LayPhienBanOffice()
            .AppendLine("4. Microsoft Office")
            .AppendLine("Phiên bản: " & officeVersion)
            If officeVersion.Contains("Không") Then isCompatible = False
            ''7️⃣ Ổ đĩa cài đặt
            Try
                Dim drive As New DriveInfo(System.IO.Path.GetPathRoot(Application.StartupPath))
                If drive.IsReady Then
                    Dim totalGB As Double = Math.Round(drive.TotalSize / (1024 ^ 3), 2)
                    Dim freeGB As Double = Math.Round(drive.AvailableFreeSpace / (1024 ^ 3), 2)
                    .AppendLine("5. Ổ đĩa cài đặt")
                    .AppendLine($"Tên ổ: {drive.Name} | Tổng dung lượng: {totalGB} GB | Dung lượng trống: {freeGB} GB")
                    If freeGB < 2 Then
                        isCompatible = False
                        .AppendLine("⚠ Cảnh báo dung lượng: Không đủ (≥ 2 GB)")
                    End If
                Else
                    .AppendLine("7. Ổ đĩa không sẵn sàng")
                End If
            Catch ex As Exception
                .AppendLine("7. Lỗi đọc ổ đĩa: " & ex.Message)
            End Try
            ' Kết luận (đưa sang Label1 khi hiển thị)
            If isCompatible Then
                .AppendLine("Kết luận: Tương thích với thiết bị này.")
            Else
                .AppendLine("Kết luận: Tương thích hạn chế.")
            End If
        End With
        Return ketQua.ToString()
    End Function
    Private Function LayPhienBanOffice() As String
        Try
            Dim officeKeyPaths() = {
            RegistryView.Registry64,
            RegistryView.Registry32
        }
            For Each view In officeKeyPaths
                Using baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view)
                    Using key = baseKey.OpenSubKey("SOFTWARE\Microsoft\Office")
                        If key IsNot Nothing Then
                            Dim versions = key.GetSubKeyNames().
                            Where(Function(v) IsNumeric(v)).
                            Select(Function(v) CInt(v)).
                            OrderByDescending(Function(v) v)
                            For Each version In versions
                                Select Case version
                                    Case 24 : Return "Office 2024"
                                    Case 16 : Return "Office 2016/2019/365"
                                    Case 15 : Return "Office 2013"
                                    Case 14 : Return "Office 2010"
                                    Case 12 : Return "Office 2007"
                                    Case Else : Return "Office phiên bản không xác định (ver " & version & ")"
                                End Select
                            Next
                        End If
                    End Using
                End Using
            Next
            Return "Không phát hiện Office"
        Catch ex As Exception
            Return "Không thể kiểm tra Office"
        End Try
    End Function
    ' 🔸 Hàm nạp tài khoản/mật khẩu từ CSDL vào biến toàn cục
    Public Sub NapThongTinTuCSDL()
        Try
            Dim pathCSDL As String = Module_DuongDanGPS.DuongDanCSDL1
            Dim thuMucCSDL As String = System.IO.Path.GetDirectoryName(pathCSDL)
            If Not Directory.Exists(thuMucCSDL) Then
                MessageBox.Show("⚠️ Thư mục dữ liệu đã bị xóa hoặc bị di chuyển!" & vbCrLf &
                                "Không thể truy cập file: " & pathCSDL,
                                "Cảnh báo hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
            Dim connectionString As String = $"Data Source={pathCSDL};Version=3;"
            Using conn As New SQLite.SQLiteConnection(connectionString)
                conn.Open()
                Dim sql As String = "SELECT TenTaiKhoan, MatKhau FROM Admin WHERE ID = 1"
                Using cmd As New SQLite.SQLiteCommand(sql, conn)
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            taiKhoanHeThong = reader("TenTaiKhoan").ToString()
                            matKhauHeThong = reader("MatKhau").ToString()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi nạp thông tin đăng nhập: " & ex.Message,
                            "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Function MaHoa(vanBanGoc As String) As String
        Try
            Dim keyBytes = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(KhoaBiMat)) ' AES-256 key
            Using aes As Aes = Aes.Create()
                aes.Key = keyBytes
                aes.Mode = CipherMode.CBC
                aes.Padding = PaddingMode.PKCS7
                aes.GenerateIV()
                Dim iv = aes.IV
                Dim encryptor = aes.CreateEncryptor()
                Dim plainBytes = Encoding.UTF8.GetBytes(vanBanGoc)
                Dim cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length)
                ' Nối IV + dữ liệu mã hóa và mã hóa Base64
                Dim combinedBytes(iv.Length + cipherBytes.Length - 1) As Byte
                Buffer.BlockCopy(iv, 0, combinedBytes, 0, iv.Length)
                Buffer.BlockCopy(cipherBytes, 0, combinedBytes, iv.Length, cipherBytes.Length)

                Return Convert.ToBase64String(combinedBytes)
            End Using
        Catch ex As Exception
            Return ""
        End Try
    End Function
    ''' <summary>
    ''' Giải mã chuỗi đã mã hóa bằng AES-256
    ''' </summary>
    Public Function GiaiMa(chuoiDaMaHoa As String) As String
        Try
            Dim keyBytes = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(KhoaBiMat))
            Dim fullBytes = Convert.FromBase64String(chuoiDaMaHoa)

            Dim iv(15) As Byte ' 16 bytes
            Buffer.BlockCopy(fullBytes, 0, iv, 0, iv.Length)

            Dim cipherBytes(fullBytes.Length - iv.Length - 1) As Byte
            Buffer.BlockCopy(fullBytes, iv.Length, cipherBytes, 0, cipherBytes.Length)

            Using aes As Aes = Aes.Create()
                aes.Key = keyBytes
                aes.IV = iv
                aes.Mode = CipherMode.CBC
                aes.Padding = PaddingMode.PKCS7
                Dim decryptor = aes.CreateDecryptor()
                Dim plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length)
                Return Encoding.UTF8.GetString(plainBytes)
            End Using
        Catch ex As Exception
            Return ""
        End Try
    End Function
    'Public Sub LamMoiLabel(label As Label, Optional delayMilliseconds As Integer = 3000)
    '    Dim xoaTimer As New Timer With {.Interval = delayMilliseconds}
    '    AddHandler xoaTimer.Tick,
    '        Sub()
    '            label.Text = ""
    '            xoaTimer.Stop()
    '            xoaTimer.Dispose()
    '        End Sub
    '    xoaTimer.Start()
    'End Sub

    Private ReadOnly _labelCts As New Dictionary(Of Label, CancellationTokenSource)
    Private ReadOnly _lockObj As New Object()

    Public Async Sub LamMoiLabel(label As Label, Optional delayMilliseconds As Integer = 3000)
        Await LamMoiLabelAsync(label, delayMilliseconds)
    End Sub
    Public Async Function LamMoiLabelAsync(label As Label, Optional delayMilliseconds As Integer = 3000) As Task
        If label Is Nothing OrElse label.IsDisposed Then Return

        Dim cts As CancellationTokenSource = Nothing
        SyncLock _lockObj
            If _labelCts.ContainsKey(label) Then
                Try
                    _labelCts(label).Cancel()
                    _labelCts(label).Dispose()
                Catch
                End Try
                _labelCts.Remove(label)
            End If
            cts = New CancellationTokenSource()
            _labelCts(label) = cts
        End SyncLock

        Try
            Await Task.Delay(Math.Max(0, delayMilliseconds), cts.Token)
            If label Is Nothing OrElse label.IsDisposed Then Return
            If label.InvokeRequired Then
                label.Invoke(Sub() label.Text = "")
            Else
                label.Text = ""
            End If
        Catch ex As OperationCanceledException
            ' bình thường khi reset
        Finally
            SyncLock _lockObj
                If _labelCts.ContainsKey(label) Then
                    Try
                        _labelCts(label).Dispose()
                    Catch
                    End Try
                    _labelCts.Remove(label)
                End If
            End SyncLock
        End Try
    End Function

    Public Sub CancelLamMoiLabel(label As Label)
        If label Is Nothing Then Return
        SyncLock _lockObj
            If _labelCts.ContainsKey(label) Then
                Try
                    _labelCts(label).Cancel()
                    _labelCts(label).Dispose()
                Catch
                End Try
                _labelCts.Remove(label)
            End If
        End SyncLock
    End Sub


    Private Sub SetFont(runFonts As RunFonts, fontName As String)
        runFonts.Ascii = fontName
        runFonts.HighAnsi = fontName
        runFonts.EastAsia = fontName
        runFonts.ComplexScript = fontName
    End Sub
    Public Sub DatConTroBenPhai(tb As TextBox)
        If tb IsNot Nothing Then
            tb.Focus()
            tb.SelectionStart = tb.Text.Length
            tb.SelectionLength = 0
        End If
    End Sub
    ' Cache Autocomplete collections
    Private _acsDiaChi As AutoCompleteStringCollection
    Private _acsKinhGui As AutoCompleteStringCollection
    Private _acsQuanHeGiaDinhCuaMeoCam As AutoCompleteStringCollection
    Private _acsDanTocCuaMeoCam As AutoCompleteStringCollection
    ' --- Bind cho nhiều ComboBox ---
    'LOAD CHO FORM 3 CỦA MÈO CAM
    Private ReadOnly _dsDiaChi As String() = {
        "Tp. Cần Thơ", "Tp. Đà Nẵng", "Tp. Hà Nội", "Tp. Hải Phòng", "Tp. Hồ Chí Minh", "Tp. Huế",
        "An Giang", "Bắc Ninh", "Bạc Liêu", "Cà Mau", "Cao Bằng", "Đắk Lắk", "Điện Biên",
        "Đồng Nai", "Đồng Tháp", "Gia Lai", "Hà Tĩnh", "Hưng Yên", "Khánh Hòa", "Lai Châu",
        "Lâm Đồng", "Lạng Sơn", "Lào Cai", "Nghệ An", "Ninh Bình", "Phú Thọ", "Quảng Ngãi",
        "Quảng Ninh", "Quảng Trị", "Sơn La", "Tây Ninh", "Thái Nguyên", "Thanh Hóa",
        "Tuyên Quang", "Vĩnh Long"
    }
    ' --- Danh sách cho ComboBox KinhGui (đầy đủ) ---
    Private ReadOnly _dsKinhGui As String() = {
        "Thành phố Cần Thơ", "Thành phố Đà Nẵng", "Thành phố Hà Nội", "Thành phố Hải Phòng", "Thành phố Hồ Chí Minh", "Thành phố Huế",
        "Tỉnh An Giang", "Tỉnh Bắc Ninh", "Tỉnh Bạc Liêu", "Tỉnh Cà Mau", "Tỉnh Cao Bằng", "Tỉnh Đắk Lắk", "Tỉnh Điện Biên",
        "Tỉnh Đồng Nai", "Tỉnh Đồng Tháp", "Tỉnh Gia Lai", "Tỉnh Hà Tĩnh", "Tỉnh Hưng Yên", "Tỉnh Khánh Hòa", "Tỉnh Lai Châu",
        "Tỉnh Lâm Đồng", "Tỉnh Lạng Sơn", "Tỉnh Lào Cai", "Tỉnh Nghệ An", "Tỉnh Ninh Bình", "Tỉnh Phú Thọ", "Tỉnh Quảng Ngãi",
        "Tỉnh Quảng Ninh", "Tỉnh Quảng Trị", "Tỉnh Sơn La", "Tỉnh Tây Ninh", "Tỉnh Thái Nguyên", "Tỉnh Thanh Hóa",
        "Tỉnh Tuyên Quang", "Tỉnh Vĩnh Long"
    }

    Private ReadOnly _dsQuanHeGiaDinhCuaMeoCam As String() = {
    "Bản thân", "Cha", "Mẹ", "Anh", "Chị", "Em", "Ông nội", "Bà nội", "Ông ngoại", "Bà ngoại",
    "Vợ", "Cha vợ", "Mẹ vợ", "Em vợ", "Anh vợ", "Chị vợ", "Ông ngoại vợ", "Bà ngoại vợ",
    "Ông nội vợ", "Bà nội vợ", "Chồng", "Cha chồng", "Mẹ chồng", "Em chồng", "Anh chồng",
    "Chị chồng", "Ông ngoại chồng", "Bà ngoại chồng", "Ông nội chồng", "Bà nội chồng", "Khác"}
    Private ReadOnly _dsDanTocCuaMeoCam As String() = {
    "Kinh", "Ba Na", "Bố Y", "Brâu", "Cơ Ho", "Cơ Tu", "Chăm", "Chứt", "Cống",
    "Co", "Cờ Lao", "Dao", "Ê Đê", "Giáy", "Giẻ Triêng", "H'Mông", "Hrê",
    "Kháng", "Khmer", "K'Ho", "La Chí", "La Ha", "La Hủ", "Lô Lô", "Lự",
    "Mạ", "Mảng", "Mèo", "M'Nông", "Mường", "Ngái", "Nùng", "Pà Thẻn",
    "Phù Lá", "Pu Péo", "Raglay", "Rơ Măm", "Si La", "Sán Chay", "Sán Dìu",
    "Tà Ôi", "Thái", "Tày", "Xinh Mun", "Xơ Đăng", "X'Tiêng", "Ơ Đu"
}
    Public Sub BindKinhGui(ParamArray cmbs() As ComboBox)
        For Each cmb In cmbs
            BindCombo(cmb, _dsKinhGui, _acsKinhGui)
        Next
    End Sub
    Public Sub BindDiaChi(ParamArray cmbs() As ComboBox)
        For Each cmb In cmbs
            BindCombo(cmb, _dsDiaChi, _acsDiaChi)
        Next
    End Sub
    Private Sub BindCombo(cmb As ComboBox, data As String(), ByRef cache As AutoCompleteStringCollection)
        If cmb Is Nothing Then Return

        cmb.BeginUpdate()
        Try
            With cmb
                .DropDownStyle = ComboBoxStyle.DropDown
                .IntegralHeight = False
                .MaxDropDownItems = 12
                .Items.Clear()
                .Items.AddRange(data)

                If cache Is Nothing Then
                    cache = New AutoCompleteStringCollection()
                    cache.AddRange(data)
                End If

                .AutoCompleteMode = AutoCompleteMode.SuggestAppend
                .AutoCompleteSource = AutoCompleteSource.CustomSource
                .AutoCompleteCustomSource = cache
            End With
        Finally
            cmb.EndUpdate()
        End Try
    End Sub
    Public Sub BindQuanHeGiaDinhCuaMeoCam(ParamArray cmbs() As ComboBox)
        For Each cmb In cmbs
            BindCombo(cmb, _dsQuanHeGiaDinhCuaMeoCam, _acsQuanHeGiaDinhCuaMeoCam)
        Next
    End Sub
    Public Sub BindDanTocCuaMeoCam(ParamArray cmbs() As ComboBox)
        For Each cmb In cmbs
            BindCombo(cmb, _dsDanTocCuaMeoCam, _acsDanTocCuaMeoCam)
        Next
    End Sub

    Public Sub ThongTinPhanMem()
        ' --- Lấy số ngày và thời gian cài đặt ---
        Dim soNgay As Integer = DemSoNgayCaiDat()
        Dim thoiGian As String = TinhKhoangThoiGian()
        ' --- Nội dung hiển thị ---
        Dim lines As String() = {
        "• Ngày bắt đầu viết: 09/10/2025",
        "• Ngày vá lỗi: 09/10/2025",
        "• Ngôn ngữ: Visual Basic (VB.NET) .NET Framework 8",
        "• Môi trường phát triển (IDE): Visual Studio 2022",
        "• Hỗ trợ: Windows 7 / 8 / 10 / 11",
        "• Tính năng: Lưu trữ, thống kế công văn đi và công văn đến",
        "",
        "⚠️ Lưu ý:",
        "- Dù có nhiều cố gắng hoàn thiện trên nhiều PC khác nhau,",
        "- Nhưng có thể vẫn còn thiếu sót hoặc chưa tối ưu.",
        "- Rất mong nhận được góp ý để hoàn chỉnh hơn.",
        "- Yêu cầu PC: Cài đặt .NET 8 Desktop Runtime (Windows).",
        "",
        "👉 Thoát khẩn cấp: Phím ESC",
        "",
        "👉 Cập nhật phần mềm:",
        "Phần mềm được cập nhật thường xuyên bao gồm vá lỗi, tối ưu hiệu suất, thêm nhiều tính năng hữu ích cho người dùng.",
        "",
            "",
         "🎖 Thời gian cài đặt phần mềm:",
        "Tổng: " & thoiGian & " (≈ " & soNgay & " ngày)"
    }
        Dim noiDung As String = String.Join(Environment.NewLine, lines)
        MessageBox.Show(noiDung, "✨ Thông tin phần mềm",
                    MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
    ' 📌 Hàm khởi tạo ngày cài đặt (chỉ tạo 1 lần duy nhất)
    Public Sub KhoiTaoNgayCaiDat()
        Try
            ' Nếu chưa lưu trong My.Settings thì gán ngày hiện tại
            If String.IsNullOrEmpty(My.Settings.NgayCaiDat) Then
                My.Settings.NgayCaiDat = DateTime.Now.ToString("yyyy-MM-dd")
                My.Settings.Save()
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi khi khởi tạo ngày cài đặt: " & ex.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' 📌 Hàm tính số ngày kể từ ngày cài đặt
    Public Function DemSoNgayCaiDat() As Integer
        Try
            Dim ngayCai As DateTime
            If DateTime.TryParse(My.Settings.NgayCaiDat, ngayCai) Then
                Return (DateTime.Now.Date - ngayCai.Date).Days
            Else
                Return 0
            End If
        Catch
            Return 0
        End Try
    End Function

    ' 📌 Hàm chuyển đổi số ngày thành "X năm Y tháng Z ngày"
    Public Function TinhKhoangThoiGian() As String
        Try
            Dim ngayCai As DateTime
            If Not DateTime.TryParse(My.Settings.NgayCaiDat, ngayCai) Then
                Return "Mới cài đặt hôm nay"
            End If
            Dim ngayHienTai As DateTime = DateTime.Now
            Dim nam As Integer = ngayHienTai.Year - ngayCai.Year
            Dim thang As Integer = ngayHienTai.Month - ngayCai.Month
            Dim ngay As Integer = ngayHienTai.Day - ngayCai.Day
            ' Điều chỉnh khi ngày âm
            If ngay < 0 Then
                thang -= 1
                Dim thangTruoc = ngayHienTai.AddMonths(-1)
                ngay += DateTime.DaysInMonth(thangTruoc.Year, thangTruoc.Month)
            End If
            ' Điều chỉnh khi tháng âm
            If thang < 0 Then
                nam -= 1
                thang += 12
            End If
            Dim ketQua As String = ""
            If nam > 0 Then ketQua &= nam & " năm "
            If thang > 0 Then ketQua &= thang & " tháng "
            If ngay > 0 Then ketQua &= ngay & " ngày"

            If String.IsNullOrWhiteSpace(ketQua) Then
                ketQua = "Mới cài đặt hôm nay"
            End If
            Return ketQua.Trim()
        Catch
            Return "Không xác định"
        End Try
    End Function

    Public Sub EnableDoubleBuffering(ctrl As System.Windows.Forms.Control)
        Try
            ctrl.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance Or BindingFlags.NonPublic).SetValue(ctrl, True, Nothing)
        Catch ex As Exception
            ' ignore if not available
        End Try
    End Sub

    <System.Runtime.CompilerServices.Extension()>
    Public Sub InvokeIfRequired(ctrl As System.Windows.Forms.Control, action As Action)
        If ctrl Is Nothing Then Return
        If ctrl.InvokeRequired Then
            ctrl.BeginInvoke(action)
        Else
            action()
        End If
    End Sub
    ' Lưu placeholder cho từng control
    Private placeholderMap As New Dictionary(Of System.Windows.Forms.Control, String)()
    ' Ghi nhớ control đã được gắn handler để tránh gắn nhiều lần
    Private handlerAdded As New HashSet(Of System.Windows.Forms.Control)()
    ' Helper chung: thiết lập placeholder ban đầu & gắn handler (TextBox chuẩn)
    Public Sub GoiYTextboxmo(txt As System.Windows.Forms.TextBox, goiY As String)
        ApplyPlaceholder(txt, goiY)
    End Sub
    ' Helper chung: thiết lập placeholder ban đầu & gắn handler (Krypton.Toolkit)
    Public Sub GoiYTextboxmo(txt As KryptonTextBox, goiY As String)
        ' KryptonTextBox kế thừa Control/TextBoxBase nên dùng chung handlers
        ApplyPlaceholder(txt, goiY)
    End Sub
    ' Hàm nội bộ dùng chung để tránh duplicated code
    Private Sub ApplyPlaceholder(ctrl As System.Windows.Forms.Control, goiY As String)
        If ctrl Is Nothing Then Return

        ' Lưu placeholder text
        If placeholderMap.ContainsKey(ctrl) Then
            placeholderMap(ctrl) = goiY
        Else
            placeholderMap.Add(ctrl, goiY)
        End If
        ' Cài đặt ban đầu
        ctrl.Text = goiY
        ctrl.ForeColor = System.Drawing.Color.LightGray
        ' Nếu chưa thêm handlers cho control này thì gắn 1 lần
        If Not handlerAdded.Contains(ctrl) Then
            ' Enter / Leave cho keyboard & tab
            AddHandler ctrl.Enter, AddressOf Placeholder_Enter
            AddHandler ctrl.Leave, AddressOf Placeholder_Leave
            ' MouseDown để xử lý click chuột (xóa ngay khi click vào placeholder)
            AddHandler ctrl.MouseDown, AddressOf Placeholder_MouseDown

            handlerAdded.Add(ctrl)
        End If
    End Sub

    ' -------------------
    ' Khi Enter (focus bằng Tab hoặc chương trình)
    Private Sub Placeholder_Enter(sender As Object, e As EventArgs)
        Dim ctrl = TryCast(sender, System.Windows.Forms.Control)
        If ctrl Is Nothing Then Return

        Dim ph As String = Nothing
        If placeholderMap.TryGetValue(ctrl, ph) Then
            If ctrl.Text = ph AndAlso ctrl.ForeColor = System.Drawing.Color.LightGray Then
                ctrl.Text = ""
                ctrl.ForeColor = System.Drawing.Color.Black

                ' Đặt caret ở đầu nếu control là TextBoxBase (TextBox, RichTextBox, KryptonTextBox...)
                Dim tb = TryCast(ctrl, TextBoxBase)
                If tb IsNot Nothing Then
                    tb.SelectionStart = 0
                End If
            End If
        End If
    End Sub

    ' Khi Leave (mất focus)
    Private Sub Placeholder_Leave(sender As Object, e As EventArgs)
        Dim ctrl = TryCast(sender, System.Windows.Forms.Control)
        If ctrl Is Nothing Then Return

        Dim ph As String = Nothing
        If placeholderMap.TryGetValue(ctrl, ph) Then
            If String.IsNullOrWhiteSpace(ctrl.Text) Then
                ctrl.Text = ph
                ctrl.ForeColor = System.Drawing.Color.LightGray
            End If
        End If
    End Sub

    ' Khi click chuột vào control — xử lý ngay để tránh caret rơi vào giữa placeholder
    Private Sub Placeholder_MouseDown(sender As Object, e As MouseEventArgs)
        Dim ctrl = TryCast(sender, System.Windows.Forms.Control)
        If ctrl Is Nothing Then Return

        Dim ph As String = Nothing
        If placeholderMap.TryGetValue(ctrl, ph) Then
            If ctrl.Text = ph AndAlso ctrl.ForeColor = System.Drawing.Color.LightGray Then
                ' Xóa ngay khi click (trước khi focus để tránh caret nằm giữa placeholder)
                ctrl.Text = ""
                ctrl.ForeColor = System.Drawing.Color.Black

                ' Sau đó đảm bảo control được focus và caret ở đầu
                ctrl.Focus()
                Dim tb = TryCast(ctrl, TextBoxBase)
                If tb IsNot Nothing Then
                    tb.SelectionStart = 0
                End If
            End If
        End If
    End Sub


    ' Hàm trả về danh sách ký hiệu đã giải mã (dùng cho ComboBox)
    Public Function GetDanhSachKyHieu() As List(Of String)
        Dim list As New List(Of String)

        Using conn As New SQLiteConnection(connectionString4)
            conn.Open()
            Dim cmd As New SQLiteCommand("SELECT TenKyHieu FROM DanhSachKyHieu ORDER BY ID", conn)
            Using reader = cmd.ExecuteReader()
                While reader.Read()
                    Dim ten As String = GiaiMa(reader("TenKyHieu").ToString())
                    list.Add(ten)
                End While
            End Using
        End Using

        Return list
    End Function

    Public Sub FormatTextBoxKrypton(txt As KryptonTextBox,
                                    Optional borderRadius As Integer = 10,
                                    Optional borderColor As System.Drawing.Color = Nothing,
                                    Optional borderWidth As Integer = 1,
                                    Optional backColor As System.Drawing.Color = Nothing,
                                    Optional foreColor As System.Drawing.Color = Nothing,
                                    Optional font As System.Drawing.Font = Nothing)

        ' Mặc định màu nếu không truyền
        If borderColor = Nothing Then borderColor = System.Drawing.Color.Gray
        If backColor = Nothing Then backColor = System.Drawing.Color.White
        If foreColor = Nothing Then foreColor = System.Drawing.Color.Black
        If font Is Nothing Then font = New System.Drawing.Font("Segoe UI", 10)

        ' Thiết lập style
        txt.StateCommon.Border.Color1 = borderColor
        txt.StateCommon.Border.Color2 = borderColor
        txt.StateCommon.Border.DrawBorders = PaletteDrawBorders.All
        txt.StateCommon.Border.Rounding = borderRadius
        txt.StateCommon.Border.Width = borderWidth
        txt.StateCommon.Content.Color1 = foreColor
        txt.StateCommon.Content.Font = font
        txt.StateCommon.Back.Color1 = backColor
    End Sub
    ''' <summary>
    ''' Định dạng nhiều KryptonTextBox cùng lúc
    ''' </summary>
    ''' <param name="textboxes">Danh sách TextBox</param>
    Public Sub FormatTextBoxesKrypton(ParamArray textboxes() As KryptonTextBox)
        For Each txt As KryptonTextBox In textboxes
            FormatTextBoxKrypton(txt)
        Next
    End Sub
End Module




