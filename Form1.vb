Imports System.Data.SQLite
Imports System.IO
Imports System.Threading
Imports System.Threading.Tasks
Imports Krypton.Toolkit
Imports OpenXmlPowerTools

Public Class Form1
    Private ReadOnly connectionString1 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL1 & ";Version=3;"
    Private ReadOnly connectionString4 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL4 & ";Version=3;"

    Private Const MAX_SAI As Integer = 5
    Private dangNhapSaiCount As Integer = 0
    Public MeoCamYeuCauTuDongDangNhap As Boolean = False
    Public TaiKhoanRAM As String = ""
    Public MatKhauRAM As String = ""
    Private clickCount_PictureBox3 As Integer = 0
    Private daVuotQuaSoLan As Boolean = False
    Public Sub New()
        InitializeComponent()
        Me.StartPosition = FormStartPosition.CenterScreen
    End Sub
    Private Async Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Module_DuongDanGPS.KiemTraVaKhoiTaoCSDL()
        Module_DuongDanGPS.KhoiPhucDuLieuLanDau()
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.AcceptButton = Btn_DangNhap
        Me.KeyPreview = True
        Dim fixedHeight As Integer = Text_Admin.Height + 7
        LinkLabel1_DangKyTaiKhoanMoi.Visible = My.Settings.DangKyUserLanDau
        Text_Password.UseSystemPasswordChar = True
        FormatTextBoxKrypton(Text_Password, borderRadius:=12, borderColor:=Color.DodgerBlue)
        FormatTextBoxKrypton(Text_Admin, borderRadius:=12, borderColor:=Color.Green)
        ' Hoặc định dạng nhiều textbox cùng lúc
        FormatTextBoxesKrypton(Text_Password, Text_Admin)
        Await Task.Delay(100)
        ' Focus password để người dùng tiện nhập
        Text_Password.Select()
        Text_Password.Focus()
        clickCount_PictureBox3 = 0
        daVuotQuaSoLan = False
    End Sub
    Private Async Sub Form1_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Await KhoiDongVaNapTaiKhoan()
        GanThongTinTaiKhoan()
        If MeoCamYeuCauTuDongDangNhap Then
            Await Task.Delay(100)
            Btn_DangNhap.PerformClick()
            MeoCamYeuCauTuDongDangNhap = False
        End If
        Await Task.Delay(200)
        clickCount_PictureBox3 = 0
        clickTimer.Reset()
        Module_TuongThich.KhoiTaoNgayCaiDat()
        ' Định dạng từng textbox riêng lẻ
    End Sub
    Private Async Function KhoiDongVaNapTaiKhoan() As Task
        Try
            ' đảm bảo CSDL và bảo vệ đã được gọi (an toàn gọi lại nhẹ)
            Module_DuongDanGPS.KiemTraVaKhoiTaoCSDL()
            Await DocTaiKhoanTuCSDL_VaoRAM_Async()
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi khởi động: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Private Async Function DocTaiKhoanTuCSDL_VaoRAM_Async() As Task
        Try
            Using conn As New SQLiteConnection(connectionString1)
                Await conn.OpenAsync()
                Dim sql As String = "SELECT TenTaiKhoan, MatKhau FROM Admin WHERE ID = 1"
                Using cmd As New SQLiteCommand(sql, conn)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        If Await reader.ReadAsync() Then
                            TaiKhoanRAM = reader("TenTaiKhoan").ToString()
                            MatKhauRAM = GiaiMa(reader("MatKhau").ToString())
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("❌ Không thể đọc dữ liệu tài khoản: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Public Sub LoadTaiKhoanTuCSDL()
        Try
            Using conn As New SQLiteConnection(connectionString1)
                conn.Open()
                Dim sql As String = "SELECT TenTaiKhoan, MatKhau FROM Admin WHERE ID = 1"
                Using cmd As New SQLiteCommand(sql, conn)
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            TaiKhoanRAM = reader("TenTaiKhoan").ToString()
                            MatKhauRAM = GiaiMa(reader("MatKhau").ToString())
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Me.Invoke(Sub()
                          MessageBox.Show("❌ Không thể đọc dữ liệu tài khoản: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                      End Sub)
        End Try
    End Sub
    Private Sub GanThongTinTaiKhoan()
        Text_Admin.Text = TaiKhoanRAM
        If MeoCamYeuCauTuDongDangNhap Then
            Text_Password.Text = MatKhauRAM
        Else
            Text_Password.Clear()
        End If
        Btn_DangNhap.Enabled = True
    End Sub
    'Private Sub Btn_DangNhap_Click(sender As Object, e As EventArgs) Handles Btn_DangNhap.Click
    '    Dim user = Text_Admin.Text.Trim
    '    Dim pass = Text_Password.Text.Trim

    '    If String.IsNullOrWhiteSpace(user) OrElse String.IsNullOrWhiteSpace(pass) Then
    '        MessageBox.Show("⚠️ Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '        Exit Sub
    '    End If
    '    ' Mật khẩu gốc cho debug (giữ như bạn đã thiết kế)
    '    If user.Equals("Admin", StringComparison.OrdinalIgnoreCase) AndAlso pass = "DOI_MAT_KHAU_QUAN_TRI" Then
    '        LuuThongTinDangNhap(user)
    '        GhiNhatKy(MaHoa("Admin"), "Đăng nhập hệ thống bằng quyền cao nhất - Admin", "Thành công!")
    '        Exit Sub
    '    End If
    '    If Not File.Exists(DuongDanCSDL2) Then
    '        MessageBox.Show("⚠️ Không tìm thấy CSDL hệ thống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '        TangVaXuLySaiDangNhap()
    '        Exit Sub
    '    End If
    '    If user = TaiKhoanRAM AndAlso pass = MatKhauRAM Then
    '        LuuThongTinDangNhap(user)
    '        GhiNhatKy(MaHoa(TaiKhoanRAM), "Đăng nhập hệ thống", "Thành công!")
    '    Else
    '        TangVaXuLySaiDangNhap()
    '        GhiNhatKy(MaHoa(TaiKhoanRAM), "Đăng nhập hệ thống", "Đăng nhập thất bại")
    '    End If
    'End Sub
    Private Sub LuuThongTinDangNhap(tenTaiKhoan As String)
        Try
            ' Lưu vào My.Settings
            My.Settings.TenTaiKhoanDangNhap = tenTaiKhoan
            My.Settings.Save()

            ' Lấy thời gian hiện tại
            Dim thoiGianHienTai As String = DateTime.Now.ToString("HH:mm, dd/MM/yyyy")

            ' Ghi vào CSDL4
            Using conn As New SQLiteConnection(connectionString4)
                conn.Open()

                ' Cập nhật thời gian đăng nhập cho ID = 1
                Dim cmdUpdate As New SQLiteCommand(
        "UPDATE Thongtin SET ThoiGianDangNhapLanCuoi = @ThoiGian WHERE ID = 1", conn)
                cmdUpdate.Parameters.AddWithValue("@ThoiGian", thoiGianHienTai)
                Dim rowsAffected As Integer = cmdUpdate.ExecuteNonQuery()

                ' Nếu chưa có bản ghi với ID = 1, chèn mới
                If rowsAffected = 0 Then
                    Dim cmdInsert As New SQLiteCommand(
            "INSERT INTO Thongtin (ID, TenTaiKhoan, ThoiGianDangNhapLanCuoi) VALUES (1, @TenTaiKhoan, @ThoiGian)", conn)
                    cmdInsert.Parameters.AddWithValue("@TenTaiKhoan", tenTaiKhoan)
                    cmdInsert.Parameters.AddWithValue("@ThoiGian", thoiGianHienTai)
                    cmdInsert.ExecuteNonQuery()
                End If
            End Using
            ' Mở form chính sau khi đăng nhập thành công
            OpenMainForm()

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi lưu thông tin đăng nhập: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TangVaXuLySaiDangNhap()
        dangNhapSaiCount += 1
        If dangNhapSaiCount >= MAX_SAI Then
            MessageBox.Show("🚫 Đồng chí đã nhập sai quá nhiều lần!", "Thoát", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Application.Exit()
        Else
            MessageBox.Show($"Sai tài khoản hoặc mật khẩu!{vbCrLf}Đồng chí còn {MAX_SAI - dangNhapSaiCount} lần đăng nhập trước khi hệ thống tự động đóng.", "Cảnh báo đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Text_Admin.Clear()
            Text_Password.Clear()
            Text_Admin.Focus()
        End If
    End Sub
    Private Sub OpenMainForm()
        Me.Hide()
        Dim frm As New Form3() With {
        .WindowState = FormWindowState.Maximized
    }
        frm.Show()
    End Sub
    Private Sub Btn_Thoat_Click(sender As Object, e As EventArgs) Handles Btn_Thoat.Click
        ThoatManhMe()
    End Sub
    Private Sub Check_Pass_CheckedChanged_1(sender As Object, e As EventArgs) Handles Check_Pass.CheckedChanged
        Text_Password.UseSystemPasswordChar = Not Check_Pass.Checked
        Check_Pass.ForeColor = If(Check_Pass.Checked, Color.Green, Color.Red)
    End Sub
    Private Sub LinkLabel1_DangKyTaiKhoanMoi_LinkClicked_1(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1_DangKyTaiKhoanMoi.LinkClicked
        Dim frm As New Form8
        If frm.ShowDialog = DialogResult.OK Then
            TaiKhoanRAM = frm.TaiKhoanMoi
            MatKhauRAM = frm.MatKhauMoi
            MeoCamYeuCauTuDongDangNhap = True
            ' Điền tài khoản và mật khẩu tự động
            Text_Admin.Text = TaiKhoanRAM
            Text_Password.Text = MatKhauRAM
            Btn_DangNhap.PerformClick
            ' Ẩn LinkLabel và lưu trạng thái vĩnh viễn
            LinkLabel1_DangKyTaiKhoanMoi.Visible = False
            My.Settings.DangKyUserLanDau = False
            My.Settings.Save
        End If
    End Sub
    Private Sub PictureBox2_Click_1(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Dim thongDiep = "**Tên tài khoản và mật khẩu người dùng** phần mềm định nghĩa là một chuỗi ký tự tùy ý (tối đa 50 ký tự)..."
        MessageBox.Show(thongDiep, "Định nghĩa về Tên tài khoản và mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        Dim phienBan = ""
        Try
            Using conn As New SQLiteConnection(connectionString1)
                conn.Open()
                Dim sql = "SELECT Code FROM MaLogic WHERE ID = 3"
                Using cmd As New SQLiteCommand(sql, conn)
                    Dim result = cmd.ExecuteScalar
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        phienBan = result.ToString.Trim
                    End If
                End Using
            End Using
        Catch ex As Exception
            phienBan = "(lỗi khi tải)"
        End Try
        Dim thongDiep = "Nếu có lỗi phát sinh, liên hệ em TrungKien - 0975 287973" & vbCrLf &
                               "Shared by TrungKien, Tay Ninh, July 31, 2025" & vbCrLf & vbCrLf &
                               "© Phiên bản: " & phienBan
        MessageBox.Show(thongDiep, "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
    ' Biến toàn cục
    Private clickTimer As New Stopwatch()
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Try
            Dim trangThai = My.Settings.GanTaiKhoanVaMatKhau?.Trim.ToUpper
            Dim soLanCanClick = My.Settings.SoLanNhapChuot
            If soLanCanClick < 1 Then soLanCanClick = 1
            ' Nếu tính năng ẩn tắt hoặc đã vượt → không làm gì
            If trangThai <> "ON" OrElse daVuotQuaSoLan Then Exit Sub
            ' Nếu lần click này cách lần trước quá 2 giây → reset đếm
            If clickTimer.IsRunning AndAlso clickTimer.ElapsedMilliseconds > 2000 Then
                clickCount_PictureBox3 = 0
            End If
            clickTimer.Restart()
            ' Tăng số lần click
            clickCount_PictureBox3 += 1
            If clickCount_PictureBox3 = soLanCanClick Then
                ' Đúng số lần → gán tài khoản và mật khẩu
                Using conn As New SQLiteConnection(connectionString1)
                    conn.Open()
                    Dim sql = "SELECT TenTaiKhoan, MatKhau FROM Admin WHERE ID = 1"
                    Using cmd As New SQLiteCommand(sql, conn)
                        Using reader = cmd.ExecuteReader
                            If reader.Read Then
                                TaiKhoanRAM = reader("TenTaiKhoan").ToString
                                MatKhauRAM = GiaiMa(reader("MatKhau").ToString)
                                Text_Admin.Text = TaiKhoanRAM
                                Text_Password.Text = MatKhauRAM
                            End If
                        End Using
                    End Using
                End Using
            ElseIf clickCount_PictureBox3 > soLanCanClick Then
                ' Vượt số lần → giữ rỗng và đánh dấu đã vượt
                Text_Admin.Clear()
                Text_Password.Clear()
                daVuotQuaSoLan = True
            End If
        Catch ex As Exception
            ' An toàn, không làm gì với người dùng
            Debug.Print("Lỗi PictureBox3_Click: " & ex.Message)
        End Try
    End Sub
    Private Sub LinkLabel_QuenMatKhau_LinkClicked_1(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel_QuenMatKhau.LinkClicked
        ' Kiểm tra xem Form19 đã mở chưa
        Dim frm As Form15 = Nothing
        For Each f As Form In Application.OpenForms
            If TypeOf f Is Form15 Then
                frm = DirectCast(f, Form15)
                Exit For
            End If
        Next
        If frm Is Nothing Then
            ' Nếu chưa mở, tạo mới và show
            frm = New Form15
            frm.Show()
        Else
            ' Nếu đã mở, đưa form lên trước
            frm.BringToFront()
            frm.WindowState = FormWindowState.Normal
        End If
    End Sub

    Private Sub Btn_DangNhap_Click(sender As Object, e As EventArgs) Handles Btn_DangNhap.Click
        VaoHeThong()   ' ← Mở form chính ngay lập tức
    End Sub

    Public Sub VaoHeThong()
        Dim f As New Form3
        f.WindowState = FormWindowState.Maximized
        f.Show()
        Me.Hide()
    End Sub

End Class
