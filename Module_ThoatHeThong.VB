Imports System.Runtime.InteropServices
Imports System.Diagnostics
Imports System.Windows.Forms

Module Module_ThoatHeThong
    ' 🧹 Hàm giải phóng COM (nếu có dùng Office Word, Excel,...)
    Public Sub GiaiPhongCOM(ByRef doiTuong As Object)
        Try
            If doiTuong IsNot Nothing AndAlso Marshal.IsComObject(doiTuong) Then
                Marshal.ReleaseComObject(doiTuong)
                doiTuong = Nothing
                GC.Collect()
                GC.WaitForPendingFinalizers()
                GC.Collect()
            End If
        Catch ex As Exception
        End Try
    End Sub

    ' 🔐 Thoát hệ thống an toàn và triệt để
    Public Sub ThoatHeThong()
        Try
            Dim ketQua = MessageBox.Show("⚠️ Kích hoạt quy trình thoát khẩn cấp!" & vbCrLf &
                                          "Bạn có chắc chắn muốn thoát phần mềm ngay không?",
                                          "Phần mềm tạo mẫu B5 B38 tra cứu hồ sơ nghiệp vụ", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning)

            If ketQua = DialogResult.OK Then
                ' ✅ Giải phóng các COM phổ biến nếu dùng
                GiaiPhongCOM(Global_WordApp)
                GiaiPhongCOM(Global_ExcelApp)
                ' ✅ Giải phóng bộ nhớ
                GC.Collect()
                GC.WaitForPendingFinalizers()
                GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Thoát phần mềm", "Thành công!")
                ' ✅ Thoát ứng dụng hoàn toàn
                Application.Exit()
                ' 🛑 Phòng ngừa Application.Exit() không đủ, buộc dừng tiến trình
                Process.GetCurrentProcess().Kill()
            End If
        Catch ex As Exception
            ' 🚫 Nếu có lỗi, vẫn buộc thoát bằng Kill
            Process.GetCurrentProcess().Kill()
        End Try
    End Sub

    ' 🔁 Gán ESC cho mọi Form
    Public Sub KichHoatESC(frm As Form)
        frm.KeyPreview = True
        AddHandler frm.KeyDown, AddressOf XuLyESC
    End Sub
    ' ⌨️ Xử lý ESC
    Private Sub XuLyESC(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Escape Then
            ThoatHeThong()
        End If
    End Sub
    ' 🧩 Biến COM dùng toàn cục nếu có
    Public Global_WordApp As Object = Nothing
    Public Global_ExcelApp As Object = Nothing
End Module
