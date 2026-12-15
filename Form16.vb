Imports System.Data.SQLite
Imports System.IO
Imports PhanMemQuanLyVanBan.My
Imports System.Windows.Forms
Public Class Form16
    Private ReadOnly connectionString1 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL1 & ";Version=3;"
    Private Const AdminSpecialUser As String = "Admin"
    Private Const AdminSpecialPass As String = "DOI_MAT_KHAU_QUAN_TRI" ' Bản công khai: đã thay mật khẩu thật
    Private soLanSai As Integer = 0
    Public TaiKhoanRAM As String = AdminSpecialUser
    Public MatKhauRAM As String = AdminSpecialPass
    Private clickTimer As New Stopwatch()
    Private daVuotQuaSoLan As Boolean = False ' Thêm cờ trạng thái
    Private soLanClick As Integer = 0
    Private Sub Form20_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        With Me
            .FormBorderStyle = FormBorderStyle.FixedSingle
            .MaximizeBox = False
            .StartPosition = FormStartPosition.CenterScreen
            .Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - .Width) \ 2,
                              (Screen.PrimaryScreen.WorkingArea.Height - .Height) \ 2)
            .AcceptButton = Btn_DangNhap
        End With
        ResetForm()
        Dim h = Text_Admin.Height + 2
        For Each ctl As Control In {Btn_DangNhap, Btn_Thoat}
            ctl.Height = h
        Next
        FormatTextBoxKrypton(Text_Admin, borderRadius:=12, borderColor:=Color.DodgerBlue)
        FormatTextBoxKrypton(Text_Password, borderRadius:=12, borderColor:=Color.Green)
        FormatTextBoxesKrypton(Text_Admin, Text_Password)
        KichHoatESC(Me)
    End Sub
    Private Sub Btn_DangNhap_Click(sender As Object, e As EventArgs) Handles Btn_DangNhap.Click
        Dim taikhoancuameocam = Text_Admin.Text.Trim()
        Dim mk = Text_Password.Text.Trim()
        ' Chặn quá 5 lần sai
        If soLanSai >= 5 Then
            MessageBox.Show("❌ Đã vượt quá số lần đăng nhập cho phép.", "Bị chặn", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Return
        End If
        If String.IsNullOrEmpty(taikhoancuameocam) OrElse String.IsNullOrEmpty(mk) Then
            MessageBox.Show("⚠️ Vui lòng nhập đầy đủ tên và mật khẩu.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If (taikhoancuameocam = AdminSpecialUser AndAlso mk = AdminSpecialPass) OrElse
       (taikhoancuameocam = TaiKhoanRAM AndAlso mk = MatKhauRAM) OrElse
       KiemTraTaiKhoanTrongCSDL(taikhoancuameocam, mk) Then
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Else
            soLanSai += 1
            MessageBox.Show($"❌ Sai tên hoặc mật khẩu! Lần {soLanSai}/5", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Text_Password.Clear()
            Text_Password.Focus()

            If soLanSai >= 5 Then
                MessageBox.Show("🚪 Bạn đã nhập sai quá 5 lần. Tiến trình bị hủy.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
            End If
        End If
    End Sub
    Private Sub Btn_Thoat_Click(sender As Object, e As EventArgs) Handles Btn_Thoat.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
    Private Sub ResetForm()
        Text_Admin.Clear()
        Text_Password.Clear()
        Chex_HienMatKhau.Checked = False
        Text_Password.UseSystemPasswordChar = True
        Text_Admin.Focus()
        soLanSai = 0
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
    Private Sub Chex_HienMatKhau_CheckedChanged(sender As Object, e As EventArgs) Handles Chex_HienMatKhau.CheckedChanged
        Text_Password.UseSystemPasswordChar = Not Chex_HienMatKhau.Checked
        Chex_HienMatKhau.ForeColor = If(Chex_HienMatKhau.Checked, Color.Green, Color.Red)
    End Sub
    Private Sub PictureBox3_Click_1(sender As Object, e As EventArgs) Handles PictureBox3.Click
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
End Class
