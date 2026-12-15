Imports System.Data.SQLite
Public Class Form6
    Private ReadOnly connectionString1 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL1 & ";Version=3;"
    Private Const MAX_SAI As Integer = 5
    Private dangNhapSaiCount As Integer = 0
    Public MeoCamYeuCauTuDongDangNhap As Boolean = False
    Public TaiKhoanRAM As String = ""
    Public MatKhauRAM As String = ""
    ' Biến hỗ trợ gán mật khẩu tự động (PictureBox2)
    Private clickTimer As New Stopwatch()
    Private soLanClick As Integer = 0
    Private daVuotQuaSoLan As Boolean = False
    Private tenTaiKhoanRAM As String = ""
    Private Sub Form7_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.MaximizeBox = False
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Dim screenWidth = Screen.PrimaryScreen.WorkingArea.Width
        Dim screenHeight = Screen.PrimaryScreen.WorkingArea.Height
        Me.Location = New Point((screenWidth - Me.Width) \ 2, (screenHeight - Me.Height) \ 2)
        Dim mkChar As Char = "*"c
        Text_MatKhauCu.PasswordChar = mkChar
        Text_MatKhauMoi.PasswordChar = mkChar
        Text_NhapLaiMatKhau.PasswordChar = mkChar
        ' --- Không cho sửa tài khoản cũ ---
        Text_TaiKhoanCu.ReadOnly = True
        ' --- Căn chiều cao các control ---
        Dim danhSachControl() As Control = {
        Text_MatKhauCu, Text_MatKhauMoi, Text_NhapLaiMatKhau,
        Text_TaiKhoanCu, Text_TaiKhoanMoi, Text_Token,
        TextBox1_CauTraLoi1, TextBox2_CauTraLoi2,
        ComboBox1_CauHoi1, ComboBox2_CauHoi2
    }
        Array.ForEach(danhSachControl, Sub(ctrl) ctrl.Height = Text_TaiKhoanCu.Height)
        ' --- Gán giá trị mặc định cho ComboBox + ngăn highlight ---
        For Each cbo As ComboBox In {ComboBox1_CauHoi1, ComboBox2_CauHoi2}
            If cbo.Items.Count > 0 Then
                cbo.SelectedIndex = 0
                cbo.SelectionStart = 0
                cbo.SelectionLength = 0
            End If
            ' Đảm bảo khi được focus cũng không highlight
            AddHandler cbo.GotFocus, Sub(s, ev)
                                         Dim c As ComboBox = DirectCast(s, ComboBox)
                                         c.SelectionStart = 0
                                         c.SelectionLength = 0
                                     End Sub
        Next
        Me.ActiveControl = Text_MatKhauCu
    End Sub
    Private Sub Form7_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Try
            Using conn As New SQLiteConnection(connectionString1)
                conn.Open()
                Dim sql = "SELECT TenTaiKhoan, MatKhau FROM Admin WHERE ID = 1"
                Using cmd As New SQLiteCommand(sql, conn)
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            tenTaiKhoanRAM = reader("TenTaiKhoan").ToString().Trim()
                            Dim matKhauMaHoa = reader("MatKhau").ToString().Trim()
                            MatKhauRAM = GiaiMa(matKhauMaHoa)
                            Text_TaiKhoanCu.Text = tenTaiKhoanRAM
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi đọc tài khoản từ CSDL: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        GoiYPhimTat()
        Me.AcceptButton = Btn_Luu
    End Sub
    Private Sub GoiYPhimTat()
        With ToolTip1
            .AutoPopDelay = 5000   ' Thời gian hiển thị tooltip
            .InitialDelay = 500    ' Delay trước khi hiển thị lần đầu
            .ReshowDelay = 200     ' Delay khi di chuyển giữa các control
            .ShowAlways = True     ' Luôn hiển thị tooltip ngay cả khi control không active
        End With
        Dim danhSachTips As New Dictionary(Of Control, String) From {
        {Btn_Thoat, "Thoát"},
        {Btn_Luu, "Lưu thông tin đã khai báo về đặt lại thông tin tài khoản của bạn"},
        {PictureBox2, "Gợi ý mật khẩu - Tính năng ẩn (Bật tắt trong cài đặt)"},
        {PictureBox1, "Thông tin về token"},
        {PictureBox3, "Thông tin về câu hỏi bảo mật"}
    }
        For Each kvp As KeyValuePair(Of Control, String) In danhSachTips
            ToolTip1.SetToolTip(kvp.Key, kvp.Value)
        Next
    End Sub

    Private Sub ChkHienMatKhau_CheckedChanged(sender As Object, e As EventArgs) Handles ChkHienMatKhau.CheckedChanged
        Dim mkChar = If(ChkHienMatKhau.Checked, ControlChars.NullChar, "*"c)
        Text_MatKhauCu.PasswordChar = mkChar
        Text_MatKhauMoi.PasswordChar = mkChar
        Text_NhapLaiMatKhau.PasswordChar = mkChar
        ChkHienMatKhau.ForeColor = If(ChkHienMatKhau.Checked, Color.Green, Color.Red)
    End Sub
    Private Sub Btn_Thoat_Click(sender As Object, e As EventArgs) Handles Btn_Thoat.Click
        GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), $"Đặt lại tài khoản mới", "Hủy quá trình đặt lại tài khoản!")
        Close()
    End Sub

    Private Sub Btn_Luu_Click(sender As Object, e As EventArgs) Handles Btn_Luu.Click
        ' --- Kiểm tra hợp lệ cơ bản ---
        If Not KiemTraHopLe() Then Exit Sub

        ' --- Xác thực tài khoản/mật khẩu hiện tại ---
        If Text_TaiKhoanCu.Text.Trim <> tenTaiKhoanRAM OrElse Text_MatKhauCu.Text.Trim <> MatKhauRAM Then
            MessageBox.Show("❌ Tài khoản/mật khẩu hiện tại không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim taiKhoanMoi = Text_TaiKhoanMoi.Text.Trim
        Dim matKhauMoi = Text_MatKhauMoi.Text.Trim
        Dim nhapLaiMK = Text_NhapLaiMatKhau.Text.Trim
        Dim tokenMoi = Text_Token.Text.Trim

        ' --- Lấy câu hỏi & câu trả lời bảo mật ---
        Dim cauHoi1 = ComboBox1_CauHoi1.Text.Trim
        Dim cauHoi2 = ComboBox2_CauHoi2.Text.Trim
        Dim traLoi1 = TextBox1_CauTraLoi1.Text.Trim
        Dim traLoi2 = TextBox2_CauTraLoi2.Text.Trim

        ' --- Kiểm tra câu hỏi + câu trả lời ---
        If String.IsNullOrWhiteSpace(cauHoi1) OrElse String.IsNullOrWhiteSpace(traLoi1) OrElse
       String.IsNullOrWhiteSpace(cauHoi2) OrElse String.IsNullOrWhiteSpace(traLoi2) Then
            MessageBox.Show("⚠️ Vui lòng chọn và trả lời đầy đủ 2 câu hỏi bảo mật!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' --- Kiểm tra trùng lặp tài khoản/mật khẩu ---
        If taiKhoanMoi = tenTaiKhoanRAM Then
            MessageBox.Show("❌ Tên tài khoản mới không được trùng với tài khoản cũ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If matKhauMoi = MatKhauRAM Then
            MessageBox.Show("❌ Mật khẩu mới không được trùng với mật khẩu cũ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If matKhauMoi <> nhapLaiMK Then
            MessageBox.Show("❌ Mật khẩu mới không khớp với Nhập lại mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' --- Kiểm tra độ mạnh mật khẩu ---
        Dim thongBaoMK = KiemTraDoManhMatKhau(matKhauMoi)
        If thongBaoMK <> "" Then
            MessageBox.Show("⚠️ Mật khẩu bạn nhập có thể chưa mạnh:" & vbCrLf & vbCrLf & thongBaoMK, "Gợi ý bảo mật", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

        ' --- Kiểm tra ToKen ---
        Dim tokenCu = LayTokenCuTuCSDL()
        If tokenCu Is Nothing Then Exit Sub
        If tokenMoi.Length > 50 OrElse tokenMoi.Equals(tokenCu, StringComparison.OrdinalIgnoreCase) Then
            Dim thongBao = If(tokenMoi.Length > 50, "⚠️ ToKen không được dài quá 50 ký tự.", "⚠️ ToKen mới không được trùng với ToKen cũ!")
            MessageBox.Show(thongBao, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' --- Cập nhật Admin, Token, Câu hỏi bảo mật ---
        Try
            Dim matKhauMoiMaHoa = MaHoa(matKhauMoi)
            Dim ngayTao = Date.Now.ToString("dd/MM/yyyy HH:mm:ss")

            Using conn As New SQLiteConnection(connectionString1)
                conn.Open()

                Using tran = conn.BeginTransaction

                    ' Cập nhật Admin
                    Using cmd As New SQLiteCommand("UPDATE Admin SET TenTaiKhoan=@tentk, MatKhau=@matkhau WHERE ID=1", conn, tran)
                        cmd.Parameters.AddWithValue("@tentk", taiKhoanMoi)
                        cmd.Parameters.AddWithValue("@matkhau", matKhauMoiMaHoa)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' Cập nhật câu hỏi bảo mật 1
                    Using cmd As New SQLiteCommand("UPDATE CauHoiBaoMat SET CauHoi=@cauhoi, CauTraLoi=@cautra, NgayTao=@ngaytao WHERE ID=1", conn, tran)
                        cmd.Parameters.AddWithValue("@cauhoi", MaHoa(cauHoi1))
                        cmd.Parameters.AddWithValue("@cautra", MaHoa(traLoi1))
                        cmd.Parameters.AddWithValue("@ngaytao", ngayTao)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' Cập nhật câu hỏi bảo mật 2
                    Using cmd As New SQLiteCommand("UPDATE CauHoiBaoMat SET CauHoi=@cauhoi, CauTraLoi=@cautra, NgayTao=@ngaytao WHERE ID=2", conn, tran)
                        cmd.Parameters.AddWithValue("@cauhoi", MaHoa(cauHoi2))
                        cmd.Parameters.AddWithValue("@cautra", MaHoa(traLoi2))
                        cmd.Parameters.AddWithValue("@ngaytao", ngayTao)
                        cmd.ExecuteNonQuery()
                    End Using

                    tran.Commit()
                    tenTaiKhoanRAM = taiKhoanMoi
                    MatKhauRAM = matKhauMoi
                End Using
            End Using

            ' --- Ghi ToKen vào cả 2 CSDL ---
            Dim sqlToken = "UPDATE MaLogic SET Code=@code WHERE ID=2"
            For Each duongDan In {DuongDanCSDL1, DuongDanCSDL2}
                Using conn As New SQLiteConnection("Data Source=" & duongDan & ";Version=3;")
                    conn.Open()

                    Using cmdToken As New SQLiteCommand(sqlToken, conn)
                        cmdToken.Parameters.AddWithValue("@code", tokenMoi)
                        cmdToken.ExecuteNonQuery()
                    End Using
                End Using
            Next

            ' --- Thông báo thành công ---
            Label6.ForeColor = Color.Green
            Label6.Text = "Đổi tài khoản, mật khẩu, ToKen và câu hỏi bảo mật thành công."
            LamMoiLabel(Label6, 1000)
            MessageBox.Show($"Đổi thông tin thành công!" & vbCrLf & $"👉 Mật khẩu mới: {matKhauMoi}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Dim frm23 = Application.OpenForms.OfType(Of Form3).FirstOrDefault
            If frm23 IsNot Nothing Then frm23.LoadTenTaiKhoan(taiKhoanMoi)
            My.Settings.TenTaiKhoanDangNhap = taiKhoanMoi
            My.Settings.Save()
            GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), $"Đặt lại tài khoản mới - {matKhauMoi}", "Thành công!")
            Close()
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi cập nhật: " & ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error)
            GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), $"Đặt lại tài khoản mới - {matKhauMoi}", "Thất bại!")
        End Try
    End Sub
    Private Function LayTokenCuTuCSDL() As String
        Try
            Using conn As New SQLiteConnection("Data Source=" & Module_DuongDanGPS.DuongDanCSDL1 & ";Version=3;")
                conn.Open()
                Using cmd As New SQLiteCommand("SELECT Code FROM MaLogic WHERE ID = 2", conn)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing Then Return result.ToString().Trim()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("❌ Không thể kiểm tra ToKen cũ: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return Nothing
    End Function
    Private Function KiemTraDoManhMatKhau(matKhau As String) As String
        Dim thongBao As String = ""
        If matKhau.Length < 6 Then thongBao &= "• Nên có ít nhất 6 ký tự." & vbCrLf
        If Not matKhau.Any(AddressOf Char.IsUpper) Then thongBao &= "• Nên có chữ hoa (A-Z)." & vbCrLf
        If Not matKhau.Any(AddressOf Char.IsLower) Then thongBao &= "• Nên có chữ thường (a-z)." & vbCrLf
        If Not matKhau.Any(AddressOf Char.IsDigit) Then thongBao &= "• Nên có số (0-9)." & vbCrLf
        If Not matKhau.Any(Function(c) Not Char.IsLetterOrDigit(c)) Then thongBao &= "• Nên có ký tự đặc biệt (!@#$...)." & vbCrLf
        Return thongBao.Trim()
    End Function
    Private Function KiemTraHopLe() As Boolean
        If String.IsNullOrWhiteSpace(Text_TaiKhoanMoi.Text) OrElse
           String.IsNullOrWhiteSpace(Text_MatKhauMoi.Text) OrElse
           String.IsNullOrWhiteSpace(Text_Token.Text) Then
            MessageBox.Show("❌ Không được để trống tài khoản, mật khẩu hoặc ToKen!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Dim thongDiep = "🔐 **ToKen** là một chuỗi ký tự tùy ý (tối đa 50 ký tự), ..." & vbCrLf &
                         "Shared by TrungKien, Tay Ninh, July 31, 2025"
        MessageBox.Show(thongDiep, "📘 Giải thích về ToKen", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Try
            If Not String.Equals(My.Settings.GanTaiKhoanVaMatKhau?.Trim, "ON", StringComparison.OrdinalIgnoreCase) Then Return
            If daVuotQuaSoLan Then Return
            If clickTimer.IsRunning AndAlso clickTimer.ElapsedMilliseconds > 2000 Then soLanClick = 0
            clickTimer.Restart()
            soLanClick += 1
            Dim gioiHan = Math.Max(My.Settings.SoLanNhapChuot, 1)
            If soLanClick < gioiHan Then Return
            If soLanClick > gioiHan Then
                ResetForm()
                daVuotQuaSoLan = True
                Return
            End If

            ' Gán mật khẩu và tài khoản từ CSDL
            Using conn As New SQLiteConnection(connectionString1)
                conn.Open()

                Using cmd As New SQLiteCommand("SELECT TenTaiKhoan, MatKhau FROM Admin WHERE ID = 1", conn)
                    Using reader = cmd.ExecuteReader
                        If reader.Read Then
                            TaiKhoanRAM = reader("TenTaiKhoan").ToString
                            Dim mkMaHoa = reader("MatKhau").ToString
                            MatKhauRAM = If(String.IsNullOrEmpty(mkMaHoa), "", GiaiMa(mkMaHoa))

                            Text_TaiKhoanCu.Text = TaiKhoanRAM
                            Text_MatKhauCu.Text = MatKhauRAM
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("Lỗi PictureBox2_Click: " & ex.Message)
        End Try
    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        Dim thongDiep As String =
        "Câu hỏi bảo mật là lớp bảo vệ bổ sung cho tài khoản của bạn." & vbCrLf & vbCrLf &
        "Khi bạn quên mật khẩu, hệ thống sẽ yêu cầu bạn trả lời các câu hỏi này để xác minh danh tính. " &
        "Nếu bạn trả lời đúng, bạn sẽ được phép đặt lại mật khẩu mới." & vbCrLf & vbCrLf &
        "Lưu ý:" & vbCrLf &
        " - Ngay khi bạn nhập câu hỏi và câu trả lời, dữ liệu đó sẽ được mã hóa trước khi lưu vào cơ sở dữ liệu." & vbCrLf &
        " - Nhờ vậy, kể cả khi ai đó truy cập được vào dữ liệu, họ cũng không thể đọc được nội dung gốc." & vbCrLf &
        " - Khi cần kiểm tra, hệ thống chỉ giải mã tạm thời để so sánh với dữ liệu bạn nhập vào." & vbCrLf & vbCrLf &
        "Cơ chế này đảm bảo thông tin của bạn luôn được an toàn, nhưng vẫn có thể khôi phục khi cần thiết."

        MessageBox.Show(thongDiep, "Giới thiệu về câu hỏi bảo mật", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
    Private Sub ResetForm()
        Text_MatKhauCu.Clear()
        ChkHienMatKhau.Checked = False
        Text_MatKhauCu.UseSystemPasswordChar = True
        Text_MatKhauCu.Focus()
        soLanClick = 0
        daVuotQuaSoLan = False
        clickTimer.Reset()
    End Sub

End Class
