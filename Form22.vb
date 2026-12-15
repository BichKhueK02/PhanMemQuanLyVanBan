Imports System.Data.SQLite

Public Class Form22

    Private ReadOnly connectionString3 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL3 & ";Version=3;"

    ' Sự kiện khi lưu thành công
    Public Event DaLuuThanhCong(idMoi As Integer, soVaKyHieu As String)

    Private Sub Form22_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Căn form giữa màn hình
        Dim sw = Screen.PrimaryScreen.WorkingArea.Width
        Dim sh = Screen.PrimaryScreen.WorkingArea.Height
        With Me
            .FormBorderStyle = FormBorderStyle.FixedDialog
            .StartPosition = FormStartPosition.CenterScreen
            .MaximizeBox = False
            .Location = New Point((sw - .Width) \ 2, (sh - .Height) \ 2)
        End With
    End Sub
    Private Sub Form22_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        KichHoatESC(Me)
        Me.KeyPreview = True
        Me.AcceptButton = KryptonButton1_LuuThongTin
        NapNgayThangNam(Com_NgayChuyen, Com_ThangChuyen, Com_NamChuyen)
        NapNgayThangNam(Com_NgayCuaVanBan, Com_ThangCuaVanBan, Com_NamCuaVanBan)
        Com_KyHieuVanBan.DataSource = Module_TuongThich.GetDanhSachKyHieu()
        Com_KyHieuVanBan.SelectedIndex = -1
        KryptonTextBox2_SoVanBan.Focus()
        ' 🔹 Lấy giá trị My.Settings + tổng số dòng trong CongVanDi
        Try
            Dim soIDBatDau As Integer = My.Settings.SoIDBatDauVanBanDi
            Dim tongDong As Integer = 0
            Using conn As New SQLiteConnection(connectionString3)
                conn.Open()
                Using cmd As New SQLiteCommand("SELECT COUNT(*) FROM CongVanDi", conn)
                    tongDong = Convert.ToInt32(cmd.ExecuteScalar())
                End Using
            End Using

            ' Gán trực tiếp vào TextBox
            KryptonTextBox2_SoVanBan.Text = (soIDBatDau + tongDong).ToString()

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi tính số hiệu văn bản: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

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
            ' ==========================
            ' 1️⃣ Chuẩn bị dữ liệu và mã hóa
            ' ==========================
            Dim soVaKyHieu As String = MaHoa($"{KryptonTextBox2_SoVanBan.Text.Trim()}/{Com_KyHieuVanBan.Text.Trim()}")
            Dim ngayThangVB As String = MaHoa($"{Com_NgayCuaVanBan.Text}/{Com_ThangCuaVanBan.Text}/{Com_NamCuaVanBan.Text}")
            ' Ghép thể loại và trích yếu vào 1 cột
            Dim theLoaiVaTrichYeu As String = MaHoa($"{Com_TheLoai.Text.Trim()} - {RichTextBox1_VeViec.Text.Trim()}")
            Dim noiNhanVB As String = MaHoa(Com_NoiNhanVanBan.Text.Trim())
            Dim donViSoanThao As String = MaHoa(Com_DonViChuTriSoanThao.Text.Trim())
            Dim soBanDongDau As String = MaHoa(Com_SoBanDongDau.Text.Trim())
            Dim ngayChuyen As String = MaHoa($"{Com_NgayChuyen.Text}/{Com_ThangChuyen.Text}/{Com_NamChuyen.Text}")
            Dim nguoiKy As Object = If(String.IsNullOrWhiteSpace(KryptonTextBox1_NguoiKy.Text),
                                       DBNull.Value,
                                       MaHoa(KryptonTextBox1_NguoiKy.Text.Trim()))
            Dim kyNhan As Object = DBNull.Value
            Dim ghiChu As String = MaHoa(KryptonTextBox1_GhiChu.Text.Trim())

            ' ==========================
            ' 2️⃣ SQL an toàn
            ' ==========================
            Dim sql As String =
                "INSERT INTO CongVanDi (" &
                "SoVaKyHieuVanBan, NgayThangVanBan, TheLoaiVanBan_TrichYeuNoiDung, " &
                "NoiNhanVanBan, DonViChuTriSoanThao, SoBanDongDau, NgayChuyen, NguoiKy, KyNhan, GhiChu) " &
                "VALUES (@SoVaKyHieuVanBan, @NgayThangVanBan, @TheLoaiVaTrichYeu, " &
                "@NoiNhanVanBan, @DonViChuTriSoanThao, @SoBanDongDau, @NgayChuyen, @NguoiKy, @KyNhan, @GhiChu);"

            ' ==========================
            ' 3️⃣ Thực thi SQL
            ' ==========================
            Using conn As New SQLiteConnection(connectionString3)
                conn.Open()
                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@SoVaKyHieuVanBan", soVaKyHieu)
                    cmd.Parameters.AddWithValue("@NgayThangVanBan", ngayThangVB)
                    cmd.Parameters.AddWithValue("@TheLoaiVaTrichYeu", theLoaiVaTrichYeu)
                    cmd.Parameters.AddWithValue("@NoiNhanVanBan", noiNhanVB)
                    cmd.Parameters.AddWithValue("@DonViChuTriSoanThao", donViSoanThao)
                    cmd.Parameters.AddWithValue("@SoBanDongDau", soBanDongDau)
                    cmd.Parameters.AddWithValue("@NgayChuyen", ngayChuyen)
                    cmd.Parameters.AddWithValue("@NguoiKy", nguoiKy)
                    cmd.Parameters.AddWithValue("@KyNhan", kyNhan)
                    cmd.Parameters.AddWithValue("@GhiChu", ghiChu)

                    cmd.ExecuteNonQuery()
                End Using

                ' Lấy ID mới vừa tạo
                Dim idMoi As Integer
                Using cmd2 As New SQLiteCommand("SELECT last_insert_rowid()", conn)
                    idMoi = Convert.ToInt32(cmd2.ExecuteScalar())
                End Using

                ' Phát ra sự kiện nếu cần
                RaiseEvent DaLuuThanhCong(idMoi, soVaKyHieu)
            End Using

            ' ==========================
            ' 4️⃣ Thông báo
            ' ==========================
            Label20_Thongbao.ForeColor = Color.Green
            Label20_Thongbao.Text = "Lưu thành công vào cơ sở dữ liệu."

        Catch ex As Exception
            Label20_Thongbao.ForeColor = Color.Red
            Label20_Thongbao.Text = "❌ Lỗi khi lưu dữ liệu: " & ex.Message
        End Try
    End Sub

End Class
