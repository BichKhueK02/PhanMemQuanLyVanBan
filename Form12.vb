Imports System.Data.SQLite
Public Class Form12
    Private ReadOnly connectionString1 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL1 & ";Version=3;"
    Private Const taiKhoanBiMat As String = "Admin"
    Private Const matKhauBiMat As String = "DOI_MAT_KHAU_QUAN_TRI" ' Bản công khai: đã thay mật khẩu thật
    Private soLanSai As Integer = 0
    Private clickCount_PictureBox3 As Integer = 0
    Private daVuotQuaSoLan As Boolean = False
    Private clickTimer As New Stopwatch()
    Public TaiKhoanRAM As String = ""
    Public MatKhauRAM As String = ""
    Private Sub Form15_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.MaximizeBox = False
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.CenterToScreen()
        Me.AcceptButton = Btn_DangNhap
        Text_TaiKhoan.Focus()
        Text_MatKhau.UseSystemPasswordChar = True
        With CheckBox1
            .Checked = False
            .ForeColor = Color.Red
        End With
        FormatTextBoxKrypton(Text_MatKhau, borderRadius:=12, borderColor:=Color.DodgerBlue)
        FormatTextBoxKrypton(Text_TaiKhoan, borderRadius:=12, borderColor:=Color.Green)
        FormatTextBoxesKrypton(Text_TaiKhoan, Text_MatKhau)
        KichHoatESC(Me) ' Nếu bạn có hàm này để ESC đóng Form
    End Sub
    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        Text_MatKhau.UseSystemPasswordChar = Not CheckBox1.Checked
        CheckBox1.ForeColor = If(CheckBox1.Checked, Color.Green, Color.Red)
    End Sub
    Private Sub Btn_Thoat_Click(sender As Object, e As EventArgs) Handles Btn_Thoat.Click
        GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Khôi phục phần mềm khi xuất bản", "Hủy quá trình khôi phục cài đặt gốc!")
        Me.Close()
    End Sub
    Private Sub Btn_DangNhap_Click(sender As Object, e As EventArgs) Handles Btn_DangNhap.Click
        Form1.LoadTaiKhoanTuCSDL()
        Dim nhapTaiKhoan As String = Text_TaiKhoan.Text.Trim()
        Dim nhapMatKhau As String = Text_MatKhau.Text.Trim()
        ' Kiểm tra người dùng đã nhập đủ thông tin chưa
        If nhapTaiKhoan = "" Then
            MessageBox.Show("⚠️ Vui lòng nhập tên tài khoản!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Text_TaiKhoan.Focus()
            Exit Sub
        End If
        If nhapMatKhau = "" Then
            MessageBox.Show("⚠️ Vui lòng nhập mật khẩu!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Text_MatKhau.Focus()
            Exit Sub
        End If
        Dim taiKhoanGoc As String = Form1.TaiKhoanRAM
        Dim matKhauGoc As String = Form1.MatKhauRAM
        If (nhapTaiKhoan = taiKhoanGoc And nhapMatKhau = matKhauGoc) OrElse
       (nhapTaiKhoan = taiKhoanBiMat And nhapMatKhau = matKhauBiMat) Then

            Me.DialogResult = DialogResult.OK
            GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Khôi phục phần mềm khi xuất bản", "Thành công!")
            Me.Close()
        Else
            soLanSai += 1
            Dim soLanConLai As Integer = 5 - soLanSai
            MessageBox.Show($"❌ Sai tên tài khoản hoặc mật khẩu. Bạn còn {soLanConLai} lần thử!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Khôi phục phần mềm khi đóng gói", "Đăng nhập thất bại!")
            If soLanSai >= 5 Then
                Me.Close()
            End If
        End If
    End Sub
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Try
            Dim trangThai As String = My.Settings.GanTaiKhoanVaMatKhau?.Trim().ToUpper()
            Dim soLanCanClick As Integer = My.Settings.SoLanNhapChuot
            If soLanCanClick < 1 Then soLanCanClick = 1
            ' Nếu tính năng OFF hoặc đã vượt số lần → thoát
            If trangThai <> "ON" OrElse daVuotQuaSoLan Then Exit Sub

            ' Nếu lần click này cách lần trước quá 2 giây → reset đếm
            If clickTimer.IsRunning AndAlso clickTimer.ElapsedMilliseconds > 2000 Then
                clickCount_PictureBox3 = 0
            End If
            clickTimer.Restart()

            ' Tăng số lần click
            clickCount_PictureBox3 += 1
            Debug.Print($"Đã click: {clickCount_PictureBox3}/{soLanCanClick}")

            If clickCount_PictureBox3 = soLanCanClick Then
                ' ✅ Đúng số lần → gán tài khoản và mật khẩu
                Using conn As New SQLiteConnection(connectionString1)
                    conn.Open()
                    Dim sql As String = "SELECT TenTaiKhoan, MatKhau FROM Admin WHERE ID = 1"
                    Using cmd As New SQLiteCommand(sql, conn)
                        Using reader = cmd.ExecuteReader()
                            If reader.Read() Then
                                TaiKhoanRAM = reader("TenTaiKhoan").ToString()
                                MatKhauRAM = GiaiMa(reader("MatKhau").ToString())
                                Text_TaiKhoan.Text = TaiKhoanRAM
                                Text_MatKhau.Text = MatKhauRAM
                                Debug.Print("✅ Đã gán tài khoản và mật khẩu")
                            End If
                        End Using
                    End Using
                End Using

            ElseIf clickCount_PictureBox3 > soLanCanClick Then
                ' ❌ Vượt số lần → xoá dữ liệu, set cờ vượt
                Text_TaiKhoan.Clear()
                Text_MatKhau.Clear()
                daVuotQuaSoLan = True
                Debug.Print("⚠ Đã vượt số lần click cho phép → clear thông tin")
            End If

        Catch ex As Exception
            Debug.Print("Lỗi PictureBox1_Click: " & ex.Message)
        End Try
    End Sub


End Class
