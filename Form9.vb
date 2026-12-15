Imports System.Data.SQLite
Imports System.IO
Imports PhanMemQuanLyVanBan.My
Imports System.Windows.Forms

Public Class Form9
    Private ReadOnly connectionString1 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL1 & ";Version=3;"

    Private Const AdminSpecialUser As String = "Admin"
    Private Const AdminSpecialPass As String = "DOI_MAT_KHAU_QUAN_TRI" ' Bản công khai: đã thay mật khẩu thật

    Private soLanSai As Integer = 0
    Private soLanClick As Integer = 0
    Public TaiKhoanRAM As String = ""
    Public MatKhauRAM As String = ""

    Private Sub Form11_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        With Me
            .FormBorderStyle = FormBorderStyle.FixedSingle
            .MaximizeBox = False
            .StartPosition = FormStartPosition.CenterScreen
            .Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - .Width) \ 2,
                              (Screen.PrimaryScreen.WorkingArea.Height - .Height) \ 2)
            .AcceptButton = Btn_DangNhap
        End With
        ResetForm()
        FormatTextBoxKrypton(Text_Admin, borderRadius:=12, borderColor:=Color.DodgerBlue)
        FormatTextBoxKrypton(Text_Password, borderRadius:=12, borderColor:=Color.Green)
        FormatTextBoxesKrypton(Text_Admin, Text_Password)
        Dim h = Text_Admin.Height + 2
        For Each btn As Control In {Btn_DangNhap, Btn_Thoat}
            btn.Height = h
        Next
    End Sub

    Private Sub Form11_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        ResetForm()
    End Sub

    Private Sub Form11_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        e.Cancel = True
        Me.Hide()
    End Sub
    Private Sub Chex_HienMatKhau_CheckedChanged(sender As Object, e As EventArgs) Handles Chex_HienMatKhau.CheckedChanged
        Text_Password.UseSystemPasswordChar = Not Chex_HienMatKhau.Checked
        Chex_HienMatKhau.ForeColor = If(Chex_HienMatKhau.Checked, Color.Blue, Color.Red)
    End Sub

    Private Sub Btn_DangNhap_Click(sender As Object, e As EventArgs) Handles Btn_DangNhap.Click
        Dim ten = Text_Admin.Text.Trim
        Dim mk = Text_Password.Text.Trim

        If soLanSai >= 5 Then
            MessageBox.Show("❌ Đã vượt quá số lần đăng nhập cho phép.", "Bị chặn", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Application.Exit()
            Return
        End If

        If String.IsNullOrEmpty(ten) OrElse String.IsNullOrEmpty(mk) Then
            MessageBox.Show("⚠️ Vui lòng nhập đầy đủ tên và mật khẩu.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If ten = AdminSpecialUser AndAlso mk = AdminSpecialPass OrElse
           ten = TaiKhoanRAM AndAlso mk = MatKhauRAM OrElse
           ten = Settings.tenTaiKhoanNewRAM_Settings AndAlso mk = Settings.matKhauNewRAM_Settings OrElse
           KiemTraTaiKhoanTrongCSDL(ten, mk) Then
            MoChucNangSQLite()
            GhiNhatKy(MaHoa(TaiKhoanRAM), "Truy cập phần mềm quản lý cơ sở dữ liệu", "Thành công!")
        Else
            ThongBaoSaiMatKhau()
            GhiNhatKy(MaHoa(TaiKhoanRAM), "Truy cập phần mềm quản lý cơ sở dữ liệu", "Thất bại!")
        End If
    End Sub
    Private Function KiemTraTaiKhoanTrongCSDL(ten As String, mk As String) As Boolean
        Try
            Using conn As New SQLiteConnection(connectionString1)
                conn.Open()
                Dim sql = "SELECT TenTaiKhoan, MatKhau FROM Admin WHERE ID = 1"
                Using cmd As New SQLiteCommand(sql, conn)
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim tenCSDL = reader("TenTaiKhoan").ToString()
                            Dim mkGiaiMa = GiaiMa(reader("MatKhau").ToString())
                            Return ten = tenCSDL AndAlso mk = mkGiaiMa
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("⚠️ Lỗi kết nối CSDL: " & ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function
    Private Sub MoChucNangSQLite()
        Try
            Me.Hide()
            Module_AmThanh.PhatAmThanh()
            Dim pathApp As String = Path.Combine(ThuMucChinh, "DB Browser for SQLite.exe")
            If File.Exists(pathApp) Then
                Process.Start(pathApp)
            Else
                MessageBox.Show("❌ Không tìm thấy phần mềm hỗ trợ CSDL!", "Thiếu file", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi mở phần mềm: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ThongBaoSaiMatKhau()
        soLanSai += 1
        MessageBox.Show($"❌ Sai tên hoặc mật khẩu! Lần {soLanSai}/5", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Text_Password.Clear()
        Text_Password.Focus()

        If soLanSai >= 5 Then
            MessageBox.Show("🚪 Bạn đã nhập sai quá 5 lần. Ứng dụng sẽ đóng.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Application.Exit()
        End If
    End Sub
    Private Sub Btn_Thoat_Click(sender As Object, e As EventArgs) Handles Btn_Thoat.Click
        GhiNhatKy(MaHoa(TaiKhoanRAM), "Truy cập phần mềm quản lý cơ sở dữ liệu", "Hủy tiến trình!")
        Close()
    End Sub
    Private clickTimer As New Stopwatch()
    Private daVuotQuaSoLan As Boolean = False ' Thêm cờ trạng thái
    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        Try
            If Not String.Equals(Settings.GanTaiKhoanVaMatKhau?.Trim, "ON", StringComparison.OrdinalIgnoreCase) Then Return
            If daVuotQuaSoLan Then Return
            If clickTimer.IsRunning AndAlso clickTimer.ElapsedMilliseconds > 2000 Then
                soLanClick = 0
            End If
            clickTimer.Restart()
            soLanClick += 1
            Dim gioiHan = Math.Max(Settings.SoLanNhapChuot, 1)
            If soLanClick < gioiHan Then Return
            If soLanClick > gioiHan Then
                ResetForm()
                daVuotQuaSoLan = True
                Return
            End If

            ' 7️⃣ Đúng số lần → gán tài khoản và mật khẩu từ CSDL
            Using conn As New SQLiteConnection(connectionString1)
                conn.Open()

                Using cmd As New SQLiteCommand("SELECT TenTaiKhoan, MatKhau FROM Admin WHERE ID = 1", conn)
                    Using reader = cmd.ExecuteReader
                        If reader.Read Then
                            TaiKhoanRAM = reader("TenTaiKhoan").ToString
                            Dim mkMaHoa = reader("MatKhau").ToString
                            MatKhauRAM = If(String.IsNullOrEmpty(mkMaHoa), "", GiaiMa(mkMaHoa))

                            Text_Admin.Text = TaiKhoanRAM
                            Text_Password.Text = MatKhauRAM
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("Lỗi PictureBox3_Click: " & ex.Message)
        End Try
    End Sub

    Private Sub ResetForm()
        Text_Admin.Clear()
        Text_Password.Clear()
        Chex_HienMatKhau.Checked = False
        Text_Password.UseSystemPasswordChar = True
        Text_Admin.Focus()
        soLanClick = 0
        daVuotQuaSoLan = False
        clickTimer.Reset()
    End Sub
End Class
