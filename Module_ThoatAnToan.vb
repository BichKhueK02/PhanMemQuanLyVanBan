Imports System.Data.SQLite
Imports System.Diagnostics
Imports System.Threading
Imports System.Windows.Forms
Imports System.Data
Imports System.IO

Module Module_ThoatAnToan
    ''' <summary>
    ''' Đóng ứng dụng một cách an toàn, giải phóng kết nối SQLite và đóng WINWORD nếu cần.
    ''' </summary>
    ''' <param name="connectionString">Chuỗi kết nối SQLite</param>
    ''' <param name="killWord">Có đóng WINWORD không</param>
    Public Sub ThoatAnToan(Optional connectionString As String = "", Optional killWord As Boolean = False)
        ' 🔒 Đảm bảo SQLite không bị giữ lock
        If Not String.IsNullOrWhiteSpace(connectionString) Then
            Try
                Using conn As New SQLiteConnection(connectionString)
                    conn.Open()
                    conn.Close()
                End Using
            Catch ex As Exception
                ' Ghi log nếu cần
            End Try
        End If
        ' ⚠️ Diệt WINWORD nếu được yêu cầu
        If killWord Then
            Try
                For Each proc As Process In Process.GetProcessesByName("WINWORD")
                    If Not proc.HasExited Then proc.Kill()
                Next
            Catch ex As Exception
                ' Ghi log nếu cần
            End Try
        End If
        ' 🧹 Đóng tất cả form
        Try
            For Each frm As Form In Application.OpenForms.Cast(Of Form).ToList()
                Try
                    ' Không remove handler sai tên – sẽ lỗi
                    frm.Close()
                Catch
                End Try
            Next
        Catch
        End Try
        ' ⛔ Thoát khỏi ứng dụng chính
        Try
            Application.Exit()
        Catch
        End Try
        ' 💀 Biện pháp cưỡng bức cuối cùng
        Try
            Process.GetCurrentProcess().Kill()
        Catch
        End Try
    End Sub

    ''' <summary>
    ''' Hàm dùng cho ProcessGuard.exe – theo dõi tiến trình chính và dọn dẹp khi bị đóng bất thường.
    ''' Sử dụng khi tạo EXE riêng để chạy nền.
    ''' </summary>
    ''' ''' <param name="args">args(0)=PID, args(1)=connectionString, args(2)=killWord (true/false)</param>
    Public Sub GuardMain(args As String())
        If args.Length = 0 Then
            Console.WriteLine("❌ Không có PID truyền vào.")
            Return
        End If

        Dim pidApp As Integer
        Dim connStr As String = ""
        Dim killWordFlag As Boolean = False
        Try
            pidApp = Integer.Parse(args(0))
        Catch
            Console.WriteLine("❌ PID không hợp lệ.")
            Return
        End Try
        If args.Length >= 2 Then connStr = args(1)
        If args.Length >= 3 Then Boolean.TryParse(args(2), killWordFlag)
        ' ⏳ Theo dõi tiến trình chính
        Do While Process.GetProcesses().Any(Function(p) p.Id = pidApp)
            Thread.Sleep(2000)
        Loop
        ' 🧹 Dọn dẹp sau khi tiến trình chính đã thoát
        ThoatAnToan(connStr, killWordFlag)
    End Sub
    Public Sub ThoatManhMe()
        Try
            Dim tenTienTrinh = Process.GetCurrentProcess().ProcessName
            ' 🔥 Diệt tất cả tiến trình cùng tên
            For Each p As Process In Process.GetProcessesByName(tenTienTrinh)
                Try
                    GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Thoát phần mềm", "Thành công!")
                    p.Kill()
                Catch ex As Exception
                    ' Bỏ qua nếu không kill được tiến trình nào đó
                    GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Thoát phần mềm", "Thất bại!")
                End Try
            Next
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thoát mạnh mẽ: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Module



