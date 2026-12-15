Imports System.Data.SQLite
Imports System.IO
Imports Krypton.Toolkit



Public Class Form8
    Private ReadOnly connectionString1 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL1 & ";Version=3;"
    Public Property TaiKhoanMoi As String = ""
    Public Property MatKhauMoi As String = ""
    Private Sub Form10_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.MaximizeBox = False
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.CenterToScreen()
        For Each tb As Krypton.Toolkit.KryptonTextBox In {Text_MatKhauMoi, Text_NhapLaiMatKhau}
            tb.PasswordChar = "*"c ' hoặc "*"
        Next
        CheckBox1.Checked = False
        ' ESC và nút mặc định
        KichHoatESC(Me)
        Me.AcceptButton = Btn_LuuMatKhauMoi

        ' --- Lấy chiều cao chuẩn từ Form1 nếu có, ngược lại lấy từ Text_TaiKhoanMoi ---
        Dim frm1 As Form1 = Application.OpenForms().OfType(Of Form1)().FirstOrDefault()
        Dim chieuCaoChuan As Integer = If(frm1?.Text_Admin.Height, Text_TaiKhoanMoi.Height)

        ' Đồng bộ KryptonButton
        For Each nut As KryptonButton In {Btn_LuuMatKhauMoi, Btn_Thoat}
            nut.Height = chieuCaoChuan + 2
        Next
        ' Đồng bộ ComboBox và TextBox
        For Each cbo As ComboBox In {ComboBox1_CauHoi1, ComboBox2_CauHoi2}
            cbo.Height = chieuCaoChuan + 2
        Next

    End Sub

    ' --- Form Shown: focus và chọn item đầu tiên cho ComboBox ---
    Private Sub Form10_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        ' Chọn item đầu tiên nhưng không highlight toàn bộ
        For Each cbo As ComboBox In {ComboBox1_CauHoi1, ComboBox2_CauHoi2}
            If cbo.Items.Count > 0 Then
                cbo.SelectedIndex = 0
                cbo.Select(0, 0) ' bỏ chọn text, giữ caret ở đầu
            End If
        Next

        Text_TaiKhoanMoi.Focus()
    End Sub

    Private Sub Btn_LuuMatKhauMoi_Click(sender As Object, e As EventArgs) Handles Btn_LuuMatKhauMoi.Click
        ' --- Lấy dữ liệu từ form ---
        Dim tk As String = Text_TaiKhoanMoi.Text.Trim
        Dim mk As String = Text_MatKhauMoi.Text.Trim
        Dim mk2 As String = Text_NhapLaiMatKhau.Text.Trim
        Dim tokenMoi As String = TextBox1_CauTraLoi1.Text.Trim

        Dim cauHoi1 As String = ComboBox1_CauHoi1.Text.Trim
        Dim traLoi1 As String = TextBox1_CauTraLoi1.Text.Trim
        Dim cauHoi2 As String = ComboBox2_CauHoi2.Text.Trim
        Dim traLoi2 As String = TextBox2_CauTraLoi2.Text.Trim

        ' --- Kiểm tra nhập liệu ---
        If String.IsNullOrWhiteSpace(tk) OrElse String.IsNullOrWhiteSpace(mk) OrElse String.IsNullOrWhiteSpace(mk2) OrElse String.IsNullOrWhiteSpace(tokenMoi) Then
            MessageBox.Show("⚠️ Nhập đầy đủ thông tin (bao gồm cả ToKen).", "Thiếu", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If mk <> mk2 Then
            MessageBox.Show("❌ Mật khẩu không khớp.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If String.IsNullOrWhiteSpace(cauHoi1) OrElse String.IsNullOrWhiteSpace(cauHoi2) OrElse String.IsNullOrWhiteSpace(traLoi1) OrElse String.IsNullOrWhiteSpace(traLoi2) Then
            MessageBox.Show("⚠️ Vui lòng chọn đầy đủ câu hỏi và nhập câu trả lời.", "Thiếu thông tin bảo mật", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ' --- Lấy thông tin Admin cũ ---
            Dim tkCu As String = "", mkCu As String = ""
            Using conn As New SQLiteConnection(connectionString1)
                conn.Open()
                Using cmd As New SQLiteCommand("SELECT TenTaiKhoan, MatKhau FROM Admin WHERE ID=1", conn)
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            tkCu = reader("TenTaiKhoan").ToString.Trim
                            mkCu = GiaiMa(reader("MatKhau").ToString.Trim)
                        End If
                    End Using
                End Using
            End Using

            ' --- Ngăn trùng tài khoản + mật khẩu cũ ---
            If tk.Equals(tkCu, StringComparison.OrdinalIgnoreCase) AndAlso mk = mkCu Then
                MessageBox.Show("⚠️ Tài khoản và mật khẩu mới không được trùng với thông tin cũ!", "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' --- Kiểm tra ToKen cũ ---
            Dim tokenCu As String = ""
            Using conn As New SQLiteConnection("Data Source=" & DuongDanCSDL1 & ";Version=3;")
                conn.Open()
                Using cmd As New SQLiteCommand("SELECT ToKen FROM ToKenNguoiDung WHERE ID=1", conn)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then tokenCu = result.ToString.Trim
                End Using
            End Using

            If tokenMoi.Equals(tokenCu, StringComparison.OrdinalIgnoreCase) Then
                MessageBox.Show("⚠️ ToKen mới không được trùng với ToKen cũ!", "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' --- Cập nhật Admin + câu hỏi bảo mật trong transaction ---
            Dim ngayTao As String = Date.Now.ToString("dd/MM/yyyy HH:mm:ss")
            Using conn As New SQLiteConnection(connectionString1)
                conn.Open()
                Using tran = conn.BeginTransaction()
                    ' Cập nhật Admin (ID=1)
                    Using cmd As New SQLiteCommand("UPDATE Admin SET TenTaiKhoan=@tk, MatKhau=@mk WHERE ID=1", conn, tran)
                        cmd.Parameters.AddWithValue("@tk", tk)
                        cmd.Parameters.AddWithValue("@mk", MaHoa(mk))
                        cmd.ExecuteNonQuery()
                    End Using

                    ' Cập nhật câu hỏi bảo mật
                    Dim dsCauHoi = {cauHoi1, cauHoi2}
                    Dim dsTraLoi = {traLoi1, traLoi2}

                    For i As Integer = 0 To 1
                        Using cmd As New SQLiteCommand("UPDATE CauHoiBaoMat SET CauHoi=@cauhoi, CauTraLoi=@cautraloi, NgayTao=@ngaytao WHERE ID=@id", conn, tran)
                            cmd.Parameters.AddWithValue("@cauhoi", MaHoa(dsCauHoi(i)))
                            cmd.Parameters.AddWithValue("@cautraloi", MaHoa(dsTraLoi(i)))
                            cmd.Parameters.AddWithValue("@ngaytao", ngayTao)
                            cmd.Parameters.AddWithValue("@id", i + 1)
                            cmd.ExecuteNonQuery()
                        End Using
                    Next
                    tran.Commit()
                End Using
            End Using

            ' --- Lưu ToKen vào bảng ToKenNguoiDung ---
            Dim tokenMaHoa As String = MaHoa(tokenMoi)
            Using conn As New SQLiteConnection("Data Source=" & DuongDanCSDL1 & ";Version=3;")
                conn.Open()
                ' Kiểm tra ID=1 có tồn tại không
                Dim exists As Integer
                Using cmdCheck As New SQLiteCommand("SELECT COUNT(*) FROM ToKenNguoiDung WHERE ID=1", conn)
                    exists = Convert.ToInt32(cmdCheck.ExecuteScalar())
                End Using

                Dim sql As String
                If exists > 0 Then
                    sql = "UPDATE ToKenNguoiDung SET ToKen=@token, NgayTao=@ngaytao WHERE ID=1"
                Else
                    sql = "INSERT INTO ToKenNguoiDung (ToKen, NgayTao) VALUES (@token, @ngaytao)"
                End If

                Using cmd As New SQLiteCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@token", tokenMaHoa)
                    cmd.Parameters.AddWithValue("@ngaytao", ngayTao)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' --- Thành công ---
            TaiKhoanMoi = tk
            MatKhauMoi = mk
            DialogResult = DialogResult.OK

            Dim thongBao As String = $"Đã tạo tài khoản mới thành công!{vbCrLf}{vbCrLf}👤 Tài khoản: {tk}{vbCrLf}🔑 Mật khẩu: {mk}{vbCrLf}📌 ToKen: {tokenMoi}"
            GhiNhatKy(MaHoa(tk), "Đăng ký tài khoản", "Thành công!")
            MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Close()

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi cơ sở dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            GhiNhatKy(MaHoa(Text_TaiKhoanMoi.Text), "Đăng ký tài khoản", "Lỗi cơ sở dữ liệu!")
        End Try
    End Sub


    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        Dim hienMK As Boolean = CheckBox1.Checked
        ' Đổi màu chữ để báo trạng thái
        CheckBox1.ForeColor = If(hienMK, Color.Green, Color.Red)
        Dim passwordBoxes() As Krypton.Toolkit.KryptonTextBox = {
        Text_MatKhauMoi, Text_NhapLaiMatKhau, TextBox1_CauTraLoi1
    }
        ' Bật/tắt ẩn hiện
        For Each tb As Krypton.Toolkit.KryptonTextBox In passwordBoxes
            tb.PasswordChar = If(hienMK, ChrW(0), "●"c) ' Ẩn: ●, Hiện: ChrW(0)
        Next
    End Sub

    Private Sub Btn_Thoat_Click(sender As Object, e As EventArgs) Handles Btn_Thoat.Click
        Me.Close()
        GhiNhatKy(MaHoa(Text_TaiKhoanMoi.Text), "Đăng ký tài khoản", "Thoát đăng ký tài khoản!")
    End Sub
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Dim thongDiep = "🔐 **ToKen** là một chuỗi ký tự tùy ý (tối đa 50 ký tự), được sử dụng để định danh người dùng, hệ thống." & vbCrLf & vbCrLf &
                                  "💡 Trong ứng dụng này, ToKen đóng vai trò như một dấu nhận diện. Hệ thống sẽ **mã hóa giá trị ToKen**, " &
                                  "sau đó sử dụng nó để các thành phần trong cơ sở dữ liệu có thể tự động **nhận diện và liên kết với nhau** một cách an toàn." & vbCrLf & vbCrLf &
                                  "📌 Vui lòng nhập một ToKen duy nhất, dễ nhớ và **không trùng** với ToKen đã sử dụng trước đó." & vbCrLf & vbCrLf &
                                  "* Bạn không cần nhớ mã Token này vì nó được lưu 1 lần và không hỏi lại như Tên đăng nhập và Tài khoản người dùng" & vbCrLf & vbCrLf &
                                  "Shared by TrungKien, Tay Ninh, July 31, 2025"

        MessageBox.Show(thongDiep, "📘 Giải thích về ToKen", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Dim thongDiep =
            "Câu hỏi bảo mật là lớp bảo vệ thứ hai cho tài khoản của bạn." & vbCrLf & vbCrLf &
            "Bạn có thể tự chọn 2 câu hỏi bảo mật và nhập câu trả lời tương ứng. " &
            "Những câu trả lời này sẽ được mã hóa và lưu trữ an toàn trong cơ sở dữ liệu." & vbCrLf & vbCrLf &
            "Khi bạn quên mật khẩu, hệ thống sẽ hiển thị lại các câu hỏi bảo mật mà bạn đã chọn. " &
            "Nếu bạn trả lời đúng, bạn sẽ có quyền đặt lại mật khẩu mới." & vbCrLf & vbCrLf &
            "Lưu ý:" & vbCrLf &
            "   - Hãy chọn câu hỏi dễ nhớ với bạn nhưng khó đoán với người khác." & vbCrLf &
            "   - Câu trả lời nên ngắn gọn, dễ nhớ." & vbCrLf &
            "   - Không nên dùng chung câu trả lời cho cả 2 câu hỏi." & vbCrLf & vbCrLf &
            "Với lớp bảo mật này, tài khoản của bạn sẽ an toàn và dễ dàng khôi phục khi cần thiết."

        MessageBox.Show(thongDiep, "Giới thiệu về Câu hỏi bảo mật", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class
