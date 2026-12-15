Imports System.Data.SQLite
Imports System.IO
Imports System.Windows.Forms
Imports System.Diagnostics
Public Class Form14
    ' ====== Cấu hình & trạng thái ======
    Private ReadOnly connectionString1 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL1 & ";Version=3;"
    Private Const MAX_SAI As Integer = 5
    Private soLanSai As Integer = 0
    Private clickCount_PictureBox3 As Integer = 0
    Private ReadOnly clickTimer As New Stopwatch()
    Private daVuotQuaSoLan As Boolean = False
    Public TaiKhoanRAM As String = ""
    Public MatKhauRAM As String = ""
    Private Sub Form18_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' ===== Căn giữa màn hình =====
        With Screen.PrimaryScreen.WorkingArea
            Me.Location = New Point((.Width - Me.Width) \ 2, (.Height - Me.Height) \ 2)
        End With

        With Me
            .MaximizeBox = False
            .FormBorderStyle = FormBorderStyle.FixedDialog
            .StartPosition = FormStartPosition.CenterScreen
            .DoubleBuffered = True
            .AcceptButton = Btn_GoCaiDat ' Nút mặc định khi nhấn Enter
        End With
        Text_Password.UseSystemPasswordChar = True
        LoadTaiKhoanAdmin()
        Text_Password.Focus()
        FormatTextBoxKrypton(Text_Admin, borderRadius:=12, borderColor:=Color.DodgerBlue)
        FormatTextBoxKrypton(Text_Password, borderRadius:=12, borderColor:=Color.Green)
        FormatTextBoxesKrypton(Text_Admin, Text_Password)
        Array.ForEach({Btn_GoCaiDat, Btn_Thoat}, Sub(nut) nut.Height = Text_Admin.Height + 1)
        KichHoatESC(Me)
    End Sub
    ' ====== Load tài khoản Admin (ID = 1) ======
    Private Sub LoadTaiKhoanAdmin()
        Try
            Using conn As New SQLiteConnection(connectionString1)
                conn.Open()
                Using cmd As New SQLiteCommand("SELECT TenTaiKhoan FROM Admin WHERE ID = 1", conn)
                    cmd.CommandTimeout = 3
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing Then
                        Text_Admin.Text = result.ToString()
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Không thể đọc tài khoản Admin: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Async Sub Btn_GoCaiDat_Click(sender As Object, e As EventArgs) Handles Btn_GoCaiDat.Click

        Try
            Dim uninstallExe = Path.Combine(Application.StartupPath, "unins000.exe")
            If Not File.Exists(uninstallExe) Then
                MessageBox.Show("Không tìm thấy file gỡ cài đặt!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
            Dim batFile = Path.Combine(Path.GetTempPath, $"go_cai_dat_{Guid.NewGuid:N}.bat")
            Dim appExe = Path.GetFileName(Application.ExecutablePath)
            Try : SQLiteConnection.ClearAllPools() : Catch : End Try
            GC.Collect() : GC.WaitForPendingFinalizers()
            ' Sao lưu dữ liệu & xóa thư mục hướng dẫn (bỏ qua lỗi)
            Module_BaoVeCSDL.SaoLuuDataQuyDinh()
            Await Module_BaoVeCSDL.SaoLuuDuLieuNguoidung_AnToan()
            'Module_DuongDanGPS.XoaThuMucHuongDanSuDungPhanMem()
            Try
            Catch : End Try
            ' Ghi BAT
            File.WriteAllText(batFile,
         $"@echo off{vbCrLf}" &
         $"title Go Cai Dat Tu Dong{vbCrLf}" &
         $"taskkill /f /im ""{appExe}"" >nul 2>&1{vbCrLf}" &
         $"timeout /t 1 >nul{vbCrLf}" &
         $"start """" /wait ""{uninstallExe}"" /VERYSILENT /SUPPRESSMSGBOXES /NORESTART{vbCrLf}" &
         $"del ""{batFile}""{vbCrLf}exit",
         System.Text.Encoding.UTF8)
            ' Chạy BAT ẩn
            Process.Start(New ProcessStartInfo With {
         .FileName = batFile,
         .CreateNoWindow = True,
         .WindowStyle = ProcessWindowStyle.Hidden,
         .UseShellExecute = False
     })
            ' Kill tiến trình chính ngay lập tức
            Process.GetCurrentProcess.Kill()
        Catch ex As Exception
            MessageBox.Show($"Lỗi gỡ cài đặt: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Gỡ cài đặt phần mềm", "Hủy tiến trình gỡ cài đặt phần mềm!")
        End Try
    End Sub

    Private Function KiemTraTaiKhoanTrongCSDL(ten As String, mk As String) As Boolean
        Try
            Using conn As New SQLiteConnection(connectionString1)
                conn.Open()
                Using cmd As New SQLiteCommand("SELECT TenTaiKhoan, MatKhau FROM Admin WHERE ID = 1", conn)
                    cmd.CommandTimeout = 3
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim tenCSDL = reader("TenTaiKhoan").ToString()
                            Dim mkGiaiMa = GiaiMa(reader("MatKhau").ToString()) ' Hàm GiaiMa bạn đã có
                            Return ten = tenCSDL AndAlso mk = mkGiaiMa
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi kết nối CSDL: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function
    Private Sub ThucHienGoCaiDat()
        Try
            Dim uninstallExe As String = Path.Combine(Application.StartupPath, "unins000.exe")
            Dim appExeName As String = Path.GetFileName(Application.ExecutablePath) ' Ví dụ: PhanMemQuanLyVanBan.exe

            If Not File.Exists(uninstallExe) Then
                MessageBox.Show("Không tìm thấy file gỡ cài đặt (unins000.exe)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
            ' ====== Bước 1: Kill tiến trình chính ======
            Try
                For Each p In Process.GetProcessesByName(Path.GetFileNameWithoutExtension(appExeName))
                    p.Kill()
                    p.WaitForExit()
                Next
            Catch ex As Exception
                ' Nếu không kill được thì bỏ qua
            End Try
            ' ====== Bước 2: Đóng kết nối CSDL & thu hồi bộ nhớ ======
            Try
                SQLiteConnection.ClearAllPools()
            Catch
            End Try
            GC.Collect()
            GC.WaitForPendingFinalizers()
            ' ====== Bước 3: Chạy unins000.exe với quyền admin, silent ======
            Dim psi As New ProcessStartInfo()
            psi.FileName = uninstallExe
            psi.Arguments = "/VERYSILENT /SUPPRESSMSGBOXES /NORESTART"
            psi.Verb = "runas" ' Ép quyền admin, bật UAC
            psi.UseShellExecute = True
            psi.CreateNoWindow = True
            psi.WindowStyle = ProcessWindowStyle.Hidden

            Try
                Process.Start(psi)
            Catch ex As Exception
                MessageBox.Show("Không thể chạy gỡ cài đặt với quyền admin: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End Try
            ' ====== Bước 4: Thoát tiến trình chính ngay ======
            Process.GetCurrentProcess().Kill()

        Catch ex As Exception
            MessageBox.Show("Lỗi gỡ cài đặt: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ====== Đóng các form khác (nếu còn mở) ======
    Private Sub CloseAllFormsExcept(current As Form)
        Try
            ' Sao chép danh sách để tránh thay đổi trong vòng lặp
            Dim list As New List(Of Form)
            For Each f As Form In Application.OpenForms
                list.Add(f)
            Next

            For Each f In list
                If f IsNot current Then
                    Try
                        f.Close()
                    Catch
                    End Try
                End If
            Next
        Catch
        End Try
    End Sub

    Private Sub Btn_Thoat_Click(sender As Object, e As EventArgs) Handles Btn_Thoat.Click
        Close()
    End Sub

    Private Sub Chex_HienMatKhau_CheckedChanged(sender As Object, e As EventArgs) Handles Chex_HienMatKhau.CheckedChanged
        Text_Password.UseSystemPasswordChar = Not Chex_HienMatKhau.Checked
        Chex_HienMatKhau.ForeColor = If(Chex_HienMatKhau.Checked, Color.Green, Color.Red)
    End Sub
    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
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

End Class