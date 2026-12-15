Imports System.Data.SQLite
Imports Krypton.Toolkit
Imports OpenXmlPowerTools

Public Class Form15
    Private ReadOnly connectionString1 As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL1 & ";Version=3;"
    ' 🔹 Biến đếm số lần nhập sai
    Private soLanSai As Integer = 0
    Private Sub Form19_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.MaximizeBox = False
        Dim sw = Screen.PrimaryScreen.WorkingArea.Width
        Dim sh = Screen.PrimaryScreen.WorkingArea.Height
        Me.Location = New Point((sw - Me.Width) \ 2, (sh - Me.Height) \ 2)
        ' Lấy chiều cao chuẩn từ TextBox
        Dim h As Integer = Text_TenTaiKhoan.Height + 4
        For Each btn As KryptonButton In {Btn_KiemTra}
            btn.Height = h
        Next
        KichHoatESC(Me)
        Me.KeyPreview = True
        Me.AcceptButton = Btn_KiemTra

        ' ✅ Cấu hình ProgressBar1 (Marquee)
        With ProgressBar1
            .Style = ProgressBarStyle.Marquee
            .MarqueeAnimationSpeed = 30
            .ForeColor = Color.Green
            .Visible = True
        End With
    End Sub
    Private Sub Form19_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        LoadTenTaiKhoan()
        ' 4️⃣ Chuyển focus sang nút kiểm tra để tránh highlight combobox
        Me.ActiveControl = Btn_KiemTra
    End Sub
    Private Sub LoadTenTaiKhoan()
        Try
            Using conn As New SQLiteConnection(connectionString1)
                conn.Open()
                Using cmd As New SQLiteCommand("SELECT TenTaiKhoan FROM Admin WHERE ID = 1", conn)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        Text_TenTaiKhoan.Text = result.ToString().Trim()
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi tải tên tài khoản: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        Try
            ProgressBar1.MarqueeAnimationSpeed = 0
        Catch
        End Try
        MyBase.OnFormClosing(e)
    End Sub
    Private Sub Btn_KiemTra_Click(sender As Object, e As EventArgs) Handles Btn_KiemTra.Click
        Try
            Dim cauHoi1 As String = ComboBox1_CauHoi1.Text.Trim()
            Dim cauHoi2 As String = ComboBox2_CauHoi2.Text.Trim()
            Dim traLoi1 As String = TextBox1_TraLoi1.Text.Trim()
            Dim traLoi2 As String = TextBox2_TraLoi2.Text.Trim()
            ' ⚠️ Kiểm tra rỗng
            ' Gom tất cả các trường cần kiểm tra vào mảng
            Dim truongBatBuoc() As String = {cauHoi1, cauHoi2, traLoi1, traLoi2}
            ' Kiểm tra nếu có bất kỳ trường nào trống
            If truongBatBuoc.Any(Function(x) String.IsNullOrWhiteSpace(x)) Then
                Dim msg As String =
        "⚠️ Vui lòng nhập đầy đủ thông tin bắt buộc!" & Environment.NewLine &
        "❌ Không có dữ liệu để giải mã và phân tích chuỗi." & Environment.NewLine &
        "💡 Hãy kiểm tra lại các trường: Câu hỏi 1, Câu hỏi 2, Trả lời 1, Trả lời 2."

                MessageBox.Show(msg, "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim ok1 As Boolean = False
            Dim ok2 As Boolean = False
            Using conn As New SQLiteConnection(connectionString1)
                conn.Open()
                ' --- Kiểm tra ID = 1 ---
                Using cmd1 As New SQLiteCommand("SELECT CauHoi, CauTraLoi FROM CauHoiBaoMat WHERE ID = 1", conn)
                    Using reader = cmd1.ExecuteReader()
                        If reader.Read() Then
                            Dim dbCauHoi1 = GiaiMa(reader("CauHoi").ToString().Trim())
                            Dim dbTraLoi1 = GiaiMa(reader("CauTraLoi").ToString().Trim())
                            If cauHoi1.Equals(dbCauHoi1, StringComparison.OrdinalIgnoreCase) AndAlso
                               traLoi1.Equals(dbTraLoi1, StringComparison.OrdinalIgnoreCase) Then
                                ok1 = True
                            End If
                        End If
                    End Using
                End Using
                ' --- Kiểm tra ID = 2 ---
                Using cmd2 As New SQLiteCommand("SELECT CauHoi, CauTraLoi FROM CauHoiBaoMat WHERE ID = 2", conn)
                    Using reader = cmd2.ExecuteReader()
                        If reader.Read() Then
                            Dim dbCauHoi2 = GiaiMa(reader("CauHoi").ToString().Trim())
                            Dim dbTraLoi2 = GiaiMa(reader("CauTraLoi").ToString().Trim())
                            If cauHoi2.Equals(dbCauHoi2, StringComparison.OrdinalIgnoreCase) AndAlso
                               traLoi2.Equals(dbTraLoi2, StringComparison.OrdinalIgnoreCase) Then
                                ok2 = True
                            End If
                        End If
                    End Using
                End Using
                If ok1 AndAlso ok2 Then
                    Using cmdAdmin As New SQLiteCommand("SELECT MatKhau FROM Admin WHERE ID = 1", conn)
                        Dim mk = cmdAdmin.ExecuteScalar()
                        If mk IsNot Nothing Then
                            Dim matKhauAdmin = GiaiMa(mk.ToString().Trim())
                            Text_MatKhauLayLai.Text = matKhauAdmin
                            MessageBox.Show($"Kết quả giải mã: {matKhauAdmin}", "Thông tin mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Khôi phục mật khẩu", "Thành công!")
                            Dim frm1 As Form1 = Application.OpenForms().OfType(Of Form1)().FirstOrDefault()
                            If frm1 IsNot Nothing Then
                                frm1.Text_Admin.Text = Text_TenTaiKhoan.Text.Trim()
                                frm1.Text_Password.Text = matKhauAdmin
                                frm1.Btn_DangNhap.PerformClick()
                            End If
                            Me.Close()
                        Else
                            MessageBox.Show("❌ Không tìm thấy mật khẩu Admin.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Khôi phục mật khẩu", "Thất bại!")
                        End If
                    End Using
                Else
                    soLanSai += 1
                    Dim soLanConLai As Integer = 5 - soLanSai

                    If soLanSai >= 5 Then
                        MessageBox.Show("❌ Bạn đã nhập sai quá 5 lần. Ứng dụng sẽ thoát.", "Bảo mật", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                        GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Khôi phục mật khẩu", "Cố tình đăng nhập, sai quá 5 lần!")
                        Application.Exit()
                        Return
                    Else
                        MessageBox.Show($"❌ Câu hỏi hoặc câu trả lời không đúng. Bạn còn {soLanConLai} lần thử.",
                                        "Sai thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi kiểm tra: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
