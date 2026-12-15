Imports System.Data.SQLite
Imports System.Drawing
Imports System.Linq
Imports Microsoft.Win32
Imports System.IO
Imports System.Diagnostics
Public Class Form5 'Cai Dat
    Private ReadOnly connectionString1 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL1 & ";Version=3;"
    Private conn As SQLiteConnection
    Public Event AutoVeBieuDoBar_Changed(state As Boolean)

    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        With Screen.PrimaryScreen.WorkingArea
            Me.Location = New Point((.Width - Me.Width) \ 2, (.Height - Me.Height) \ 2)
        End With
        With Me
            .MaximizeBox = False
            .FormBorderStyle = FormBorderStyle.FixedDialog
            .StartPosition = FormStartPosition.CenterScreen
            .DoubleBuffered = True
        End With
    End Sub
    Private Sub Form5_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        LoadSettings()
        ChinhNumSoLanNhapChuot()
        ChinhNutVaCheckBox()
        KryptonTextBox1_SoIDDauTienVanBanDen.Text = My.Settings.SoIDDauTienVanBanDen  ' ← thêm dòng này
        If Not MoKetNoiCSDL() Then Return
        GanSuKienNumSoLanNhapChuot()
        FocusControlDauTien()
        CapNhatMauLabelDonVi()
        CapNhatTrangThaiNhapChuot()
        KryptonTextBox1_SoBatDauVanBanDi.Text = My.Settings.SoIDBatDauVanBanDi.ToString()
        KichHoatESC(Me)
        Me.AcceptButton = Btn_Thoat
    End Sub
    Private Sub LoadSettings()
        With My.Settings
            Com_DonViBanHanh.Text = .Com_DonViTrucThuoc
            Com_GanTaiKhoanVaMatKhau.Text = .GanTaiKhoanVaMatKhau
            CheckBox2.Checked = .TuDongMoThuMuc
            CheckBox3_AutoVeBieuDoBar.Checked = .AutoVeBieuDoBar
        End With
    End Sub
    Private Sub ChinhNumSoLanNhapChuot()
        With Num_SoLanNhapChuot
            .Minimum = 1
            .Maximum = 20
            ' So sánh không phân biệt chữ hoa/thường
            Dim isOn As Boolean = String.Equals(Com_GanTaiKhoanVaMatKhau.Text.Trim(), "ON", StringComparison.OrdinalIgnoreCase)
            .Enabled = isOn
            If isOn Then .Value = My.Settings.SoLanNhapChuot
        End With
    End Sub
    Private Sub ChinhNutVaCheckBox()
        ' Danh sách nút cần đồng bộ chiều cao
        Dim danhSachNut() As Control = {Btn_GoCaiDatPhanMem, Btn_Thoat}
        ' Lấy chiều cao chuẩn từ ComboBox
        Dim chieuCaoChuan As Integer = Com_DonViTrungDoan.Height + 6
        ' Áp dụng cho tất cả nút trong danh sách
        For Each nut As Control In danhSachNut
            nut.Height = chieuCaoChuan
        Next
        CapNhatMauCheckBox(CheckBox1)
    End Sub

    Private Sub CapNhatMauCheckBox(cb As CheckBox)
        cb.ForeColor = If(cb.Checked, Color.Green, Color.Red)
    End Sub
    Private Function MoKetNoiCSDL() As Boolean
        Try
            conn = New SQLiteConnection(connectionString1)
            conn.Open()
            Return True
        Catch ex As Exception
            MessageBox.Show("Không thể mở CSDL: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
            Return False
        End Try
    End Function

    Private Sub GanSuKienNumSoLanNhapChuot()
        With Num_SoLanNhapChuot
            AddHandler .Enter, Sub(s, ev) .BackColor = Color.LightYellow
            AddHandler .Leave, Sub(s, ev) .BackColor = SystemColors.Window
        End With
    End Sub

    Private Sub FocusControlDauTien()
        With Com_DonViTrungDoan
            .Focus()
            .SelectionStart = .Text.Length
            .SelectionLength = 0
        End With
    End Sub
    Private Sub Com_GanTaiKhoanVaMatKhau_TextChanged(sender As Object, e As EventArgs) Handles Com_GanTaiKhoanVaMatKhau.TextChanged
        CapNhatTrangThaiNhapChuot()
        My.Settings.GanTaiKhoanVaMatKhau = Com_GanTaiKhoanVaMatKhau.Text
    End Sub
    Private Sub Com_GanTaiKhoanVaMatKhau_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Com_GanTaiKhoanVaMatKhau.SelectedIndexChanged
        CapNhatTrangThaiNhapChuot()
    End Sub
    Private Sub CapNhatTrangThaiNhapChuot()
        Dim textValue As String = Com_GanTaiKhoanVaMatKhau.Text.Trim()
        Dim isOn As Boolean = (textValue.Equals("ON", StringComparison.OrdinalIgnoreCase))
        ' ⚡ Bật/tắt Num_SoLanNhapChuot
        With Num_SoLanNhapChuot
            .Enabled = isOn
            If isOn Then .Value = Math.Max(.Minimum, Math.Min(My.Settings.SoLanNhapChuot, .Maximum))
        End With
        ' 🎨 Đổi màu Label4 "Trạng thái"
        Label4.ForeColor = If(String.IsNullOrWhiteSpace(textValue) OrElse Not isOn, Color.Red, Color.Blue)
        Label4.Text = "Trạng thái"
    End Sub
    Private Sub Btn_DongFormCaiDat_Click(sender As Object, e As EventArgs)
        SaveSettings()
        Close()
    End Sub

    Private Sub SaveSettings()
        With My.Settings
            .Com_DonViTrungDoan = Com_DonViTrungDoan.Text.Trim()
            .Com_DonViTrucThuoc = Com_DonViBanHanh.Text.Trim()
            .GanTaiKhoanVaMatKhau = Com_GanTaiKhoanVaMatKhau.Text
            .SoLanNhapChuot = Num_SoLanNhapChuot.Value
            .TuDongMoThuMuc = CheckBox2.Checked
            .SoIDDauTienVanBanDen = KryptonTextBox1_SoIDDauTienVanBanDen.Text.Trim()  ' ← thêm dòng này
            .AutoVeBieuDoBar = CheckBox3_AutoVeBieuDoBar.Checked
            If .NgayGocXoaNhatKy = Date.MinValue Then
                .NgayGocXoaNhatKy = DateTime.Now
            End If
            .Save()
        End With
        Try
            Using cmd As New SQLiteCommand("UPDATE DuLieuKhach SET DataLuu = @val WHERE ID = 4", conn)
                cmd.Parameters.AddWithValue("@val", Com_DonViTrungDoan.Text.Trim())
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi lưu Com_DonViTrungDoan vào DB: " & ex.Message)
        End Try
    End Sub
    Private Sub Num_SoLanNhapChuot_ValueChanged(sender As Object, e As EventArgs) Handles Num_SoLanNhapChuot.ValueChanged
        My.Settings.SoLanNhapChuot = Num_SoLanNhapChuot.Value
    End Sub

    Private Sub KryptonTextBox1_SoIDDauTienVanBanDen_Leave(sender As Object, e As EventArgs) Handles KryptonTextBox1_SoIDDauTienVanBanDen.Leave
        Dim textValue = KryptonTextBox1_SoIDDauTienVanBanDen.Text.Trim
        ' Kiểm tra có phải số hợp lệ không
        If Not Integer.TryParse(textValue, Nothing) Then
            MessageBox.Show("⚠️ Vui lòng nhập số hợp lệ cho ID đầu tiên văn bản đến.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            KryptonTextBox1_SoIDDauTienVanBanDen.Focus
            Exit Sub
        End If

        ' Lưu vào My.Settings
        My.Settings.SoIDDauTienVanBanDen = textValue
        My.Settings.Save
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Dim thongDiep As String =
            "🔐 Tính năng này hỗ trợ tự động nhập tên tài khoản và mật khẩu người dùng khi bạn nhấp vào các hình biểu tượng." & vbCrLf &
            "⚠️ Tuy nhiên, vì lý do bảo mật, bạn có toàn quyền quyết định có sử dụng tính năng này hay không."
        MessageBox.Show(thongDiep, "Gợi ý đăng nhập tự động", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
    Private Sub CheckBox2_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox2.CheckedChanged, CheckBox2.CheckedChanged
        CheckBox2.ForeColor = If(CheckBox2.Checked, Color.Blue, Color.Red)
        My.Settings.TuDongMoThuMuc = CheckBox2.Checked
        My.Settings.Save
    End Sub


    Private Sub Btn_GoCaiDatPhanMem_Click(sender As Object, e As EventArgs) Handles Btn_GoCaiDatPhanMem.Click
        ' Tìm Form18 đang mở (nếu có)
        Dim f18 = Application.OpenForms.OfType(Of Form14).FirstOrDefault
        If f18 Is Nothing OrElse f18.IsDisposed Then
            ' Chưa có -> tạo mới, đặt owner = Me và ẩn icon trên taskbar
            f18 = New Form14 With {
            .ShowInTaskbar = False,
            .StartPosition = FormStartPosition.CenterParent
        }
            f18.Owner = Me
            f18.Show()
        Else
            ' Đang mở -> đảm bảo thuộc quan hệ owner + hiện lên trên
            f18.ShowInTaskbar = False
            If f18.Owner Is Nothing Then f18.Owner = Me
            If f18.WindowState = FormWindowState.Minimized Then
                f18.WindowState = FormWindowState.Normal
            End If
            f18.BringToFront()
            f18.Activate()
        End If
    End Sub
    Private Function TimFileGoCaiDatTrongRegistry(rootPath As String) As String
        Try
            Using rootKey As RegistryKey = Registry.LocalMachine.OpenSubKey(rootPath)
                If rootKey Is Nothing Then Return ""

                For Each subKeyName As String In rootKey.GetSubKeyNames()
                    Using subKey As RegistryKey = rootKey.OpenSubKey(subKeyName)
                        Dim displayName As String = CStr(subKey.GetValue("DisplayName", ""))
                        If Not String.IsNullOrEmpty(displayName) AndAlso displayName.Contains("PhanMemQuanLyVanBan") Then
                            Dim uninstallString As String = CStr(subKey.GetValue("UninstallString", ""))
                            If uninstallString.ToLower().EndsWith(".exe") Then
                                Return uninstallString.Trim(""""c) ' Xóa dấu ngoặc kép nếu có
                            End If
                        End If
                    End Using
                Next
            End Using
        Catch
        End Try
        Return ""
    End Function
    Private Sub Btn_Thoat_Click(sender As Object, e As EventArgs) Handles Btn_Thoat.Click
        Close()
    End Sub
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Dim securityInfo() As String = {
        "Phần mềm sử dụng nhiều lớp mã hóa để bảo vệ dữ liệu người dùng:",
        "- Mật khẩu và câu hỏi bảo mật được mã hóa đa lớp.",
        "- Áp dụng chuẩn mã hóa cơ bản: **SHA256 + AES**.",
        "- Các chuỗi kết nối và thông tin nhạy cảm được bảo vệ, tránh hard-code.",
        "- Xử lý ngoại lệ an toàn, không để lộ thông tin chi tiết.",
        "", ' Dòng trống
        "Lưu ý: Mức độ mã hóa dữ liệu hiện tại ở mức phổ thông!"
    }
        Dim thongTin As String = String.Join(Environment.NewLine, securityInfo)
        MessageBox.Show(thongTin, "Thông tin bảo mật", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        ' Các đoạn thông điệp được tách thành hằng số để dễ bảo trì
        Dim sections = {
        "📌 Vui lòng sao lưu cơ sở dữ liệu (CSDL) để tránh mất thông tin trước khi gỡ bỏ hoặc cập nhật.",
        "Phần mềm được thiết kế để hoạt động nội bộ, không kết nối mạng, vì vậy việc cài đặt hoặc gỡ bỏ rất đơn giản.",
        "🗂️ Chương trình sẽ gỡ hoàn toàn những nội dung, giấy phép đã đăng ký với Registry (cơ sở dữ liệu hệ thống của Windows).",
        "⚠️ Hãy đảm bảo dữ liệu của bạn đã được sao lưu an toàn trước khi tiếp tục.",
        "⚠️ Dữ liệu người dùng đã sao lưu sẽ được giữ lại, sẽ không bị mất đi khi gỡ cài đặt hoặc cập nhật phiên bản mới.",
        "👉 Bắt đầu gỡ cài đặt bằng cách nhấn nút 'Khởi động' ở bên cạnh."
    }
        Dim sb As New System.Text.StringBuilder
        For i = 0 To sections.Length - 1
            sb.AppendLine(sections(i))
            If i < sections.Length - 1 Then
                sb.AppendLine() ' thêm dòng trống giữa các đoạn
            End If
        Next
        MessageBox.Show(sb.ToString,
                    "Hướng dẫn gỡ bỏ / cập nhật",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)
    End Sub
    Private Sub CapNhatMauLabelDonVi()
        Label7.ForeColor = If(String.IsNullOrWhiteSpace(Com_DonViBanHanh.Text), Color.Red, Color.Blue)
        Label2.ForeColor = If(String.IsNullOrWhiteSpace(Com_DonViTrungDoan.Text), Color.Red, Color.Blue)
    End Sub
    Private Sub ComBoBox_TextChanged(sender As Object, e As EventArgs) Handles Com_DonViBanHanh.TextChanged, Com_DonViBanHanh.SelectedIndexChanged, Com_DonViTrungDoan.TextChanged, Com_DonViTrungDoan.SelectedIndexChanged
        CapNhatMauLabelDonVi
    End Sub

    Private Sub KryptonButton1_KhoiPhucCaiDatGoc_Click(sender As Object, e As EventArgs) Handles KryptonButton1_KhoiPhucCaiDatGoc.Click
        Dim f As New Form12
        f.Show()
    End Sub

    Private Sub KryptonButton1_CapNhatTaiKhoan_Click(sender As Object, e As EventArgs) Handles KryptonButton1_CapNhatTaiKhoan.Click
        Dim f As New Form6
        f.Show()
    End Sub

    Private Sub KryptonButton1_ThemKyHieuVanBan_Click(sender As Object, e As EventArgs) Handles KryptonButton1_ThemKyHieuVanBan.Click
        Dim f As New Form23
        f.Show()
    End Sub
    Private Sub CheckBox3_AutoVeBieuDoBar_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox3_AutoVeBieuDoBar.CheckedChanged
        My.Settings.AutoVeBieuDoBar = CheckBox3_AutoVeBieuDoBar.Checked
        My.Settings.Save()
        RaiseEvent AutoVeBieuDoBar_Changed(CheckBox3_AutoVeBieuDoBar.Checked)
    End Sub
    Private Sub KryptonTextBox1_SoBatDauVanBanDi_Leave(sender As Object, e As EventArgs) Handles KryptonTextBox1_SoBatDauVanBanDi.Leave
        Dim textValue = KryptonTextBox1_SoBatDauVanBanDi.Text.Trim()

        ' Kiểm tra hợp lệ (ví dụ là số)
        Dim soID As Integer
        If Not Integer.TryParse(textValue, soID) Then
            MessageBox.Show("⚠️ Vui lòng nhập số hợp lệ cho ID bắt đầu văn bản đi.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            KryptonTextBox1_SoBatDauVanBanDi.Focus()
            Exit Sub
        End If

        ' Lưu vào My.Settings
        My.Settings.SoIDBatDauVanBanDi = soID
        My.Settings.Save()
    End Sub


End Class
