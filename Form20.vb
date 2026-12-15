Imports System.Data.SQLite
Imports System.IO
Imports Krypton.Toolkit

Public Class Form20
    Public Event DaLuuThanhCong(idMoi As Integer, fileName As String)
    Private ReadOnly connectionString2 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL2 & ";Version=3;"
    Private ReadOnly connectionString4 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL4 & ";Version=3;"

    Private selectedPdfPath As String = String.Empty

    Private Sub Form20_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        With Me
            .FormBorderStyle = FormBorderStyle.FixedDialog
            .StartPosition = FormStartPosition.CenterScreen
            .MaximizeBox = False
            Dim sw = Screen.PrimaryScreen.WorkingArea.Width
            Dim sh = Screen.PrimaryScreen.WorkingArea.Height
            .Location = New Point((sw - .Width) \ 2, (sh - .Height) \ 2)
        End With

        KichHoatESC(Me)
        Me.KeyPreview = True
        Me.AcceptButton = KryptonButton1_LuuThongTin

        ' Con trỏ vào textbox chọn file PDF
        KryptonTextBox1_SoDen.ReadOnly = True

        Dim nextSoDen As Integer
        Using conn As New SQLiteConnection(connectionString2)
            conn.Open()
            Dim cmd As New SQLiteCommand("SELECT COUNT(*) FROM CongVanDen", conn)
            Dim soDong As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            nextSoDen = soDong + My.Settings.SoIDDauTienVanBanDen
        End Using
        NapNgayThangNam(Com_NgayDen, Com_ThangDen, Com_NamDen)
        NapNgayThangNam(Com_NgayNhan, Com_ThangNhan, Com_NamNhan)
        NapNgayThangNam(Com_NgayCuaVanBan, Com_ThangCuaVanBan, Com_NamCuaVanBan)

        Com_KyHieuVanBan.DataSource = Module_TuongThich.GetDanhSachKyHieu()
        Com_KyHieuVanBan.SelectedIndex = -1
        KryptonTextBox1_SoDen.Text = nextSoDen.ToString()
        KryptonTextBox2_SoVanBan.Focus()
    End Sub
    Private Sub NapNgayThangNam(cboNgay As ComboBox, cboThang As ComboBox, cboNam As ComboBox)
        Try
            ' 🔹 Lấy ngày hiện tại
            Dim today As Date = Date.Today
            Dim currentYear As Integer = today.Year
            Dim currentMonth As Integer = today.Month
            Dim currentDay As Integer = today.Day

            ' 🔹 Xóa dữ liệu cũ (nếu có)
            cboNgay.Items.Clear()
            cboThang.Items.Clear()
            cboNam.Items.Clear()

            ' 🔹 Thêm tháng (01 → 12)
            For m As Integer = 1 To 12
                cboThang.Items.Add(m.ToString("00"))
            Next

            ' 🔹 Tính tổng số ngày trong tháng hiện tại (theo năm thực tế, có nhuận)
            Dim daysInMonth As Integer = DateTime.DaysInMonth(currentYear, currentMonth)

            ' 🔹 Thêm ngày (01 → tùy theo tháng)
            For d As Integer = 1 To daysInMonth
                cboNgay.Items.Add(d.ToString("00"))
            Next

            ' 🔹 Thêm năm (10 năm trước → 5 năm sau)
            For y As Integer = currentYear - 10 To currentYear + 5
                cboNam.Items.Add(y.ToString())
            Next

            ' 🔹 Chọn giá trị hiện tại
            cboNgay.Text = currentDay.ToString("00")
            cboThang.Text = currentMonth.ToString("00")
            cboNam.Text = currentYear.ToString()

            ' 🔹 Khi người dùng đổi tháng hoặc năm, tự cập nhật lại số ngày
            AddHandler cboThang.SelectedIndexChanged, Sub()
                                                          CapNhatSoNgayTheoThangNam(cboNgay, cboThang, cboNam)
                                                      End Sub
            AddHandler cboNam.SelectedIndexChanged, Sub()
                                                        CapNhatSoNgayTheoThangNam(cboNgay, cboThang, cboNam)
                                                    End Sub

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi nạp ngày tháng năm: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub CapNhatSoNgayTheoThangNam(cboNgay As ComboBox, cboThang As ComboBox, cboNam As ComboBox)
        If cboThang.SelectedIndex = -1 OrElse cboNam.SelectedIndex = -1 Then Exit Sub

        Dim thang As Integer = Integer.Parse(cboThang.Text)
        Dim nam As Integer = Integer.Parse(cboNam.Text)
        Dim soNgayTrongThang As Integer = DateTime.DaysInMonth(nam, thang)

        Dim ngayHienTai As String = cboNgay.Text

        cboNgay.Items.Clear()
        For d As Integer = 1 To soNgayTrongThang
            cboNgay.Items.Add(d.ToString("00"))
        Next

        ' 🔹 Giữ lại ngày cũ nếu còn hợp lệ, ngược lại chọn 01
        If Integer.TryParse(ngayHienTai, Nothing) AndAlso Integer.Parse(ngayHienTai) <= soNgayTrongThang Then
            cboNgay.Text = ngayHienTai
        Else
            cboNgay.Text = "01"
        End If
    End Sub

    Private Sub KryptonButton1_LuuThongTin_Click(sender As Object, e As EventArgs) Handles KryptonButton1_LuuThongTin.Click
        Try
            KryptonTextBox1_SoDen.ReadOnly = True

            ' 🔹 Gom các control cần kiểm tra (textbox / combobox bắt buộc nhập)
            Dim danhSachKiemTra As (Control, String)() = {
            (Com_NgayDen, "Ngày đến"),
            (Com_ThangDen, "Tháng đến"),
            (Com_NamDen, "Năm đến"),
            (KryptonTextBox2_SoVanBan, "Số văn bản"),
            (Com_KyHieuVanBan, "Ký hiệu văn bản"),
            (Com_NgayCuaVanBan, "Ngày của văn bản"),
            (Com_ThangCuaVanBan, "Tháng của văn bản"),
            (Com_NamCuaVanBan, "Năm của văn bản"),
            (Com_NoiGuiVanBan, "Nơi gửi văn bản"),
            (Com_TheLoai, "Thể loại văn bản"),
            (RichTextBox1_VeViec, "Trích yếu nội dung"),
            (Com_NoiNhanHoacNguoiNhan, "Nơi nhận hoặc người nhận")
        }

            ' 🔹 Kiểm tra dữ liệu rỗng (chỉ các trường bắt buộc)
            For Each item In danhSachKiemTra
                If String.IsNullOrWhiteSpace(item.Item1.Text) Then
                    MessageBox.Show($"⚠️ Vui lòng nhập thông tin: {item.Item2}", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    item.Item1.Focus()
                    Exit Sub
                End If
            Next

            ' ✅ Lấy dữ liệu, xử lý trống an toàn (với các trường không bắt buộc)
            Dim ngayDen As String = MaHoa($"{Com_NgayDen.Text}/{Com_ThangDen.Text}/{Com_NamDen.Text}")
            Dim soVaKyHieuVanBan As String = MaHoa($"{KryptonTextBox2_SoVanBan.Text}/{Com_KyHieuVanBan.Text}")
            Dim ngayThangVanBan As String = MaHoa($"{Com_NgayCuaVanBan.Text}/{Com_ThangCuaVanBan.Text}/{Com_NamCuaVanBan.Text}")
            Dim noiGuiVanBan As String = MaHoa(Com_NoiGuiVanBan.Text.Trim())
            Dim theLoaiVanBan As String = MaHoa(Com_TheLoai.Text.Trim())
            Dim trichYeuNoiDung As String = MaHoa(RichTextBox1_VeViec.Text.Trim())

            Dim yKienChiDaoCuaLanhDaoRaw As String = KryptonTextBox1_YKienCuaLanhDao.Text.Trim()
            Dim yKienChiDaoCuaLanhDao As String = If(String.IsNullOrEmpty(yKienChiDaoCuaLanhDaoRaw), Nothing, MaHoa(yKienChiDaoCuaLanhDaoRaw))

            Dim donViNhanHoacNguoiNhan As String = MaHoa(Com_NoiNhanHoacNguoiNhan.Text.Trim())

            ' 🔹 3 combobox ngày nhận có thể trống
            Dim ngayNhanText As String = $"{Com_NgayNhan.Text}/{Com_ThangNhan.Text}/{Com_NamNhan.Text}".Replace("//", "/").Trim("/")
            Dim ngayNhan As String = If(String.IsNullOrWhiteSpace(ngayNhanText), MaHoa(""), MaHoa(ngayNhanText))

            Dim ghiChu As String = MaHoa(KryptonTextBox1_GhiChu.Text.Trim())

            ' ✅ Tính số đến tự động
            Dim soDenTuDong As Integer
            Using conn As New SQLiteConnection(connectionString2)
                conn.Open()

                Dim cmdCount As New SQLiteCommand("SELECT IFNULL(MAX(ID), 0) FROM CongVanDen", conn)
                Dim maxID As Integer = Convert.ToInt32(cmdCount.ExecuteScalar())
                soDenTuDong = maxID + My.Settings.SoIDDauTienVanBanDen + 1
                KryptonTextBox1_SoDen.Text = soDenTuDong.ToString()

                ' ✅ Câu lệnh INSERT an toàn
                Dim sql As String =
                "INSERT INTO CongVanDen (
                    NgayDen, SoDen, SoVaKyHieuVanBan, NgayThangVanBan,
                    NoiGuiVanBan, TheLoaiVanBan, TrichYeuNoiDung,
                    YKienChiDaoCuaLanhDao, DonViNhanHoacNguoiNhan,
                    NgayNhan, KyNhan, GhiChu
                 )
                 VALUES (
                    @NgayDen, @SoDen, @SoVaKyHieuVanBan, @NgayThangVanBan,
                    @NoiGuiVanBan, @TheLoaiVanBan, @TrichYeuNoiDung,
                    @YKienChiDaoCuaLanhDao, @DonViNhanHoacNguoiNhan,
                    @NgayNhan, '', @GhiChu
                 )"
                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@NgayDen", ngayDen)
                    cmd.Parameters.AddWithValue("@SoDen", MaHoa(soDenTuDong.ToString()))
                    cmd.Parameters.AddWithValue("@SoVaKyHieuVanBan", soVaKyHieuVanBan)
                    cmd.Parameters.AddWithValue("@NgayThangVanBan", ngayThangVanBan)
                    cmd.Parameters.AddWithValue("@NoiGuiVanBan", noiGuiVanBan)
                    cmd.Parameters.AddWithValue("@TheLoaiVanBan", theLoaiVanBan)
                    cmd.Parameters.AddWithValue("@TrichYeuNoiDung", trichYeuNoiDung)
                    cmd.Parameters.AddWithValue("@YKienChiDaoCuaLanhDao", If(yKienChiDaoCuaLanhDao, DBNull.Value))
                    cmd.Parameters.AddWithValue("@DonViNhanHoacNguoiNhan", donViNhanHoacNguoiNhan)
                    cmd.Parameters.AddWithValue("@NgayNhan", ngayNhan)
                    cmd.Parameters.AddWithValue("@GhiChu", ghiChu)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            ' ✅ Thông báo sau khi lưu thành công
            Label20_Thongbao.Text = "Lưu thành công!"
            Label20_Thongbao.ForeColor = Color.Green
            ' --- Gọi LoadData ở Form4 ---
            Dim f4 = Application.OpenForms.OfType(Of Form4)().FirstOrDefault()
            If f4 IsNot Nothing Then
                f4.LoadData()   ' có thể truyền page nếu muốn
            End If
            GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), $"Thêm công văn đến", "Hủy thêm công văn đến!")
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi lưu thông tin: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub KryptonButton1_LamSachForm_Click(sender As Object, e As EventArgs) Handles KryptonButton1_LamSachForm.Click
        Try
            ' Làm sạch tất cả các TextBox, ComboBox, RichTextBox
            For Each ctrl As Control In Me.Controls
                If TypeOf ctrl Is TextBox OrElse TypeOf ctrl Is KryptonTextBox Then
                    ctrl.Text = ""
                ElseIf TypeOf ctrl Is ComboBox OrElse TypeOf ctrl Is KryptonComboBox Then
                    ctrl.Text = ""
                ElseIf TypeOf ctrl Is RichTextBox Then
                    ctrl.Text = ""
                End If
            Next

            ' Làm sạch thủ công nếu có control nằm trong GroupBox, Panel,...
            For Each g As Control In Me.Controls
                If TypeOf g Is GroupBox OrElse TypeOf g Is Panel Then
                    For Each ctrl In g.Controls
                        If TypeOf ctrl Is TextBox OrElse TypeOf ctrl Is KryptonTextBox Then
                            ctrl.Text = ""
                        ElseIf TypeOf ctrl Is ComboBox OrElse TypeOf ctrl Is KryptonComboBox Then
                            ctrl.Text = ""
                        ElseIf TypeOf ctrl Is RichTextBox Then
                            ctrl.Text = ""
                        End If
                    Next
                End If
            Next

            MessageBox.Show("🧹 Biểu mẫu đã được làm mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Làm mới trang nhập công văn đến")

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi làm mới biểu mẫu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Function GetDanhSachKyHieu() As List(Of String)
        Dim result As New List(Of String)

        Using conn As New SQLiteConnection(connectionString4)
            conn.Open()
            Dim cmd As New SQLiteCommand("SELECT TenKyHieu FROM DanhSachKyHieu ORDER BY ID", conn)
            Using reader = cmd.ExecuteReader()
                While reader.Read()
                    ' Giải mã trước khi thêm vào danh sách
                    result.Add(GiaiMa(reader("TenKyHieu").ToString()))
                End While
            End Using
        End Using

        Return result
    End Function

End Class
