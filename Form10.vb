Imports System.Data.SQLite
Imports System.IO

Public Class Form10
    Public Property KetNoi1 As String
    Public Property KetNoi2 As String
    Public Property KetNoi3 As String
    Public Property KetNoi4 As String

    Public Property ThuMucBackup_CongCu As String
    ' ===== Load: cấu hình Form, ListBox, Button =====
    Private Sub Form13_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        With Me
            .TopMost = True
            .FormBorderStyle = FormBorderStyle.FixedDialog
            .StartPosition = FormStartPosition.CenterScreen
            .MaximizeBox = False
            .Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - .Width) \ 2,
                              (Screen.PrimaryScreen.WorkingArea.Height - .Height) \ 2)
        End With

        ListBox1.DrawMode = DrawMode.OwnerDrawFixed
        KichHoatESC(Me) ' nếu muốn thêm phím ESC
    End Sub
    Private Sub Form13_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        ' Đồng bộ chiều cao 2 nút nếu Form2 đang mở và Text_TenHoSo tồn tại

        ' Khởi tạo hệ thống, gán phím Enter và hiển thị ngày
        KiemTraHeThong()
        Me.AcceptButton = Btn_Thoat
        Label1.Text = "Ngày " & DateTime.Now.ToString("dd/MM/yyyy")
        GoiYPhimTat()
    End Sub
    Private Sub GoiYPhimTat()
        With ToolTip1
            .AutoPopDelay = 5000
            .InitialDelay = 500
            .ReshowDelay = 200
            .ShowAlways = True
        End With
        Dim danhSachTips As New Dictionary(Of Control, String) From {
    {Btn_BatDau, "Khôi phục cài đặt gốc của phần mềm (chỉ dùng khi hệ thống gặp lỗi)"},
    {Btn_Thoat, "Thoát ứng dụng"}
}
        For Each kvp As KeyValuePair(Of Control, String) In danhSachTips
            ToolTip1.SetToolTip(kvp.Key, kvp.Value)
        Next
    End Sub

    Private Sub ListBox1_DrawItem(sender As Object, e As DrawItemEventArgs) Handles ListBox1.DrawItem
        If e.Index < 0 Then Exit Sub
        Dim itemText = ListBox1.Items(e.Index).ToString()
        Dim textColor As Color = Color.Black
        If itemText.StartsWith("❌") Then
            textColor = Color.Red
        ElseIf itemText.StartsWith("✅") Then
            textColor = Color.Green
        ElseIf itemText.StartsWith("⚠️") Then
            textColor = Color.OrangeRed
        End If
        e.DrawBackground()
        Using brush As New SolidBrush(textColor)
            e.Graphics.DrawString(itemText, e.Font, brush, e.Bounds)
        End Using
        e.DrawFocusRectangle()
    End Sub
    Private Sub Btn_Thoat_Click(sender As Object, e As EventArgs) Handles Btn_Thoat.Click
        GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Kiểm tra kết nối", "Thành công!")
        Close()
    End Sub
    ' ======== Kiểm tra hệ thống =========
    Private Sub KiemTraHeThong()
        Dim heThongLoi As Boolean = False ' Cờ kiểm tra
        With ListBox1.Items
            .Clear()
            ' ===== Danh sách cần kiểm tra =====
            Dim danhSachChinh As New List(Of (Path As String, MoTa As String, IsFolder As Boolean)) From {
            (Path.Combine(ThuMucDataNguoiDung, "csdl1.db"), "CSDL chính - cs1", False),
            (Path.Combine(ThuMucDataNguoiDung, "csdl2.db"), "CSDL chính - cs2", False),
            (Path.Combine(ThuMucDataNguoiDung, "csdl3.db"), "CSDL chính - cs3", False),
            (Path.Combine(ThuMucDataNguoiDung, "csdl4.db"), "CSDL chính - cs4", False),
            (Path.Combine(ThuMucDataNguoiDung, "CongCuQuanLyCSDL"), "CSDL chính - Thư mục CongCuQuanLyCSDL", True)
        }
            Dim danhSachBackup As New List(Of (Path As String, MoTa As String, IsFolder As Boolean)) From {
            (Path.Combine(ThuMucBackupTrongAppData, "csdl1.db"), "Backup - cs1", False),
            (Path.Combine(ThuMucBackupTrongAppData, "csdl2.db"), "Backup - cs2", False),
            (Path.Combine(ThuMucBackupTrongAppData, "csdl3.db"), "Backup - cs3", False),
            (Path.Combine(ThuMucBackupTrongAppData, "csdl4.db"), "Backup - cs4", False),
            (Path.Combine(ThuMucBackupTrongAppData, "CongCuQuanLyCSDL"), "Backup - Thư mục CongCuQuanLyCSDL", True)
        }
            ' ===== Kiểm tra CSDL chính =====
            .Add("📁 Tài nguyên chính thức:")
            For Each item In danhSachChinh
                If item.IsFolder Then
                    If Directory.Exists(item.Path) Then
                        .Add("✅ " & item.MoTa & " tồn tại")
                    Else
                        .Add("❌ " & item.MoTa & " không tồn tại")
                        heThongLoi = True
                    End If
                Else
                    Dim ketQua = KiemTraTep(item.Path, item.MoTa)
                    .Add(ketQua)
                    If ketQua.StartsWith("❌") Then heThongLoi = True
                End If
            Next
            .Add("")
            ' ===== Kiểm tra CSDL dự phòng =====
            .Add("📂 Tài nguyên dự phòng:")
            For Each item In danhSachBackup
                If item.IsFolder Then
                    If Directory.Exists(item.Path) Then
                        .Add("✅ " & item.MoTa & " tồn tại")
                    Else
                        .Add("❌ " & item.MoTa & " không tồn tại")
                        heThongLoi = True
                    End If
                Else
                    Dim ketQua = KiemTraTep(item.Path, item.MoTa)
                    .Add(ketQua)
                    If ketQua.StartsWith("❌") Then heThongLoi = True
                End If
            Next
            .Add("")
            .Add("📊 Kết quả:")
            .Add(If(heThongLoi,
            "⚠️ CSDL, tài nguyên thiếu – cần khôi phục dữ liệu",
            "✅ Phần mềm hoạt động ổn định"))
            Btn_BatDau.Enabled = heThongLoi
        End With
    End Sub
    ' ======== Hàm hỗ trợ kiểm tra =========
    Private Function KiemTraCSDL(chuoiKetNoi As String, moTa As String) As String
        Try
            Dim duongDanFile = New SQLiteConnectionStringBuilder(chuoiKetNoi).DataSource

            If Not File.Exists(duongDanFile) Then
                Return $"❌ {moTa}: Không tìm thấy tệp"
            End If

            Using conn As New SQLiteConnection(chuoiKetNoi)
                conn.Open()
            End Using
            Return $"✅ {moTa}: Kết nối thành công"
        Catch ex As Exception
            Return $"❌ {moTa}: Lỗi kết nối - {ex.Message}"
        End Try
    End Function

    Private Function KiemTraTep(duongDan As String, moTa As String) As String
        Try
            If Not File.Exists(duongDan) Then Return $"❌ {moTa}: Không tìm thấy"
            With New FileInfo(duongDan)
                Return If(.IsReadOnly,
                    $"❌ {moTa}: Tệp chỉ đọc (ReadOnly)",
                    $"✅ {moTa}: Tìm thấy và có thể ghi")
            End With
        Catch
            Return $"❌ {moTa}: Lỗi kiểm tra"
        End Try
    End Function

    Private Sub Btn_BatDau_Click(sender As Object, e As EventArgs) Handles Btn_BatDau.Click
        Using formDangNhap As New Form12()
            formDangNhap.TopMost = True
            formDangNhap.StartPosition = FormStartPosition.CenterScreen
            If formDangNhap.ShowDialog(Me) <> DialogResult.OK Then Return
        End Using

        Try
            Module_DuongDanGPS.KiemTraVaKhoiTaoCSDL()
            Module_BaoVeCSDL.KiemTraBaoVeCSDL()
            KiemTraHeThong()
            MessageBox.Show("Khôi phục cấu trúc gốc thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information)
            GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Kiểm tra kết nối - Khôi phục", "Khôi phục cấu trúc gốc thành công!")
        Catch ex As Exception
            MessageBox.Show($"❌ Lỗi khi khôi phục CSDL:{vbCrLf}{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Kiểm tra kết nối - Khôi phục", "Lỗi khi khôi phục CSDL!")
        Finally
        End Try
    End Sub
    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Dim thongDiep =
            "Nút 'Bắt đầu' sẽ tự động thực hiện các bước sau:" & vbCrLf &
            "1. Yêu cầu bạn đăng nhập để xác nhận quyền quản trị." & vbCrLf &
            "2. Khởi tạo và kiểm tra lại cấu trúc CSDL gốc." & vbCrLf &
            "3. Thực hiện khôi phục dữ liệu cần thiết nếu có lỗi." & vbCrLf &
            "4. Làm mới lại toàn bộ hệ thống để sẵn sàng sử dụng." & vbCrLf & vbCrLf &
            "👉 Chỉ hiện lên và được cấp quyền sử dụng khi hệ thống báo lỗi hoặc cần khôi phục dữ liệu."

        MessageBox.Show(thongDiep, "Định nghĩa chức năng nút Bắt đầu",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class
