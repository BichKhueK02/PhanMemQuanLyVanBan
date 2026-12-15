Imports System.Data.SQLite
Imports System.IO
Imports System.Reflection.Emit
Public Class Form3
    Private ReadOnly connectionString As String = "Data Source=" & Module_DuongDanGPS.DuongDanCSDL1 & ";Version=3;"
    Private isClosingHandled As Boolean = False
    ' Chiều rộng ban đầu của sidebar
    Private sidebarWidth As Integer = 200
    ' Chiều rộng nhỏ nhất khi thu gọn
    Private sidebarMinWidth As Integer = 0
    ' Cờ trạng thái sidebar
    Private sidebarExpanded As Boolean = True
    ' Tốc độ animation (px mỗi tick)
    Private sidebarSpeed As Integer = 10
    Private WithEvents TimerSidebar As New Timer() With {.Interval = 10}
    ' Form23_Load: nhẹ, chỉ init UI nhanh
    Private homeForm As Form2
    Private Sub Form23_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Me.WindowState = FormWindowState.Maximized
            Me.StartPosition = FormStartPosition.CenterScreen
            Me.ShowInTaskbar = True
            Me.AcceptButton = Nothing
            ' Cố gắng bỏ focus hiện tại (thường hiệu quả trong Shown)
            Me.ActiveControl = Nothing
            ' Bật double buffering cho panel chứa form con
            EnableDoubleBuffering(PanelLeft)
            EnableDoubleBuffering(PanelContainer)
            ' UI nhanh: label + user
            Label1.Text = "PHẦN MỀM QUẢN LÝ VĂN BẢN NĂM " & Date.Now.Year.ToString()
            LoadTenTaiKhoan()
            KichHoatESC(Me)
        Catch ex As Exception
            ' tránh crash load
        End Try
    End Sub
    ' Form23_Shown: chạy công việc nặng ở background trước khi mở/hiển thị form con
    Private Sub Form23_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        ' Chạy kiểm tra và khởi tạo CSDL ở background
        'Await Task.Run(Sub()
        '                   Try
        '                       Module_DuongDanGPS.KiemTraVaKhoiTaoCSDL()
        '                   Catch ex As Exception
        '                       ' ghi log nếu cần
        '                   End Try
        '               End Sub)

        ' Sau khi xong, mở Form2 mặc định
        Me.InvokeIfRequired(Sub()
                                If homeForm Is Nothing OrElse homeForm.IsDisposed Then
                                    homeForm = New Form2()
                                    homeForm.Text = "Trang chủ"
                                End If
                                OpenChildForm(homeForm)
                            End Sub)
        ' Gọi trong Form23_Load hoặc sau InitializeComponent
        InitializeKryptonButtons(KryptonButton1_TrangDauTien,
                             KryptonButton3_CongVanDi,
                             KryptonButton1_CongVanDen,
                             KryptonButton4_NhatKyPhanMem)
        ' Có thể bỏ dòng này nếu không cần mở Form2 thêm lần nữa
        KryptonButton1_TrangDauTien.PerformClick()
    End Sub

    Private Sub Form23_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If isClosingHandled Then Return
        isClosingHandled = True
        Module_ThoatAnToan.ThoatAnToan()
    End Sub
    ' Biến toàn cục của Form3 lưu instance Form2


    Private homeForm2 As Form2
    Private Sub KryptonButton1_TrangDauTien_Click(sender As Object, e As EventArgs) Handles KryptonButton1_TrangDauTien.Click
        Label1.Text = "Trang chủ"
        Try
            ' Nếu Form2 chưa tồn tại hoặc đã đóng thì tạo mới
            If homeForm2 Is Nothing OrElse homeForm2.IsDisposed Then
                homeForm2 = New Form2()
                homeForm2.Text = "Trang chủ"
            End If

            ' Mở Form2 trong panel của Form3
            OpenChildForm(homeForm2)

            ' Gọi Sub LoadChart_CongVanDen qua đúng instance
            homeForm2.LoadChart_CongVanDen()  ' ✅ Phải dùng homeForm2

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi mở trang chủ: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub EnableDoubleBuffering(ctrl As Control)
        ctrl.GetType().InvokeMember("DoubleBuffered",
        Reflection.BindingFlags.SetProperty Or Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic,
        Nothing, ctrl, New Object() {True})
    End Sub
    Private Sub MoMenuPhanMem_Click(sender As Object, e As EventArgs) Handles MoMenuPhanMem.Click
        If sidebarExpanded Then
            ' Đang mở → ẩn ngay
            PanelLeft.Width = sidebarMinWidth
            sidebarExpanded = False
            MoMenuPhanMem.Text = "Hiện menu"
        Else
            ' Đang đóng → hiện ngay
            PanelLeft.Width = sidebarWidth
            sidebarExpanded = True
            MoMenuPhanMem.Text = "Ẩn menu"
        End If
    End Sub
    Private Sub InitializeKryptonButtons(ParamArray buttons() As Krypton.Toolkit.KryptonButton)
        For Each btn As Krypton.Toolkit.KryptonButton In buttons
            If btn Is Nothing Then Continue For
            With btn.StateCommon
                .Back.Color1 = Color.Transparent
                .Back.Color2 = Color.Transparent
                .Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid
                .Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
                .Border.Width = 0
                .Content.ShortText.Color1 = Color.White
                .Content.ShortText.Font = New Font("Segoe UI", 11.0F, FontStyle.Regular)
            End With
            With btn.StateTracking
                .Back.Color1 = Color.Transparent
                .Back.Color2 = Color.Transparent
                .Content.ShortText.Color1 = Color.FromArgb(255, 220, 220, 220)
                .Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
            End With
            With btn.StatePressed
                .Back.Color1 = Color.Transparent
                .Back.Color2 = Color.Transparent
                .Content.ShortText.Color1 = Color.White
                .Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
            End With
            If btn.OverrideFocus IsNot Nothing Then
                With btn.OverrideFocus
                    .Back.Color1 = Color.Transparent
                    .Back.Color2 = Color.Transparent
                    .Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
                    .Content.ShortText.Color1 = Color.White
                End With
            End If
            ' Không cho nút nhận focus khi tab + helper
            btn.TabStop = False
            TatFocusChoNut(btn)
            ' Tạo biến cục bộ để tránh capture vấn đề trong vòng lặp
            Dim b = btn
            AddHandler b.Click, Sub(s, e)
                                    b.CausesValidation = False
                                    ' Di chuyển focus sang control tiếp theo trên form
                                    Me.SelectNextControl(b, True, True, True, True)
                                    ' Gọi hàm xử lý click chung (nếu có)
                                    KryptonButton_ClickSimple(b, e)
                                End Sub
        Next
    End Sub
    Private Sub TatFocusChoNut(btn As Krypton.Toolkit.KryptonButton)
        If btn Is Nothing Then Return
        ' Không nhận focus bằng TAB
        btn.TabStop = False
        ' StateCommon (mặc định)
        With btn.StateCommon
            .Back.Color1 = Color.Transparent
            .Back.Color2 = Color.Transparent
            .Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid
            .Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
            .Border.Width = 0
            .Content.ShortText.Font = New Font(.Content.ShortText.Font.FontFamily, .Content.ShortText.Font.Size, .Content.ShortText.Font.Style)
            .Content.ShortText.Color1 = Color.White
        End With
        ' Hover / Tracking
        With btn.StateTracking
            .Back.Color1 = Color.Transparent
            .Back.Color2 = Color.Transparent
            .Content.ShortText.Color1 = Color.FromArgb(220, 220, 220) ' chữ hơi nổi
            .Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
        End With
        ' Pressed / Clicked
        With btn.StatePressed
            .Back.Color1 = Color.Transparent
            .Back.Color2 = Color.Transparent
            .Content.ShortText.Color1 = Color.White
            .Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
        End With
        ' Disabled (mềm)
        With btn.StateDisabled
            .Content.ShortText.Color1 = Color.FromArgb(120, 255, 255, 255) ' mờ khi disabled
        End With
        ' OverrideFocus là ReadOnly nhưng có thể chỉnh các thuộc tính con
        If btn.OverrideFocus IsNot Nothing Then
            With btn.OverrideFocus
                .Back.Color1 = Color.Transparent
                .Back.Color2 = Color.Transparent
                .Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.None
                .Content.ShortText.Color1 = Color.White
            End With
        End If
    End Sub

    Private Sub KryptonButton_ClickSimple(sender As Object, e As EventArgs)
        Dim btn As Krypton.Toolkit.KryptonButton = CType(sender, Krypton.Toolkit.KryptonButton)
        ' Chỉ xử lý logic nút, không đổi màu nền
    End Sub

    Private Sub OpenChildForm(childForm As Form)
        If childForm Is Nothing Then Return
        PanelContainer.SuspendLayout()
        Try
            ' Ẩn các form con khác thay vì xóa
            For Each ctrl As Control In PanelContainer.Controls
                If TypeOf ctrl Is Form Then
                    ctrl.Hide()
                End If
            Next

            ' Nếu form chưa nằm trong panel → thêm vào
            If Not PanelContainer.Controls.Contains(childForm) Then
                childForm.TopLevel = False
                childForm.FormBorderStyle = FormBorderStyle.None
                childForm.Dock = DockStyle.Fill
                PanelContainer.Controls.Add(childForm)
            End If

            ' Hiện form con
            childForm.Show()
            childForm.BringToFront()
            Label1.Text = childForm.Text
        Finally
            PanelContainer.ResumeLayout()
        End Try
    End Sub

    Private Sub KryptonButton2_CaiDat_Click(sender As Object, e As EventArgs)

        ' Kiểm tra xem Form5 đã mở chưa
        Dim f5 As Form5 = Nothing
        For Each frm As Form In Application.OpenForms
            If TypeOf frm Is Form5 Then
                f5 = DirectCast(frm, Form5)
                Exit For
            End If
        Next

        If f5 Is Nothing Then
            ' Chưa mở → tạo mới
            f5 = New Form5
            f5.Show
        Else
            ' Đã mở → đưa lên trước
            f5.BringToFront
            f5.Activate
        End If
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Dim f8 As Form7 = Nothing

        ' 🔎 Tìm form Form8 đang mở
        For Each frm As Form In Application.OpenForms
            If TypeOf frm Is Form7 Then
                If Not frm.IsDisposed Then
                    f8 = DirectCast(frm, Form7)
                End If
                Exit For
            End If
        Next

        ' 🆕 Nếu chưa có hoặc đã Dispose → tạo mới
        If f8 Is Nothing OrElse f8.IsDisposed Then
            f8 = New Form7()
            f8.ShowInTaskbar = False   ' không tạo icon riêng trên taskbar
            f8.StartPosition = FormStartPosition.CenterParent ' (nếu muốn popup giữa Form23)
            f8.Show(Me)  ' gắn owner là Form23
        Else
            ' 📌 Đã mở → đưa lên trên cùng
            If f8.WindowState = FormWindowState.Minimized Then
                f8.WindowState = FormWindowState.Normal
            End If
            f8.BringToFront()
            f8.Activate()
        End If

        ' 🔊 Phát âm thanh
        PhatAmThanh()
    End Sub
    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click
        LoadTenTaiKhoan()
    End Sub
    Public Sub LoadTenTaiKhoan(Optional ten As String = Nothing)
        Try
            Dim user = (If(ten, My.Settings.TenTaiKhoanDangNhap)?.Trim())
            Label2.Text =
            If(String.IsNullOrEmpty(user),
               "User không xác định",
               If(user.Length > 30,
                  "👤 " & user.Substring(0, 30) & "...",
                  "Đăng nhập bởi " & user))
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải tên tài khoản: " & ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub KryptonLinkLabel1_PhienBanPhanMem_LinkClicked(sender As Object, e As EventArgs) Handles KryptonLinkLabel1_PhienBanPhanMem.LinkClicked
        Module_TuongThich.ThongTinPhanMem()
    End Sub

    Private Sub KryptonButton4_NhatKyPhanMem_Click(sender As Object, e As EventArgs) Handles KryptonButton4_NhatKyPhanMem.Click
        Label1.Text = "Nhật ký phần mềm"
        ' Truyền Form23 (Me) vào constructor của Form17
        Dim f As New Form13(Me)
        OpenChildForm(f)
    End Sub

    Private Sub KryptonButton2_Thoat_Click(sender As Object, e As EventArgs) Handles KryptonButton2_Thoat.Click
        Try
            Dim mainPid As Integer = Environment.ProcessId
            Dim connStr As String = connectionString ' hoặc biến toàn cục đã khai báo
            Dim killWord As Boolean = True ' Dành cho ProcessGuard khi app bị đóng bất thường
            Dim args = $"{mainPid} ""{connStr}"" {killWord.ToString().ToLower()}"
            ' 🔹 Gọi tiến trình ProcessGuard.exe (chạy ngầm)
            Dim guardPath As String = IO.Path.Combine(Application.StartupPath, "ProcessGuard.exe")
            If IO.File.Exists(guardPath) Then
                Process.Start(guardPath, args)
            End If
            GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Thoát phần mềm", "Thành công!")
            ' 🔹 Thoát ứng dụng an toàn nhưng KHÔNG kill WINWORD vì đây là thoát chủ động
            Module_ThoatAnToan.ThoatAnToan(connStr, killWord:=False)
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi khi thoát hệ thống: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            GhiNhatKy(MaHoa(My.Settings.TenTaiKhoanDangNhap), "Thoát phần mềm", "Thất bại!")
        End Try
    End Sub

    Private Sub KryptonButton1_CongVanDen_Click(sender As Object, e As EventArgs) Handles KryptonButton1_CongVanDen.Click
        Label1.Text = "Công văn đến"
        ' Truyền Form23 (Me) vào constructor của Form4
        Dim f As New Form4()
        OpenChildForm(f)
    End Sub
    Private Sub KryptonButton1_CaiDat_Click(sender As Object, e As EventArgs) Handles KryptonButton1_CaiDat.Click
        ' 🔎 Kiểm tra xem Form5 đã mở chưa
        Dim f5 = Application.OpenForms.OfType(Of Form5).FirstOrDefault()

        If f5 Is Nothing OrElse f5.IsDisposed Then
            f5 = New Form5 With {
            .ShowInTaskbar = False,
            .StartPosition = FormStartPosition.CenterParent
        }

            ' 💡 Gắn sự kiện từ Form5
            AddHandler f5.AutoVeBieuDoBar_Changed, AddressOf Form5_AutoVeBieuDoBar_Changed

            f5.Owner = Me
            f5.Show()
        Else
            f5.ShowInTaskbar = False
            If f5.Owner Is Nothing Then f5.Owner = Me
            If f5.WindowState = FormWindowState.Minimized Then f5.WindowState = FormWindowState.Normal
            f5.BringToFront()
            f5.Activate()
        End If
    End Sub
    Private Sub Form5_AutoVeBieuDoBar_Changed(state As Boolean)
        ' 🔍 Tìm xem Form2 có đang mở không
        Dim f2 = Application.OpenForms.OfType(Of Form2).FirstOrDefault()

        If f2 IsNot Nothing Then
            If state Then
                f2.LoadChart_CongVanDen()
            Else
                f2.Chart1.Series.Clear()
                f2.Chart1.Titles.Clear()
                f2.Chart1.Titles.Add("📊 Chức năng biểu đồ đang tắt")
            End If
        End If
    End Sub

    Private Sub KryptonButton3_CongVanDi_Click(sender As Object, e As EventArgs) Handles KryptonButton3_CongVanDi.Click
        Label1.Text = "Công văn đi"
        Dim f As New Form21()
        OpenChildForm(f)
    End Sub
End Class
